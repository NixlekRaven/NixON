using System.Diagnostics;
using System.Globalization;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using LibreHardwareMonitor.Hardware;
using NAudio.CoreAudioApi;
using NixON.Models;
using HardwareComputer = LibreHardwareMonitor.Hardware.Computer;

namespace NixON.Services;

public sealed class LiveMonitoringService : IDisposable
{
    private readonly HardwareComputer _computer;
    private readonly Dictionary<string, (long Received, long Sent)> _networkCounters = new();
    private readonly List<MonitorDetail> _inventory = [];
    private readonly List<HardwareSensorReading> _lastSensors = [];
    private readonly DateTimeOffset _startedAt = DateTimeOffset.Now;
    private DateTimeOffset _lastInventoryRefresh = DateTimeOffset.MinValue;
    private DateTimeOffset _lastDnsCheck = DateTimeOffset.MinValue;
    private string _dnsStatus = "Checking...";
    private string _sensorStatus = "Hardware sensors initializing";
    private ulong _previousIdle;
    private ulong _previousTotal;
    private bool _hasCpuTimes;
    private bool _disposed;

    public LiveMonitoringService()
    {
        _computer = new HardwareComputer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true,
            IsMemoryEnabled = true,
            IsMotherboardEnabled = true,
            IsControllerEnabled = true,
            IsNetworkEnabled = true,
            IsStorageEnabled = true
        };

        try
        {
            _computer.Open();
            _sensorStatus = "LibreHardwareMonitor connected";
        }
        catch (Exception ex)
        {
            _sensorStatus = "Hardware sensors unavailable: " + ex.Message;
        }
    }

    public async Task<MonitoringSnapshot> CaptureAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var sensors = ReadHardwareSensors();
        var cpuUsage = ReadCpuUsage();
        var memory = ReadMemory();
        var network = ReadNetwork();
        var ping = await ReadPingAsync(cancellationToken).ConfigureAwait(false);
        await RefreshDnsIfDueAsync(cancellationToken).ConfigureAwait(false);

        if (DateTimeOffset.Now - _lastInventoryRefresh >= TimeSpan.FromSeconds(30))
            RefreshInventory();

        var cpuSensors = sensors.Where(s => s.HardwareType.Equals("Cpu", StringComparison.OrdinalIgnoreCase)).ToList();
        var gpuSensors = sensors.Where(s => s.HardwareType.StartsWith("Gpu", StringComparison.OrdinalIgnoreCase)).ToList();

        var cpuTemp = FindSensor(cpuSensors, SensorType.Temperature);
        var gpuTemp = FindSensor(gpuSensors, SensorType.Temperature);
        var cpuClock = FindSensor(cpuSensors, SensorType.Clock);
        var gpuClock = FindSensor(gpuSensors, SensorType.Clock);
        var cpuPower = FindSensor(cpuSensors, SensorType.Power);
        var gpuPower = FindSensor(gpuSensors, SensorType.Power);
        var gpuLoad = FindSensor(gpuSensors, SensorType.Load);

        var details = new List<MonitorDetail>(_inventory);
        details.Add(new MonitorDetail("Memory", "Physical memory", memory.UsedGb.ToString("0.0") + " / " + memory.TotalGb.ToString("0.0") + " GB · " + memory.UsagePercent.ToString("0.0") + "%"));
        details.Add(new MonitorDetail("Network", "Wi-Fi adapter", _wifiDetails));
        details.Add(new MonitorDetail("Network", "Ethernet adapter", _lanDetails));
        foreach (var sensor in sensors)
            details.Add(new MonitorDetail(sensor.Hardware, sensor.Name,
                sensor.Value.ToString("0.##", CultureInfo.InvariantCulture) + " " + sensor.Unit));

        details.Add(new MonitorDetail("Network", "Internet ping",
            ping.HasValue ? ping.Value.ToString("0.0", CultureInfo.InvariantCulture) + " ms" : "Timeout / unavailable",
            ping.HasValue ? "Available" : "Warning"));
        details.Add(new MonitorDetail("Network", "DNS resolution", _dnsStatus));
        details.Add(new MonitorDetail("Network", "Download throughput", network.DownloadMbps.ToString("0.00", CultureInfo.InvariantCulture) + " Mbps"));
        details.Add(new MonitorDetail("Network", "Upload throughput", network.UploadMbps.ToString("0.00", CultureInfo.InvariantCulture) + " Mbps"));

        return new MonitoringSnapshot
        {
            CapturedAt = DateTimeOffset.Now,
            CpuName = GetInventoryValue("CPU", "Processor"),
            GpuName = GetInventoryValue("GPU", "Graphics adapter"),
            MotherboardName = GetInventoryValue("Motherboard", "Board"),
            BiosName = GetInventoryValue("Motherboard", "BIOS"),
            MemorySummary = memory.TotalGb.ToString("0.0") + " GB total · " + memory.UsedGb.ToString("0.0") + " GB used",
            WifiDetails = _wifiDetails + (string.IsNullOrWhiteSpace(_wifiRadioDetails) ? "" : " · " + _wifiRadioDetails),
            LanDetails = _lanDetails,
            DisplayDetails = GetInventoryValue("Displays", "Connected displays"),
            PlaybackDetails = GetInventoryValue("Audio", "Playback devices"),
            MicrophoneDetails = GetInventoryValue("Audio", "Microphones"),
            NetworkDetails = network.AdapterSummary,
            DnsStatus = _dnsStatus,
            SensorStatus = _sensorStatus,
            CpuUsage = cpuUsage,
            GpuUsage = gpuLoad ?? 0,
            HasGpuLoad = gpuLoad.HasValue,
            RamUsage = memory.UsagePercent,
            CpuTemperature = cpuTemp,
            GpuTemperature = gpuTemp,
            CpuClockMhz = cpuClock,
            GpuClockMhz = gpuClock,
            CpuPowerWatts = cpuPower,
            GpuPowerWatts = gpuPower,
            PingMilliseconds = ping,
            DownloadMbps = network.DownloadMbps,
            UploadMbps = network.UploadMbps,
            RamUsedGb = memory.UsedGb,
            RamTotalGb = memory.TotalGb,
            Details = details
        };
    }

    private List<HardwareSensorReading> ReadHardwareSensors()
    {
        var readings = new List<HardwareSensorReading>();
        try
        {
            foreach (var hardware in _computer.Hardware)
                ReadHardwareTree(hardware, readings);
            _sensorStatus = readings.Count > 0
                ? "Live hardware sensors active"
                : "No compatible hardware sensors exposed by this device";
        }
        catch (Exception ex)
        {
            _sensorStatus = "Sensor read issue: " + ex.Message;
        }

        _lastSensors.Clear();
        _lastSensors.AddRange(readings);
        return readings;
    }

    private static void ReadHardwareTree(IHardware hardware, List<HardwareSensorReading> readings)
    {
        try { hardware.Update(); } catch { }
        foreach (var sensor in hardware.Sensors)
        {
            if (!sensor.Value.HasValue)
                continue;

            var unit = sensor.SensorType switch
            {
                SensorType.Temperature => "°C",
                SensorType.Fan => "RPM",
                SensorType.Clock => "MHz",
                SensorType.Power => "W",
                SensorType.Voltage => "V",
                SensorType.Load => "%",
                SensorType.Data => "GB",
                SensorType.SmallData => "MB",
                SensorType.Throughput => "MB/s",
                _ => ""
            };

            readings.Add(new HardwareSensorReading(
                hardware.Name, hardware.HardwareType.ToString(), sensor.SensorType.ToString(), sensor.Name,
                sensor.Value.Value, unit));
        }

        foreach (var child in hardware.SubHardware)
            ReadHardwareTree(child, readings);
    }

    private static double? FindSensor(IEnumerable<HardwareSensorReading> sensors, SensorType type)
    {
        var matches = sensors
            .Where(s => s.SensorType.Equals(type.ToString(), StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (matches.Count == 0)
            return null;

        var preferred = type switch
        {
            SensorType.Temperature => matches.FirstOrDefault(s =>
                s.Name.Contains("Package", StringComparison.OrdinalIgnoreCase) ||
                s.Name.Contains("Tctl", StringComparison.OrdinalIgnoreCase) ||
                s.Name.Contains("Tdie", StringComparison.OrdinalIgnoreCase)),
            SensorType.Load => matches.FirstOrDefault(s =>
                s.Name.Contains("Core", StringComparison.OrdinalIgnoreCase) ||
                s.Name.Contains("3D", StringComparison.OrdinalIgnoreCase)),
            _ => null
        };

        return (preferred ?? matches[0]).Value;
    }

    private double ReadCpuUsage()
    {
        if (!GetSystemTimes(out var idle, out var kernel, out var user))
            return 0;

        var idleNow = idle.ToUInt64();
        var totalNow = kernel.ToUInt64() + user.ToUInt64();

        if (!_hasCpuTimes)
        {
            _previousIdle = idleNow;
            _previousTotal = totalNow;
            _hasCpuTimes = true;
            return 0;
        }

        var idleDelta = idleNow - _previousIdle;
        var totalDelta = totalNow - _previousTotal;
        _previousIdle = idleNow;
        _previousTotal = totalNow;

        if (totalDelta == 0)
            return 0;

        return Math.Clamp(100d * (totalDelta - idleDelta) / totalDelta, 0, 100);
    }

    private static (double UsedGb, double TotalGb, double UsagePercent) ReadMemory()
    {
        var status = new MemoryStatusEx();
        if (!GlobalMemoryStatusEx(status) || status.TotalPhysical == 0)
            return (0, 0, 0);

        var total = status.TotalPhysical / 1024d / 1024d / 1024d;
        var used = (status.TotalPhysical - status.AvailablePhysical) / 1024d / 1024d / 1024d;
        return (used, total, 100d * used / total);
    }

    private (double DownloadMbps, double UploadMbps, string AdapterSummary) ReadNetwork()
    {
        long received = 0;
        long sent = 0;
        var adapters = new List<(NetworkInterface Adapter, string Details)>();
        try
        {
            foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (adapter.OperationalStatus != OperationalStatus.Up ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback ||
                    adapter.NetworkInterfaceType == NetworkInterfaceType.Tunnel)
                    continue;

                var stats = adapter.GetIPv4Statistics();
                received += stats.BytesReceived;
                sent += stats.BytesSent;

                var props = adapter.GetIPProperties();
                var ip = string.Join(", ", props.UnicastAddresses
                    .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(a => a.Address.ToString()));
                var gateway = string.Join(", ", props.GatewayAddresses
                    .Where(g => g.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(g => g.Address.ToString()));
                var dns = string.Join(", ", props.DnsAddresses);
                var details = adapter.Name + " · " + (adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ? "Wi-Fi" : adapter.NetworkInterfaceType.ToString()) +
                              " · " + (adapter.Speed > 0 ? (adapter.Speed / 1_000_000d).ToString("0") + " Mbps link" : "link speed unknown") +
                              " · IP " + (string.IsNullOrWhiteSpace(ip) ? "—" : ip) +
                              " · Gateway " + (string.IsNullOrWhiteSpace(gateway) ? "—" : gateway) +
                              " · DNS " + (string.IsNullOrWhiteSpace(dns) ? "—" : dns);
                adapters.Add((adapter, details));
            }
        }
        catch { }

        var now = DateTimeOffset.UtcNow;
        var elapsed = _lastNetworkSample == DateTimeOffset.MinValue ? 0 : (now - _lastNetworkSample).TotalSeconds;
        var downloadDelta = _hasNetworkSample ? Math.Max(0, received - _previousReceived) : 0;
        var uploadDelta = _hasNetworkSample ? Math.Max(0, sent - _previousSent) : 0;
        _previousReceived = received;
        _previousSent = sent;
        _lastNetworkSample = now;
        _hasNetworkSample = true;

        var downloadMbps = elapsed > 0 ? downloadDelta * 8d / elapsed / 1_000_000d : 0;
        var uploadMbps = elapsed > 0 ? uploadDelta * 8d / elapsed / 1_000_000d : 0;

        var wifi = adapters.FirstOrDefault(a => a.Adapter.NetworkInterfaceType == NetworkInterfaceType.Wireless80211);
        var ethernet = adapters.FirstOrDefault(a => a.Adapter.NetworkInterfaceType == NetworkInterfaceType.Ethernet);
        _wifiDetails = wifi.Adapter is null ? "No active Wi-Fi adapter" : wifi.Details;
        _lanDetails = ethernet.Adapter is null ? "No active Ethernet adapter" : ethernet.Details;
        var summary = adapters.Count == 0 ? "No active network adapter" : string.Join(Environment.NewLine, adapters.Select(a => a.Details));

        return (downloadMbps, uploadMbps, summary);
    }

    private long _previousReceived;
    private long _previousSent;
    private DateTimeOffset _lastNetworkSample = DateTimeOffset.MinValue;
    private bool _hasNetworkSample;
    private string _wifiDetails = "No active Wi-Fi adapter";
    private string _lanDetails = "No active Ethernet adapter";
    private string _wifiRadioDetails = "";

    private async Task<double?> ReadPingAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync(IPAddress.Parse("1.1.1.1"), 800)
                .WaitAsync(TimeSpan.FromMilliseconds(950), cancellationToken).ConfigureAwait(false);
            return reply.Status == IPStatus.Success ? reply.RoundtripTime : null;
        }
        catch
        {
            return null;
        }
    }

    private async Task RefreshDnsIfDueAsync(CancellationToken cancellationToken)
    {
        if (DateTimeOffset.Now - _lastDnsCheck < TimeSpan.FromSeconds(5))
            return;

        _lastDnsCheck = DateTimeOffset.Now;
        try
        {
            var addresses = await Dns.GetHostAddressesAsync("example.com", cancellationToken)
                .WaitAsync(TimeSpan.FromSeconds(2), cancellationToken).ConfigureAwait(false);
            _dnsStatus = addresses.Length > 0 ? "Online · domain lookup successful" : "Failed · no DNS results";
        }
        catch
        {
            _dnsStatus = "Failed · domain lookup timed out";
        }
    }

    private void RefreshInventory()
    {
        _inventory.Clear();
        AddWmiDetails("SELECT Name, Manufacturer, ProcessorId, NumberOfCores, NumberOfLogicalProcessors, MaxClockSpeed FROM Win32_Processor",
            "CPU", "Processor", ["Name", "Manufacturer", "NumberOfCores", "NumberOfLogicalProcessors", "MaxClockSpeed"]);
        AddWmiDetails("SELECT Manufacturer, Product, Model FROM Win32_BaseBoard",
            "Motherboard", "Board", ["Manufacturer", "Product", "Model"]);
        AddWmiDetails("SELECT Manufacturer, SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS",
            "Motherboard", "BIOS", ["Manufacturer", "SMBIOSBIOSVersion", "ReleaseDate"]);
        AddWmiDetails("SELECT Name, AdapterRAM, DriverVersion, VideoProcessor FROM Win32_VideoController",
            "GPU", "Graphics adapter", ["Name", "VideoProcessor", "DriverVersion", "AdapterRAM"]);
        AddWmiDetails("SELECT Name, ScreenWidth, ScreenHeight, PNPDeviceID FROM Win32_DesktopMonitor",
            "Displays", "Connected displays", ["Name", "ScreenWidth", "ScreenHeight", "PNPDeviceID"]);
        AddDriverDetails();
        AddAudioDetails();
        RefreshWifiRadioDetails();
        _lastInventoryRefresh = DateTimeOffset.Now;
    }


    private void RefreshWifiRadioDetails()
    {
        _wifiRadioDetails = "";
        try
        {
            var start = new ProcessStartInfo
            {
                FileName = "netsh.exe",
                Arguments = "wlan show interfaces",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                CreateNoWindow = true
            };
            using var process = Process.Start(start);
            if (process is null)
                return;

            if (!process.WaitForExit(1500))
            {
                process.Kill(true);
                return;
            }

            var output = process.StandardOutput.ReadToEnd();
            var ssid = ReadNetshField(output, "SSID");
            var signal = ReadNetshField(output, "Signal");
            var channel = ReadNetshField(output, "Channel");
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(ssid)) parts.Add("SSID: " + ssid);
            if (!string.IsNullOrWhiteSpace(signal)) parts.Add("Signal: " + signal);
            if (!string.IsNullOrWhiteSpace(channel)) parts.Add("Channel: " + channel);
            _wifiRadioDetails = string.Join(" · ", parts);
        }
        catch { }
    }

    private static string ReadNetshField(string output, string field)
    {
        foreach (var line in output.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = line.IndexOf(':');
            if (separator <= 0)
                continue;
            if (line[..separator].Trim().Equals(field, StringComparison.OrdinalIgnoreCase))
                return line[(separator + 1)..].Trim();
        }
        return "";
    }

    private void AddWmiDetails(string query, string group, string label, string[] properties)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            using var results = searcher.Get();
            var index = 0;
            foreach (ManagementObject item in results)
            {
                using (item)
                {
                    index++;
                    foreach (var property in properties)
                    {
                        var value = Convert.ToString(item[property], CultureInfo.InvariantCulture);
                        if (!string.IsNullOrWhiteSpace(value))
                            _inventory.Add(new MonitorDetail(group, index == 1 ? label + " · " + property : label + " " + index + " · " + property, value));
                    }
                }
            }
        }
        catch (Exception ex)
        {
            _inventory.Add(new MonitorDetail(group, label, "Unavailable: " + ex.Message, "Warning"));
        }
    }

    private void AddDriverDetails()
    {
        try
        {
            const string query = "SELECT DeviceName, DeviceClass, DriverVersion, DriverDate, Manufacturer FROM Win32_PnPSignedDriver WHERE DeviceClass='DISPLAY' OR DeviceClass='MEDIA' OR DeviceClass='NET' OR DeviceClass='SYSTEM'";
            using var searcher = new ManagementObjectSearcher(query);
            using var results = searcher.Get();
            foreach (ManagementObject item in results)
            {
                using (item)
                {
                    var name = Convert.ToString(item["DeviceName"]) ?? "Unknown device";
                    var deviceClass = Convert.ToString(item["DeviceClass"]) ?? "Driver";
                    var version = Convert.ToString(item["DriverVersion"]) ?? "Version unavailable";
                    var manufacturer = Convert.ToString(item["Manufacturer"]) ?? "";
                    _inventory.Add(new MonitorDetail("Drivers", name,
                        deviceClass + " · " + version + (string.IsNullOrWhiteSpace(manufacturer) ? "" : " · " + manufacturer)));
                }
            }
        }
        catch (Exception ex)
        {
            _inventory.Add(new MonitorDetail("Drivers", "Driver inventory", "Unavailable: " + ex.Message, "Warning"));
        }
    }

    private void AddAudioDetails()
    {
        try
        {
            using var enumerator = new MMDeviceEnumerator();
            var playback = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active)
                .Select(device => device.FriendlyName).ToList();
            var microphones = enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active)
                .Select(device => device.FriendlyName).ToList();

            _inventory.Add(new MonitorDetail("Audio", "Playback devices",
                playback.Count == 0 ? "No active playback endpoint" : string.Join(" · ", playback)));
            _inventory.Add(new MonitorDetail("Audio", "Microphones",
                microphones.Count == 0 ? "No active microphone endpoint" : string.Join(" · ", microphones)));
            try
            {
                var defaultPlayback = enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                _inventory.Add(new MonitorDetail("Audio", "Default output", defaultPlayback.FriendlyName));
            }
            catch { }
            try
            {
                var defaultMic = enumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
                _inventory.Add(new MonitorDetail("Audio", "Default microphone", defaultMic.FriendlyName));
            }
            catch { }
        }
        catch (Exception ex)
        {
            _inventory.Add(new MonitorDetail("Audio", "Audio endpoints", "Unavailable: " + ex.Message, "Warning"));
        }
    }

    private string GetInventoryValue(string group, string name)
    {
        var exact = _inventory.FirstOrDefault(x => x.Group == group && x.Name.StartsWith(name, StringComparison.OrdinalIgnoreCase));
        if (exact is null)
            return group == "Audio" ? "No device details reported" : "Unavailable";
        return exact.Value;
    }

    public IReadOnlyList<MonitorDetail> GetInventory() => _inventory.ToList();

    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        try { _computer.Close(); } catch { }
    }

    private static bool GetSystemTimes(out NativeFileTime idle, out NativeFileTime kernel, out NativeFileTime user) =>
        GetSystemTimesNative(out idle, out kernel, out user);

    [DllImport("kernel32.dll", SetLastError = true, EntryPoint = "GetSystemTimes")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetSystemTimesNative(out NativeFileTime idle, out NativeFileTime kernel, out NativeFileTime user);

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeFileTime
    {
        public uint Low;
        public uint High;
        public readonly ulong ToUInt64() => ((ulong)High << 32) | Low;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private sealed class MemoryStatusEx
    {
        public uint Length = (uint)Marshal.SizeOf<MemoryStatusEx>();
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true, EntryPoint = "GlobalMemoryStatusEx")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatusEx buffer);
}

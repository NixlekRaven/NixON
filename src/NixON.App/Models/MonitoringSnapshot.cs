namespace NixON.Models;

public sealed class MonitoringSnapshot
{
    public DateTimeOffset CapturedAt { get; init; } = DateTimeOffset.Now;
    public string CpuName { get; init; } = "Detecting...";
    public string GpuName { get; init; } = "Detecting...";
    public string MotherboardName { get; init; } = "Detecting...";
    public string BiosName { get; init; } = "Detecting...";
    public string MemorySummary { get; init; } = "Detecting...";
    public string WifiDetails { get; init; } = "No active Wi-Fi adapter";
    public string LanDetails { get; init; } = "No active Ethernet adapter";
    public string DisplayDetails { get; init; } = "Display information unavailable";
    public string PlaybackDetails { get; init; } = "Audio device information unavailable";
    public string MicrophoneDetails { get; init; } = "Microphone information unavailable";
    public string NetworkDetails { get; init; } = "Waiting for network";
    public string DnsStatus { get; init; } = "Checking...";
    public string SensorStatus { get; init; } = "Hardware sensor provider starting";
    public double CpuUsage { get; init; }
    public double GpuUsage { get; init; }
    public bool HasGpuLoad { get; init; }
    public double RamUsage { get; init; }
    public double? CpuTemperature { get; init; }
    public double? GpuTemperature { get; init; }
    public double? CpuClockMhz { get; init; }
    public double? GpuClockMhz { get; init; }
    public double? CpuPowerWatts { get; init; }
    public double? GpuPowerWatts { get; init; }
    public double? PingMilliseconds { get; init; }
    public double DownloadMbps { get; init; }
    public double UploadMbps { get; init; }
    public double RamUsedGb { get; init; }
    public double RamTotalGb { get; init; }
    public IReadOnlyList<MonitorDetail> Details { get; init; } = [];
}

public sealed record MonitorDetail(string Group, string Name, string Value, string Status = "Available");
public sealed record HardwareSensorReading(string Hardware, string HardwareType, string SensorType, string Name, double Value, string Unit);

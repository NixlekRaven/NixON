using System.Collections.ObjectModel;
using System.Diagnostics;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NixON.Models;
using NixON.Services;

namespace NixON.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly LiveMonitoringService _monitor = new();
    private readonly PerformanceAnalysisService _analysis = new();
    private CancellationTokenSource? _monitorCancellation;
    private MonitoringSnapshot? _previousSnapshot;

    [ObservableProperty] private string _selectedPage = "Overview";
    [ObservableProperty] private bool _isOverview = true;
    [ObservableProperty] private string _monitoringStatus = "STARTING LIVE MONITOR";
    [ObservableProperty] private string _healthStatus = "WAITING";
    [ObservableProperty] private string _lastUpdated = "Collecting first sample...";
    [ObservableProperty] private string _sensorStatus = "Initializing sensor provider...";
    [ObservableProperty] private string _cpuName = "Detecting processor...";
    [ObservableProperty] private string _gpuName = "Detecting graphics...";
    [ObservableProperty] private string _motherboardName = "Detecting motherboard...";
    [ObservableProperty] private string _biosName = "Detecting BIOS...";
    [ObservableProperty] private string _memorySummary = "Detecting memory...";
    [ObservableProperty] private string _wifiDetails = "Detecting Wi-Fi...";
    [ObservableProperty] private string _lanDetails = "Detecting Ethernet...";
    [ObservableProperty] private string _displayDetails = "Detecting displays...";
    [ObservableProperty] private string _playbackDetails = "Detecting audio...";
    [ObservableProperty] private string _microphoneDetails = "Detecting microphones...";
    [ObservableProperty] private string _networkDetails = "Waiting for network...";
    [ObservableProperty] private string _dnsStatus = "Checking DNS...";
    [ObservableProperty] private string _pingText = "—";
    [ObservableProperty] private string _downloadText = "0.00 Mbps";
    [ObservableProperty] private string _uploadText = "0.00 Mbps";
    [ObservableProperty] private string _cpuTemperatureText = "N/A";
    [ObservableProperty] private string _gpuTemperatureText = "N/A";
    [ObservableProperty] private string _cpuClockText = "N/A";
    [ObservableProperty] private string _gpuClockText = "N/A";
    [ObservableProperty] private string _cpuPowerText = "N/A";
    [ObservableProperty] private string _gpuPowerText = "N/A";
    [ObservableProperty] private double _cpuUsage;
    [ObservableProperty] private double _gpuUsage;
    [ObservableProperty] private bool _hasGpuLoad;
    [ObservableProperty] private double _ramUsage;
    [ObservableProperty] private string _cpuUsageText = "0%";
    [ObservableProperty] private string _gpuUsageText = "N/A";
    [ObservableProperty] private string _ramUsageText = "0%";
    [ObservableProperty] private string _ramCapacityText = "—";
    [ObservableProperty] private string _analysisSummary = "Waiting for telemetry...";
    [ObservableProperty] private string _appVersion = "0.1.0";

    public ObservableCollection<string> NavigationItems { get; } =
    [
        "Overview", "Motherboard", "CPU", "GPU", "RAM", "Drivers",
        "Monitors", "Audio & Mic", "Network", "Analysis"
    ];

    public ObservableCollection<MonitorDetail> Details { get; } = [];
    public ObservableCollection<string> AnalysisFindings { get; } = [];

    public void StartMonitoring()
    {
        if (_monitorCancellation is not null)
            return;

        _monitorCancellation = new CancellationTokenSource();
        MonitoringStatus = "LIVE · 1 SECOND SAMPLING";
        _ = MonitorLoopAsync(_monitorCancellation.Token);
    }

    public void StopMonitoring()
    {
        _monitorCancellation?.Cancel();
        _monitorCancellation?.Dispose();
        _monitorCancellation = null;
        _monitor.Dispose();
        MonitoringStatus = "MONITORING STOPPED";
    }

    [RelayCommand]
    private void Navigate(string? page)
    {
        if (string.IsNullOrWhiteSpace(page) || !NavigationItems.Contains(page))
            return;

        SelectedPage = page;
        RefreshVisibleDetails();
    }

    private async Task MonitorLoopAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            var timer = Stopwatch.StartNew();
            try
            {
                var snapshot = await Task.Run(() => _monitor.CaptureAsync(cancellationToken), cancellationToken).ConfigureAwait(false);
                var findings = _analysis.Analyze(snapshot, _previousSnapshot);
                var health = _analysis.GetHealthLabel(snapshot);
                _previousSnapshot = snapshot;

                await Dispatcher.UIThread.InvokeAsync(() => ApplySnapshot(snapshot, findings, health));
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                await Dispatcher.UIThread.InvokeAsync(() =>
                {
                    MonitoringStatus = "PARTIAL DATA · " + ex.Message;
                    LastUpdated = "Last successful sample: " + DateTime.Now.ToString("HH:mm:ss");
                });
            }

            var remaining = TimeSpan.FromSeconds(1) - timer.Elapsed;
            if (remaining > TimeSpan.Zero)
            {
                try { await Task.Delay(remaining, cancellationToken).ConfigureAwait(false); }
                catch (OperationCanceledException) { break; }
            }
        }
    }

    private void ApplySnapshot(MonitoringSnapshot snapshot, IReadOnlyList<string> findings, string health)
    {
        CpuName = snapshot.CpuName;
        GpuName = snapshot.GpuName;
        MotherboardName = snapshot.MotherboardName;
        BiosName = snapshot.BiosName;
        MemorySummary = snapshot.MemorySummary;
        WifiDetails = snapshot.WifiDetails;
        LanDetails = snapshot.LanDetails;
        DisplayDetails = snapshot.DisplayDetails;
        PlaybackDetails = snapshot.PlaybackDetails;
        MicrophoneDetails = snapshot.MicrophoneDetails;
        NetworkDetails = snapshot.NetworkDetails;
        DnsStatus = snapshot.DnsStatus;
        SensorStatus = snapshot.SensorStatus;

        CpuUsage = snapshot.CpuUsage;
        GpuUsage = snapshot.GpuUsage;
        RamUsage = snapshot.RamUsage;
        CpuUsageText = snapshot.CpuUsage.ToString("0") + "%";
        HasGpuLoad = snapshot.HasGpuLoad;
        GpuUsageText = snapshot.HasGpuLoad ? snapshot.GpuUsage.ToString("0") + "%" : "N/A";
        RamUsageText = snapshot.RamUsage.ToString("0") + "%";
        RamCapacityText = snapshot.RamUsedGb.ToString("0.0") + " / " + snapshot.RamTotalGb.ToString("0.0") + " GB";
        CpuTemperatureText = FormatSensor(snapshot.CpuTemperature, "°C");
        GpuTemperatureText = FormatSensor(snapshot.GpuTemperature, "°C");
        CpuClockText = FormatSensor(snapshot.CpuClockMhz, " MHz");
        GpuClockText = FormatSensor(snapshot.GpuClockMhz, " MHz");
        CpuPowerText = FormatSensor(snapshot.CpuPowerWatts, " W");
        GpuPowerText = FormatSensor(snapshot.GpuPowerWatts, " W");
        PingText = snapshot.PingMilliseconds.HasValue ? snapshot.PingMilliseconds.Value.ToString("0.0") + " ms" : "Timeout";
        DownloadText = snapshot.DownloadMbps.ToString("0.00") + " Mbps";
        UploadText = snapshot.UploadMbps.ToString("0.00") + " Mbps";
        HealthStatus = health;
        MonitoringStatus = "LIVE · 1 SECOND SAMPLING";
        LastUpdated = "Updated " + snapshot.CapturedAt.ToLocalTime().ToString("HH:mm:ss");

        AnalysisFindings.Clear();
        foreach (var finding in findings)
            AnalysisFindings.Add(finding);
        AnalysisSummary = findings.Count == 1 &&
                          findings[0].StartsWith("No unusual", StringComparison.Ordinal)
            ? "No abnormal readings detected"
            : findings.Count + " condition(s) to review";

        _latestDetails = snapshot.Details;
        RefreshVisibleDetails();
    }

    private IReadOnlyList<MonitorDetail> _latestDetails = [];

    private void RefreshVisibleDetails()
    {
        Details.Clear();
        var group = SelectedPage switch
        {
            "Motherboard" => "Motherboard",
            "CPU" => "CPU",
            "GPU" => "GPU",
            "RAM" => "Memory",
            "Drivers" => "Drivers",
            "Monitors" => "Displays",
            "Audio & Mic" => "Audio",
            "Network" => "Network",
            "Analysis" => "Analysis",
            _ => ""
        };

        if (SelectedPage == "Overview")
            return;

        if (SelectedPage == "Analysis")
        {
            foreach (var finding in AnalysisFindings)
                Details.Add(new MonitorDetail("Analysis", "Automatic finding", finding));
            return;
        }

        foreach (var detail in _latestDetails.Where(d =>
                     string.IsNullOrEmpty(group) ||
                     d.Group.Equals(group, StringComparison.OrdinalIgnoreCase)))
            Details.Add(detail);
    }

    private static string FormatSensor(double? value, string suffix) =>
        value.HasValue ? value.Value.ToString("0.0") + suffix : "N/A";

    partial void OnSelectedPageChanged(string value)
    {
        IsOverview = value == "Overview";
        RefreshVisibleDetails();
    }
}

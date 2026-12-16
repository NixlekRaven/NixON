using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NixON.Services;

namespace NixON.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly SystemSnapshotService _system = new();

    [ObservableProperty] private string _selectedPage = "Overview";
    [ObservableProperty] private string _hostName = Environment.MachineName;
    [ObservableProperty] private string _operatingSystem = Environment.OSVersion.VersionString;
    [ObservableProperty] private string _appVersion = "0.0.1";
    [ObservableProperty] private string _statusMessage = "Local session · No account required";

    public string[] NavigationItems { get; } =
    [
        "Overview", "System Information", "Hardware Monitor", "File Manager",
        "Security Center", "Network Toolkit", "Universal Launcher", "Game Center",
        "Application Manager", "Storage & Cleanup", "Process Manager", "Tools Library",
        "Settings"
    ];

    public string ProcessorName => _system.GetProcessorName();
    public string TotalMemory => _system.GetPhysicalMemorySummary();
    public string WindowsVersion => _system.GetWindowsVersion();

    [RelayCommand]
    private void Navigate(string? page)
    {
        if (!string.IsNullOrWhiteSpace(page))
            SelectedPage = page;
    }
}

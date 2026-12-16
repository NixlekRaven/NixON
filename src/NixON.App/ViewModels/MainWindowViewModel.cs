using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NixON.Services;

namespace NixON.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly SystemSnapshotService _system = new();

    [ObservableProperty] private string _selectedPage = "Overview";
    [ObservableProperty] private string _pageSubtitle = "Your PC, at a glance.";
    [ObservableProperty] private string _pageStatus = "READY";
    [ObservableProperty] private string _pageDescription = "Your local PC overview is available. Choose a module from the sidebar to see its current development status.";
    [ObservableProperty] private bool _isOverview = true;
    [ObservableProperty] private bool _isModulePage;
    [ObservableProperty] private bool _sidebarExpanded;
    [ObservableProperty] private double _sidebarWidth = 76;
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

    public void SetSidebarExpanded(bool expanded)
    {
        SidebarExpanded = expanded;
        SidebarWidth = expanded ? 258 : 76;
    }

    [RelayCommand]
    private void Navigate(string? page)
    {
        if (string.IsNullOrWhiteSpace(page))
            return;

        SelectedPage = page;
        IsOverview = string.Equals(page, "Overview", StringComparison.Ordinal);
        IsModulePage = !IsOverview;

        if (IsOverview)
        {
            PageSubtitle = "Your PC, at a glance.";
            PageStatus = "READY";
            PageDescription = "Your local PC overview is available. Choose a module from the sidebar to see its current development status.";
            return;
        }

        PageSubtitle = GetPageSubtitle(page);
        PageStatus = "COMING IN A FUTURE UPDATE";
        PageDescription = GetPageDescription(page);
    }

    private static string GetPageSubtitle(string page) => page switch
    {
        "System Information" => "Explore the details of your Windows device.",
        "Hardware Monitor" => "Monitor temperatures, utilization, and component health.",
        "File Manager" => "Browse and organize files with clear action controls.",
        "Security Center" => "Review Windows security status and scan options.",
        "Network Toolkit" => "Inspect your connection and run network diagnostics.",
        "Universal Launcher" => "Find and launch applications from one place.",
        "Game Center" => "Keep your installed games and launch options together.",
        "Application Manager" => "Review installed applications and their details.",
        "Storage & Cleanup" => "Understand disk usage before choosing what to clean.",
        "Process Manager" => "Review running processes and startup applications.",
        "Tools Library" => "A home for useful built-in and optional utilities.",
        "Settings" => "Configure how NixON behaves on this device.",
        _ => "NixON module"
    };

    private static string GetPageDescription(string page) => page switch
    {
        "System Information" => "This module is not implemented in v0.0.1 yet. The current dashboard only displays a small set of basic system details. A fuller hardware and Windows inventory is planned.",
        "Hardware Monitor" => "Live sensor monitoring is not available in v0.0.1. NixON will only show readings when a supported sensor source reports real values; it will not invent temperatures or utilization figures.",
        "File Manager" => "File browsing and file operations are not available in this build. When added, destructive actions will require a preview and your confirmation.",
        "Security Center" => "Security scanning and Defender status integration are not available in this build. NixON will not disable Defender or automatically delete or quarantine files.",
        "Network Toolkit" => "Network diagnostics and connection tools are not available in this build. They are planned for a later update.",
        "Universal Launcher" => "Application search and custom launch shortcuts are not available in this build.",
        "Game Center" => "Game library detection and game launching are not available in this build.",
        "Application Manager" => "Installed-app inventory and management actions are not available in this build.",
        "Storage & Cleanup" => "Disk analysis and cleanup tools are not available in this build. Any future cleanup action will show what it intends to remove before asking for confirmation.",
        "Process Manager" => "Process inspection and startup management are not available in this build.",
        "Tools Library" => "The tools library has not been populated yet. Utilities will be added after their safety and reliability are verified.",
        "Settings" => "The settings page is not implemented in v0.0.1. This build uses its default appearance and local-only behavior.",
        _ => "This module is planned but is not implemented in v0.0.1."
    };
}

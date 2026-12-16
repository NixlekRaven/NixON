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
    [ObservableProperty] private string _pagePurpose = "A local command center for your Windows PC.";
    [ObservableProperty] private string _pageDataSource = "Windows system information available to the current user.";
    [ObservableProperty] private string _pageRequirements = "No additional permissions required for the current overview.";
    [ObservableProperty] private string _pageSafety = "Read-only overview. No system settings or files are changed.";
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
            PagePurpose = "A local command center for your Windows PC.";
            PageDataSource = "Windows environment details and basic processor and physical-memory information.";
            PageRequirements = "No additional permissions required for the current overview.";
            PageSafety = "Read-only overview. No system settings or files are changed.";
            return;
        }

        PageSubtitle = GetPageSubtitle(page);
        PageStatus = "COMING IN A FUTURE UPDATE";
        PageDescription = GetPageDescription(page);
        PagePurpose = GetPagePurpose(page);
        PageDataSource = GetPageDataSource(page);
        PageRequirements = GetPageRequirements(page);
        PageSafety = GetPageSafety(page);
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
    private static string GetPagePurpose(string page) => page switch
    {
        "System Information" => "Present a clear inventory of Windows, firmware, processor, memory, graphics, storage, and connected devices.",
        "Hardware Monitor" => "Show trustworthy live readings for supported components, including utilization, temperatures, fan speeds, and health where available.",
        "File Manager" => "Browse folders, inspect file details, and perform deliberate file operations from one workspace.",
        "Security Center" => "Bring together Windows security status and optional, user-controlled scanning tools.",
        "Network Toolkit" => "Help diagnose connectivity, inspect network configuration, and run common network checks.",
        "Universal Launcher" => "Search for installed applications and manage convenient launch shortcuts.",
        "Game Center" => "Collect detected games and provide a central place to launch them.",
        "Application Manager" => "Review installed applications and their publisher, version, and available management options.",
        "Storage & Cleanup" => "Explain disk capacity and space usage, then let you review cleanup candidates before any removal.",
        "Process Manager" => "Inspect running processes and startup entries with clear explanations before management actions.",
        "Tools Library" => "Discover built-in utilities and optional integrations with their requirements clearly stated.",
        "Settings" => "Control NixON appearance, animation, privacy, and application behavior.",
        _ => "A focused workspace for this NixON module."
    };

    private static string GetPageDataSource(string page) => page switch
    {
        "System Information" => "Planned sources: Windows APIs, WMI/CIM, and device enumeration. Each field will identify when Windows does not provide a value.",
        "Hardware Monitor" => "Planned sources: supported Windows sensor interfaces and compatible hardware providers. Unsupported sensors will be marked unavailable.",
        "File Manager" => "Planned source: the local Windows file system, limited by the signed-in account's access rights.",
        "Security Center" => "Planned sources: Windows Security Center and Microsoft Defender status; optional scanners will be identified separately.",
        "Network Toolkit" => "Planned sources: Windows network configuration, DNS, routing, and standard diagnostic utilities.",
        "Universal Launcher" => "Planned sources: Windows application registrations, Start Menu shortcuts, and user-managed entries.",
        "Game Center" => "Planned sources: installed game launchers and user-selected library folders where supported.",
        "Application Manager" => "Planned sources: Windows installed-app registrations and package inventory; no unsupported registry scraping will be presented as complete.",
        "Storage & Cleanup" => "Planned sources: Windows volume information and a scan of locations selected for analysis.",
        "Process Manager" => "Planned sources: Windows process and startup enumeration APIs.",
        "Tools Library" => "Each tool will disclose whether it is built in, supplied by Windows, or provided by an optional third party.",
        "Settings" => "Planned source: local NixON configuration stored on this device. No cloud account is required.",
        _ => "The data source will be documented when this module is implemented."
    };

    private static string GetPageRequirements(string page) => page switch
    {
        "File Manager" => "Standard user access for ordinary folders. Windows may require elevated permission for protected locations.",
        "Security Center" => "Some Defender details may require Windows Security services. Optional third-party scanners must be installed separately.",
        "Network Toolkit" => "Most diagnostics use standard user access; changing adapter or firewall settings may require administrator approval.",
        "Process Manager" => "Standard process details are planned. Elevated access may be needed to inspect or manage protected processes.",
        "Storage & Cleanup" => "Disk analysis should work as a standard user; protected cleanup locations may require administrator approval.",
        "Settings" => "Standard user access. Settings will remain local to this Windows profile.",
        _ => "No extra permission is expected for read-only inspection. Any elevated action will request permission only when needed."
    };

    private static string GetPageSafety(string page) => page switch
    {
        "File Manager" => "File changes will show the selected items and intended operation before confirmation. No silent bulk deletion.",
        "Security Center" => "NixON will not disable Defender, silently delete files, or upload samples. Quarantine and removal remain explicit user decisions.",
        "Network Toolkit" => "Diagnostics are read-only by default. Configuration changes will be separated and confirmed.",
        "Storage & Cleanup" => "Cleanup candidates will be previewed with paths and sizes. Nothing is removed automatically.",
        "Process Manager" => "Inspection is read-only by default. Ending processes or changing startup behavior will require confirmation.",
        "Application Manager" => "Uninstall or modify actions will identify the application and invoke the relevant Windows workflow only after confirmation.",
        "Settings" => "Privacy-sensitive options will be explicit. Telemetry is off by default and no account is required.",
        _ => "Read-only behavior by default. Any future action that changes system state will explain its effect and ask for confirmation."
    };

}

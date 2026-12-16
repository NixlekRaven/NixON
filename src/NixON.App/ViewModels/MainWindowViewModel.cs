using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NixON.Services;

namespace NixON.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly SystemSnapshotService _system = new();
    private readonly ModuleExplorerService _modules = new();

    [ObservableProperty] private string _selectedPage = "Overview";
    [ObservableProperty] private string _pageSubtitle = "Your PC, at a glance.";
    [ObservableProperty] private string _pageStatus = "LOCAL SNAPSHOT";
    [ObservableProperty] private string _pageDescription = "A read-only view of information Windows makes available to your current account.";
    [ObservableProperty] private string _pagePurpose = "A local command center for your Windows PC.";
    [ObservableProperty] private string _pageDataSource = "Windows APIs, WMI, local registry inventory, and local file-system metadata where applicable.";
    [ObservableProperty] private string _pageRequirements = "Standard user permissions. Some Windows-protected details may be unavailable.";
    [ObservableProperty] private string _pageSafety = "Read-only by default. NixON does not delete files, terminate processes, or change system settings.";
    [ObservableProperty] private bool _isOverview = true;
    [ObservableProperty] private bool _isModulePage;
    [ObservableProperty] private bool _sidebarExpanded;
    [ObservableProperty] private double _sidebarWidth = 76;
    [ObservableProperty] private string _hostName = Environment.MachineName;
    [ObservableProperty] private string _operatingSystem = Environment.OSVersion.VersionString;
    [ObservableProperty] private string _appVersion = "0.1.0";
    [ObservableProperty] private string _statusMessage = "Local session · No account required";
    [ObservableProperty] private string _pageActionLabel = "OPEN WINDOWS TOOL";
    [ObservableProperty] private string _lastUpdated = "Not refreshed yet";

    public ObservableCollection<ModuleEntry> ModuleEntries { get; } = [];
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

    public MainWindowViewModel() => RefreshModule();

    public void SetSidebarExpanded(bool expanded)
    {
        SidebarExpanded = expanded;
        SidebarWidth = expanded ? 258 : 76;
    }

    [RelayCommand]
    private void Navigate(string? page)
    {
        if (string.IsNullOrWhiteSpace(page) || !NavigationItems.Contains(page))
            return;

        SelectedPage = page;
        IsOverview = string.Equals(page, "Overview", StringComparison.Ordinal);
        IsModulePage = !IsOverview;
        PageSubtitle = GetPageSubtitle(page);
        PagePurpose = GetPagePurpose(page);
        PageDataSource = GetPageDataSource(page);
        PageRequirements = GetPageRequirements(page);
        PageSafety = GetPageSafety(page);
        PageDescription = GetPageDescription(page);
        PageActionLabel = page == "Overview" ? "OPEN SYSTEM INFORMATION" : page switch
        {
            "File Manager" => "OPEN FILE EXPLORER",
            "Security Center" => "OPEN WINDOWS SECURITY",
            "Network Toolkit" => "OPEN NETWORK SETTINGS",
            "Application Manager" => "OPEN INSTALLED APPS",
            "Storage & Cleanup" => "OPEN STORAGE SETTINGS",
            "Process Manager" or "Hardware Monitor" => "OPEN TASK MANAGER",
            "System Information" => "OPEN SYSTEM INFORMATION",
            "Tools Library" => "OPEN CONTROL PANEL",
            "Settings" => "OPEN WINDOWS SETTINGS",
            _ => "OPEN WINDOWS TOOL"
        };
        RefreshModule();
    }

    [RelayCommand]
    private void RefreshModule()
    {
        ModuleEntries.Clear();
        foreach (var entry in _modules.GetEntries(SelectedPage))
            ModuleEntries.Add(entry);
        LastUpdated = $"Updated {DateTime.Now:HH:mm:ss}";
        PageStatus = "LOCAL READ-ONLY DATA";
    }

    [RelayCommand]
    private void OpenModuleTool()
    {
        try
        {
            _modules.OpenModule(SelectedPage == "Overview" ? "System Information" : SelectedPage);
            StatusMessage = $"Opened the Windows tool for {SelectedPage}.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Could not open the Windows tool: {ex.Message}";
        }
    }

    private static string GetPageSubtitle(string page) => page switch
    {
        "Overview" => "Your PC, at a glance.",
        "System Information" => "A detailed inventory of your Windows device.",
        "Hardware Monitor" => "Live values Windows can report reliably.",
        "File Manager" => "Your standard user folders, without risky file operations.",
        "Security Center" => "A transparent view of registered security information.",
        "Network Toolkit" => "Network adapters, addresses, gateways, and DNS.",
        "Universal Launcher" => "Start Menu shortcuts discovered on this PC.",
        "Game Center" => "Common PC game launchers detected on this device.",
        "Application Manager" => "Installed application inventory from Windows registration.",
        "Storage & Cleanup" => "Drive capacity and free-space information.",
        "Process Manager" => "A read-only view of running processes and memory use.",
        "Tools Library" => "Useful Windows utilities with direct access.",
        "Settings" => "Privacy, appearance, and application behavior.",
        _ => "NixON module"
    };

    private static string GetPageDescription(string page) => page switch
    {
        "Overview" => "A read-only snapshot of your local Windows device.",
        "System Information" => "Hardware and operating-system details collected from Windows WMI. Missing fields are shown as unavailable.",
        "Hardware Monitor" => "CPU load and memory counters are sampled from Windows. Temperatures and fan speeds remain unavailable unless a verified sensor provider is added.",
        "File Manager" => "Displays standard user folders and item counts. File deletion, movement, and renaming are intentionally not enabled.",
        "Security Center" => "Shows registered antivirus product names when Windows Security Center exposes them. This is not a malware scan or a guarantee of active protection.",
        "Network Toolkit" => "Lists network adapters and their current addresses. No adapter, DNS, firewall, or routing configuration is changed.",
        "Universal Launcher" => "Lists Start Menu shortcuts found in common Windows locations. The full shortcut launch/search experience is still being expanded.",
        "Game Center" => "Checks common installation paths for popular game launchers. It does not claim to index every game library.",
        "Application Manager" => "Reads installed-app registration entries. Uninstall and modification actions remain delegated to Windows Settings.",
        "Storage & Cleanup" => "Shows mounted drive capacity and free space. Cleanup is a preview-only area; no files are removed.",
        "Process Manager" => "Lists running processes and working-set memory. Ending processes and editing startup entries are not enabled.",
        "Tools Library" => "Provides a catalog of built-in Windows utilities; opening a tool hands control to Windows.",
        "Settings" => "Shows the current privacy and behavior baseline. Editable in-app preferences are being expanded.",
        _ => "Local module information."
    };

    private static string GetPagePurpose(string page) => page switch
    {
        "System Information" => "Present Windows, firmware, processor, memory, graphics, motherboard, and storage details.",
        "Hardware Monitor" => "Display verified resource readings without fabricating unsupported sensor values.",
        "File Manager" => "Provide a safe starting point for browsing the user's standard folders.",
        "Security Center" => "Surface Windows security registration while leaving protection decisions to Windows.",
        "Network Toolkit" => "Explain local connectivity configuration for troubleshooting.",
        "Universal Launcher" => "Collect common Start Menu shortcuts in one place.",
        "Game Center" => "Identify common game launcher installations.",
        "Application Manager" => "Inventory registered desktop applications.",
        "Storage & Cleanup" => "Show storage capacity before any cleanup decision.",
        "Process Manager" => "Inspect running processes without terminating them.",
        "Tools Library" => "Make trusted Windows utilities easier to find.",
        "Settings" => "Explain NixON's local-first defaults and current preferences.",
        _ => "A local command center for your Windows PC."
    };

    private static string GetPageDataSource(string page) => page switch
    {
        "System Information" => "Windows Management Instrumentation (WMI): operating system, processor, baseboard, BIOS, video controller, and computer system.",
        "Hardware Monitor" => "Win32_Processor and Win32_OperatingSystem counters. Temperature/fan sensors are not exposed by this source.",
        "File Manager" => "Known Windows user folders and local directory metadata.",
        "Security Center" => "Windows Security Center root\\SecurityCenter2 registration, when available.",
        "Network Toolkit" => "System.Net.NetworkInformation adapter and IP configuration APIs.",
        "Universal Launcher" => "Common and current-user Windows Start Menu shortcut directories.",
        "Game Center" => "Common installation paths for Steam, Epic Games Launcher, EA app, and GOG GALAXY.",
        "Application Manager" => "Current-user and local-machine uninstall registry entries, 32-bit and 64-bit views.",
        "Storage & Cleanup" => "DriveInfo mounted-volume capacity and free-space counters.",
        "Process Manager" => "Windows process enumeration and process working-set counters.",
        "Tools Library" => "Windows built-in executable and management console names.",
        "Settings" => "NixON's current local application defaults; no cloud account is used.",
        _ => "Local Windows information."
    };

    private static string GetPageRequirements(string page) => page switch
    {
        "File Manager" => "Standard user access. Protected folders may be inaccessible.",
        "Security Center" => "Windows Security Center service and registration may be unavailable on some systems.",
        "Network Toolkit" => "Standard user access; disconnected adapters are still listed.",
        "Application Manager" => "Some per-user or packaged apps may not appear in classic uninstall registry entries.",
        "Process Manager" => "Protected process details may be restricted by Windows.",
        _ => "Standard user permissions. No administrator elevation is requested by NixON."
    };

    private static string GetPageSafety(string page) => page switch
    {
        "File Manager" => "Read-only folder overview. No file content is opened, moved, renamed, or deleted.",
        "Security Center" => "No scan is performed. Defender is never disabled; no files are quarantined or uploaded.",
        "Network Toolkit" => "Read-only inspection. No network settings are changed.",
        "Storage & Cleanup" => "No cleanup is performed and no files are removed.",
        "Process Manager" => "Read-only process list. No process is terminated and startup settings are not changed.",
        "Application Manager" => "Read-only inventory. Uninstall operations are handled by Windows Settings.",
        _ => "Read-only by default. Opening a Windows utility transfers control to that Windows application."
    };
}

using Microsoft.Win32;
using System.Diagnostics;
using System.Management;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace NixON.Services;

public sealed record ModuleEntry(string Title, string Value, string Detail);

public sealed class ModuleExplorerService
{
    public IReadOnlyList<ModuleEntry> GetEntries(string page)
    {
        try
        {
            return page switch
            {
                "Overview" => Overview(),
                "System Information" => SystemInformation(),
                "Hardware Monitor" => HardwareMonitor(),
                "File Manager" => FileManager(),
                "Security Center" => SecurityCenter(),
                "Network Toolkit" => NetworkToolkit(),
                "Universal Launcher" => UniversalLauncher(),
                "Game Center" => GameCenter(),
                "Application Manager" => ApplicationManager(),
                "Storage & Cleanup" => Storage(),
                "Process Manager" => ProcessManager(),
                "Tools Library" => ToolsLibrary(),
                "Settings" => Settings(),
                _ => [new("Module", "Unavailable", "No module is registered for this page.")]
            };
        }
        catch (Exception ex)
        {
            return [new("Module data unavailable", ex.GetType().Name, "NixON could not read this information. No changes were made to your system.")];
        }
    }

    public void OpenModule(string page)
    {
        var target = page switch
        {
            "File Manager" => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Security Center" => "windowsdefender:",
            "Network Toolkit" => "ms-settings:network-status",
            "Universal Launcher" => Environment.GetFolderPath(Environment.SpecialFolder.StartMenu),
            "Game Center" => Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            "Application Manager" => "ms-settings:appsfeatures",
            "Storage & Cleanup" => "ms-settings:storagesense",
            "Process Manager" => "taskmgr.exe",
            "Tools Library" => "control.exe",
            "Settings" => "ms-settings:",
            "System Information" => "msinfo32.exe",
            "Hardware Monitor" => "taskmgr.exe",
            _ => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
        };

        Process.Start(new ProcessStartInfo { FileName = target, UseShellExecute = true });
    }

    private static IReadOnlyList<ModuleEntry> Overview()
    {
        var result = new List<ModuleEntry>
        {
            new("Computer", Environment.MachineName, "Local Windows device"),
            new("Windows", GetWmi("SELECT Caption, Version, BuildNumber FROM Win32_OperatingSystem", "Caption") ?? Environment.OSVersion.VersionString, "Operating system"),
            new("Processor", GetWmi("SELECT Name FROM Win32_Processor", "Name") ?? "Unavailable", "Reported by Windows WMI"),
            new("Installed memory", GetWmi("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem", "TotalPhysicalMemory") is string bytes && ulong.TryParse(bytes, out var ram) ? $"{ram / 1073741824d:0.0} GB" : "Unavailable", "Physical memory capacity")
        };
        result.AddRange(GetDrives());
        return result;
    }

    private static IReadOnlyList<ModuleEntry> SystemInformation()
    {
        var entries = new List<ModuleEntry>
        {
            new("Windows edition", GetWmi("SELECT Caption FROM Win32_OperatingSystem", "Caption") ?? "Unavailable", "Win32_OperatingSystem"),
            new("Version / build", $"{GetWmi("SELECT Version FROM Win32_OperatingSystem", "Version") ?? "Unavailable"} / {GetWmi("SELECT BuildNumber FROM Win32_OperatingSystem", "BuildNumber") ?? "Unavailable"}", "Windows version and build"),
            new("Processor", GetWmi("SELECT Name FROM Win32_Processor", "Name") ?? "Unavailable", "Win32_Processor"),
            new("Motherboard", GetWmi("SELECT Product FROM Win32_BaseBoard", "Product") ?? "Unavailable", "Win32_BaseBoard"),
            new("BIOS", GetWmi("SELECT SMBIOSBIOSVersion FROM Win32_BIOS", "SMBIOSBIOSVersion") ?? "Unavailable", "Win32_BIOS"),
            new("Graphics", GetWmi("SELECT Name FROM Win32_VideoController", "Name") ?? "Unavailable", "Win32_VideoController")
        };
        entries.AddRange(Overview().Where(x => x.Title == "Installed memory"));
        entries.AddRange(GetDrives());
        return entries;
    }

    private static IReadOnlyList<ModuleEntry> HardwareMonitor()
    {
        var entries = new List<ModuleEntry>();
        var cpu = GetWmi("SELECT LoadPercentage FROM Win32_Processor", "LoadPercentage");
        entries.Add(new("CPU utilization", cpu is not null ? $"{cpu}%" : "Unavailable", "Windows WMI sample; refresh to request a new reading."));
        var total = GetWmi("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem", "TotalVisibleMemorySize");
        var free = GetWmi("SELECT FreePhysicalMemory FROM Win32_OperatingSystem", "FreePhysicalMemory");
        if (ulong.TryParse(total, out var totalKb) && ulong.TryParse(free, out var freeKb) && totalKb > 0)
        {
            var used = totalKb - Math.Min(totalKb, freeKb);
            entries.Add(new("Memory in use", $"{used / 1048576d:0.0} GB / {totalKb / 1048576d:0.0} GB", $"{used * 100d / totalKb:0}% used · Windows memory counters"));
        }
        else entries.Add(new("Memory in use", "Unavailable", "Windows did not return memory counters."));
        entries.Add(new("CPU / GPU temperatures", "Not available", "This PC does not expose a verified sensor source through the current NixON build. No temperature is estimated."));
        entries.Add(new("Fan speeds", "Not available", "Requires a compatible hardware sensor provider."));
        entries.Add(new("Refresh interval", "On demand", "Use Refresh to request a new Windows snapshot."));
        return entries;
    }

    private static IReadOnlyList<ModuleEntry> FileManager()
    {
        var entries = new List<ModuleEntry>();
        foreach (var name in new[] { "Desktop", "Documents", "Downloads", "Pictures", "Videos", "Music" })
        {
            var path = Environment.GetFolderPath(name switch
            {
                "Desktop" => Environment.SpecialFolder.DesktopDirectory,
                "Documents" => Environment.SpecialFolder.MyDocuments,
                "Pictures" => Environment.SpecialFolder.MyPictures,
                "Videos" => Environment.SpecialFolder.MyVideos,
                "Music" => Environment.SpecialFolder.MyMusic,
                _ => Environment.SpecialFolder.UserProfile
            });
            if (name == "Downloads") path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (!string.IsNullOrWhiteSpace(path) && Directory.Exists(path))
            {
                var count = 0;
                try { count = Directory.EnumerateFileSystemEntries(path).Take(10000).Count(); } catch { }
                entries.Add(new(name, path, $"{count} immediate items · standard user access"));
            }
            else entries.Add(new(name, "Folder unavailable", "The standard Windows folder was not found."));
        }
        entries.Add(new("Safety", "Read-only overview", "Open Folder opens your user profile in File Explorer. NixON does not move, rename, or delete files in this build."));
        return entries;
    }

    private static IReadOnlyList<ModuleEntry> SecurityCenter()
    {
        var entries = new List<ModuleEntry>
        {
            new("Windows Security", "Available through Windows", "Use Open Windows Tool to view the authoritative Windows Security interface."),
            new("Defender status", "Not independently verified", "This build does not interpret undocumented or ambiguous security status flags."),
            new("Scanning", "Not performed", "NixON has not scanned files and makes no malware verdict."),
            new("Protection policy", "No changes", "NixON does not disable Defender, quarantine files, or upload samples.")
        };
        try
        {
            using var searcher = new ManagementObjectSearcher(@"root\SecurityCenter2", "SELECT displayName FROM AntiVirusProduct");
            var products = searcher.Get().Cast<ManagementObject>().Select(x => x["displayName"]?.ToString()).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToArray();
            entries.Insert(1, new("Registered antivirus products", products.Length > 0 ? string.Join(", ", products) : "None reported", "Windows Security Center registration only; this is not proof of real-time protection."));
        }
        catch { entries.Insert(1, new("Registered antivirus products", "Unavailable", "Windows Security Center did not provide this inventory to the current account.")); }
        return entries;
    }

    private static IReadOnlyList<ModuleEntry> NetworkToolkit()
    {
        var entries = new List<ModuleEntry>();
        foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces().Where(x => x.NetworkInterfaceType != NetworkInterfaceType.Loopback))
        {
            var properties = adapter.GetIPProperties();
            var ipv4 = properties.UnicastAddresses.Where(x => x.Address.AddressFamily == AddressFamily.InterNetwork).Select(x => x.Address.ToString());
            var gateway = properties.GatewayAddresses.Select(x => x.Address.ToString()).Where(x => x != "0.0.0.0");
            var dns = properties.DnsAddresses.Select(x => x.ToString()).Take(3);
            entries.Add(new(adapter.Name, adapter.OperationalStatus.ToString(), $"Type: {adapter.NetworkInterfaceType} · IPv4: {string.Join(", ", ipv4.DefaultIfEmpty("—"))} · Gateway: {string.Join(", ", gateway.DefaultIfEmpty("—"))} · DNS: {string.Join(", ", dns.DefaultIfEmpty("—"))}"));
        }
        if (entries.Count == 0) entries.Add(new("Network adapters", "Unavailable", "Windows did not return any network adapters."));
        entries.Add(new("Diagnostics", "Not run automatically", "Use Windows Network settings for its built-in troubleshooter. NixON does not change adapter or firewall settings."));
        return entries;
    }

    private static IReadOnlyList<ModuleEntry> UniversalLauncher()
    {
        var roots = new[]
        {
            Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu),
            Environment.GetFolderPath(Environment.SpecialFolder.StartMenu)
        }.Where(Directory.Exists).Distinct();
        var shortcuts = roots.SelectMany(root => SafeEnumerate(root, "*.lnk")).Distinct(StringComparer.OrdinalIgnoreCase).Take(80).ToArray();
        return shortcuts.Select(path => new ModuleEntry(Path.GetFileNameWithoutExtension(path), path, "Start Menu shortcut · launch via Windows shell")).ToArray();
    }

    private static IReadOnlyList<ModuleEntry> GameCenter()
    {
        var candidates = new[]
        {
            ("Steam", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Steam", "steam.exe")),
            ("Epic Games Launcher", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "Epic Games", "Launcher", "Portal", "Binaries", "Win64", "EpicGamesLauncher.exe")),
            ("EA app", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Electronic Arts", "EA Desktop", "EA Desktop", "EADesktop.exe")),
            ("GOG GALAXY", Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "GOG Galaxy", "GalaxyClient.exe"))
        };
        var entries = candidates.Select(x => new ModuleEntry(x.Item1, File.Exists(x.Item2) ? "Detected" : "Not detected", x.Item2)).ToList();
        entries.Add(new("Game library", "Limited detection", "This build checks common launcher locations only; it does not claim to index every installed game."));
        return entries;
    }

    private static IReadOnlyList<ModuleEntry> ApplicationManager()
    {
        var apps = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
        {
            foreach (var view in new[] { RegistryView.Registry64, RegistryView.Registry32 })
            {
                try
                {
                    using var baseKey = RegistryKey.OpenBaseKey(hive.Name == Registry.CurrentUser.Name ? RegistryHive.CurrentUser : RegistryHive.LocalMachine, view);
                    using var uninstall = baseKey.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall");
                    if (uninstall is null) continue;
                    foreach (var subName in uninstall.GetSubKeyNames())
                    {
                        try
                        {
                            using var sub = uninstall.OpenSubKey(subName);
                            var name = sub?.GetValue("DisplayName")?.ToString();
                            if (!string.IsNullOrWhiteSpace(name) && !apps.ContainsKey(name))
                                apps[name] = $"{sub?.GetValue("DisplayVersion") ?? "Version unavailable"} · {sub?.GetValue("Publisher") ?? "Publisher unavailable"}";
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }
        return apps.OrderBy(x => x.Key).Take(100).Select(x => new ModuleEntry(x.Key, x.Value, "Installed-app registry entry · read-only inventory")).ToArray();
    }

    private static IReadOnlyList<ModuleEntry> Storage()
    {
        var entries = GetDrives().ToList();
        var temp = Path.GetTempPath();
        entries.Add(new("Temporary files", temp, "Cleanup preview is not yet enabled. No files are removed."));
        entries.Add(new("Cleanup safety", "No automatic deletion", "Review Windows Storage settings before removing files."));
        return entries;
    }

    private static IReadOnlyList<ModuleEntry> ProcessManager()
    {
        var entries = new List<ModuleEntry>();
        foreach (var process in Process.GetProcesses())
        {
            using (process)
            {
                try { entries.Add(new(process.ProcessName, $"{process.WorkingSet64 / 1048576d:0} MB", $"PID {process.Id} · memory working set · read-only")); }
                catch { }
            }
        }
        return entries.OrderByDescending(x => ParseMemory(x.Value)).Take(30).ToArray();
    }

    private static double ParseMemory(string value)
    {
        var number = value.Split(' ')[0];
        return double.TryParse(number, out var parsed) ? parsed : 0;
    }

    private static IReadOnlyList<ModuleEntry> ToolsLibrary() =>
    [
        new("Task Manager", "taskmgr.exe", "Processes, performance, startup applications"),
        new("System Information", "msinfo32.exe", "Windows hardware and software inventory"),
        new("Device Manager", "devmgmt.msc", "Installed device and driver status"),
        new("Disk Management", "diskmgmt.msc", "Disk partitions and volumes"),
        new("Event Viewer", "eventvwr.msc", "Windows event logs"),
        new("Services", "services.msc", "Windows service management"),
        new("Resource Monitor", "resmon.exe", "Detailed resource activity"),
        new("Control Panel", "control.exe", "Classic Windows settings")
    ];

    private static IReadOnlyList<ModuleEntry> Settings() =>
    [
        new("Privacy", "Local-first", "NixON does not require an account or send telemetry in this build."),
        new("Appearance", "Dark graphite / violet", "The current interface theme is fixed in this build."),
        new("Animation", "Intro and interface transitions", "A reduced-motion preference is planned; it is not yet exposed as a setting."),
        new("Updates", "Manual release downloads", "No background updater is configured."),
        new("Permissions", "Standard user", "NixON does not request administrator access at startup.")
    ];

    private static IReadOnlyList<ModuleEntry> GetDrives()
    {
        var entries = new List<ModuleEntry>();
        foreach (var drive in DriveInfo.GetDrives().Where(x => x.IsReady))
        {
            try
            {
                var used = drive.TotalSize - drive.AvailableFreeSpace;
                entries.Add(new(drive.Name, $"{used / 1073741824d:0.0} GB used / {drive.TotalSize / 1073741824d:0.0} GB", $"{drive.DriveFormat} · {drive.AvailableFreeSpace / 1073741824d:0.0} GB free"));
            }
            catch { }
        }
        return entries;
    }

    private static string? GetWmi(string query, string property)
    {
        try
        {
            using var searcher = new ManagementObjectSearcher(query);
            foreach (ManagementObject item in searcher.Get())
            {
                using (item)
                    return item[property]?.ToString()?.Trim();
            }
        }
        catch { }
        return null;
    }

    private static IEnumerable<string> SafeEnumerate(string root, string pattern)
    {
        try { return Directory.EnumerateFiles(root, pattern, SearchOption.AllDirectories).Take(80).ToArray(); }
        catch { return []; }
    }
}

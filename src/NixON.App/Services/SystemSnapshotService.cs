using System.Management;

namespace NixON.Services;

public sealed class SystemSnapshotService
{
    public string GetProcessorName()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Processor");
            foreach (var item in searcher.Get())
                return item["Name"]?.ToString()?.Trim() ?? "Unavailable";
        }
        catch { }
        return "Unavailable on this system";
    }

    public string GetPhysicalMemorySummary()
    {
        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem");
            foreach (var item in searcher.Get())
            {
                if (ulong.TryParse(item["TotalPhysicalMemory"]?.ToString(), out var bytes))
                    return $"{bytes / 1024d / 1024d / 1024d:0.0} GB installed";
            }
        }
        catch { }
        return "Unavailable on this system";
    }

    public string GetWindowsVersion() => Environment.OSVersion.VersionString;
}

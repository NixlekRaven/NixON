using NixON.Models;

namespace NixON.Services;

public sealed class PerformanceAnalysisService
{
    public IReadOnlyList<string> Analyze(MonitoringSnapshot current, MonitoringSnapshot? previous)
    {
        var findings = new List<string>();

        if (current.CpuUsage >= 95)
            findings.Add("Critical CPU load: processor usage is at or above 95%.");
        else if (current.CpuUsage >= 85)
            findings.Add("High CPU load: check the busiest applications and background tasks.");

        if (current.CpuTemperature >= 95)
            findings.Add("Critical CPU temperature: reduce workload and inspect cooling.");
        else if (current.CpuTemperature >= 85)
            findings.Add("CPU temperature is elevated. Check airflow, fan operation, and cooler contact.");

        if (current.HasGpuLoad && current.GpuUsage >= 95)
            findings.Add("GPU is under very heavy load. This may be normal during gaming or rendering.");
        if (current.GpuTemperature >= 88)
            findings.Add("GPU temperature is elevated. Check GPU airflow and fan behaviour.");

        if (current.RamUsage >= 95)
            findings.Add("Critical memory pressure: close unnecessary applications or investigate memory use.");
        else if (current.RamUsage >= 85)
            findings.Add("RAM usage is high. Heavy multitasking may cause paging or slowdowns.");

        if (current.PingMilliseconds is null)
            findings.Add("Internet ping is unavailable. Check the active connection or firewall.");
        else if (current.PingMilliseconds >= 150)
            findings.Add("High network latency detected (150 ms or more).");
        else if (current.PingMilliseconds >= 80)
            findings.Add("Network latency is elevated.");

        if (current.DnsStatus.StartsWith("Failed", StringComparison.OrdinalIgnoreCase))
            findings.Add("DNS lookup failed. Domain-name resolution may be unavailable.");

        if (previous is not null)
        {
            if (current.RamUsage - previous.RamUsage >= 12)
                findings.Add("RAM usage increased sharply in the last sample.");
            if (current.CpuUsage - previous.CpuUsage >= 35)
                findings.Add("CPU load spiked by at least 35 percentage points in the last sample.");
        }

        if (current.HasGpuLoad && current.CpuUsage > 80 && current.GpuUsage < 35)
            findings.Add("Possible CPU-limited workload: CPU load is high while GPU load is relatively low.");
        else if (current.HasGpuLoad && current.GpuUsage > 90 && current.CpuUsage < 65)
            findings.Add("Possible GPU-limited workload: GPU load is high while CPU load is lower.");

        if (findings.Count == 0)
            findings.Add("No unusual performance conditions detected in the latest sample.");

        return findings;
    }

    public string GetHealthLabel(MonitoringSnapshot snapshot)
    {
        if (snapshot.CpuTemperature >= 95 || snapshot.GpuTemperature >= 90 ||
            snapshot.RamUsage >= 98 || snapshot.CpuUsage >= 98)
            return "CRITICAL";
        if (snapshot.CpuTemperature >= 85 || snapshot.GpuTemperature >= 88 ||
            snapshot.RamUsage >= 90 || snapshot.CpuUsage >= 90 ||
            snapshot.PingMilliseconds >= 150)
            return "ATTENTION";
        return "HEALTHY";
    }
}

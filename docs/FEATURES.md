# Feature status

Legend: **Implemented** = present in source; **Partial** = foundation exists but needs device-level validation; **Planned** = not yet implemented.

| Area | Status | Current scope |
|---|---|---|
| Live sampling loop | Partial | One-second target for hardware, CPU, RAM, network throughput, and ping; timing needs real-device validation |
| CPU monitoring | Partial | CPU identity, Windows system-time utilization, and supported temperature/clock/power sensors |
| GPU monitoring | Partial | Adapter identity and supported utilization, temperature, clock, and power sensors |
| RAM monitoring | Implemented | Physical memory used/total and utilization from Windows |
| Motherboard | Partial | Board/BIOS inventory and available motherboard sensor readings |
| Drivers | Partial | WMI signed-driver inventory for display, media, network, and system classes |
| Displays | Partial | Monitor inventory exposed by Windows WMI |
| Audio and microphone | Partial | Active playback/capture endpoints and default devices; no audio recording |
| Wi-Fi and LAN | Partial | Active adapter, link speed, IP, gateway, DNS server details |
| Network throughput | Partial | Aggregate interface receive/send rate, refreshed each sample |
| Ping and DNS | Partial | ICMP ping to 1.1.1.1 each sample; DNS lookup periodically |
| Automatic analysis | Partial | Threshold, sudden-change, latency, thermal, memory, and possible bottleneck findings |
| Premium interface | Partial | Dark graphite/purple live dashboard, category navigation, status cards, and detail views |
| Installer | Implemented | Branded Windows x64 installer and automated install/launch/uninstall smoke test |

## Accuracy and limitations

Hardware sensor coverage varies by motherboard, CPU/GPU model, firmware, drivers, and permissions. Sensor values that Windows or the hardware provider does not expose must remain unavailable; never substitute estimates or fabricated zero readings.

Network throughput is calculated from adapter byte counters, not from an external speed-test server. ICMP ping can be blocked. DNS checks are periodic. Device inventories are refreshed less often than the live telemetry loop.

The analysis engine provides diagnostic hints, not a guarantee of root cause. Possible CPU/GPU limitation indicators are workload-dependent and must be presented as possibilities.

NixON is read-only: it does not overclock, undervolt, change fan curves, modify network settings, or record microphone audio.

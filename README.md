# NixON — Live PC Performance Monitor

**Your PC. Every second.**

NixON is a free, Windows-first PC performance monitoring and hardware diagnostics application. It continuously samples available system telemetry, presents live readings, and automatically analyses performance conditions locally.

## Core monitoring

- **CPU:** processor identity, utilization, temperature, clock, and power sensors where exposed.
- **GPU:** graphics adapter identity, utilization, temperature, clock, and power sensors where exposed.
- **RAM:** installed/used physical memory and live utilization.
- **Motherboard:** board and BIOS identity, plus available motherboard sensors.
- **Drivers:** signed driver inventory for graphics, audio, network, and system devices.
- **Displays:** connected monitor inventory exposed by Windows.
- **Audio and microphone:** active playback/capture endpoints and default devices.
- **Network:** Wi-Fi and Ethernet adapter state, link speed, IP, gateway, DNS servers, live aggregate receive/send throughput, ICMP ping to 1.1.1.1, and DNS resolution status.
- **Automatic analysis:** checks each sample for high utilization, thermal pressure, memory pressure, latency, sudden changes, and possible CPU/GPU-limited workloads.

## Sampling and data freshness

The monitor targets a one-second collection and analysis cycle. Hardware sensor availability and refresh timing depend on the device, firmware, drivers, and permissions. Driver, monitor, and audio inventories refresh periodically rather than being re-enumerated every second. DNS is checked periodically to avoid unnecessary repeated lookups.

Network download/upload figures are measured from Windows network-interface byte counters. They represent current adapter traffic, not an internet speed-test result. Ping uses ICMP and can be blocked by some networks.

## Technology

- Windows 10/11 x64
- C# / .NET 10
- Avalonia UI
- LibreHardwareMonitor for supported hardware sensors
- NAudio for Windows audio endpoint enumeration
- Windows APIs and WMI for system, device, and driver inventory

## Privacy and permissions

Telemetry and analysis run locally. NixON does not require an account, cloud service, subscription, or paid API. It does not change hardware settings, overclock devices, modify network configuration, record microphone audio, or upload telemetry.

Some motherboard, CPU, and GPU sensors may require elevated access or a compatible hardware driver. NixON does not silently elevate itself; unavailable readings are labelled rather than fabricated.

## Build from source

Requirements:
- .NET 10 SDK
- Windows 10/11 x64 for the initial target
- Inno Setup 6 only when building the Windows installer

Generate the branded icon:

```powershell
.\build\Generate-AppIcon.ps1
```

Build and run:

```powershell
dotnet restore NixON.sln
dotnet build NixON.sln --configuration Release
dotnet run --project src/NixON.App/NixON.App.csproj
```

The GitHub Actions Windows workflow builds and publishes the app, creates the installer, and smoke-tests installation, launch, and uninstall.

## License

MIT for NixON. Third-party dependencies retain their own licenses; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

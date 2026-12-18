# Changelog

All notable changes to NixON are documented here.

## [0.1.0] - In development

### Product direction
- Replaced the general-purpose PC command-center concept with a dedicated live PC performance monitor and diagnostics application.
- Removed the intro video and unrelated utility modules from the active application.

### Added
- One-second target monitoring loop for CPU, GPU, RAM, network throughput, and ping.
- Hardware sensor integration through LibreHardwareMonitor.
- Windows inventory for motherboard, BIOS, graphics, displays, and signed drivers.
- Audio playback and microphone endpoint enumeration through NAudio.
- Wi-Fi/Ethernet adapter details, DNS status, and live interface throughput.
- Automatic per-sample performance analysis for thermal, CPU, GPU, RAM, and network conditions.

### Safety and accuracy
- Monitoring remains local and read-only.
- No microphone recording, overclocking, fan-curve changes, or network configuration changes.
- Unsupported sensors are reported as unavailable; hardware support and permissions vary by device.
- Network throughput is adapter traffic, not an internet speed-test result.

## [0.0.1] - Foundation

### Added
- Initial Windows desktop application foundation using Avalonia UI.
- Dark graphite interface with purple accent and module navigation.
- Basic host, Windows, processor, and installed-memory information.
- Initial solution structure and Windows x64 target.

### Notes
- This was a development foundation, not a production-ready release.

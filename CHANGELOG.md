# Changelog

All notable changes to NixON are documented here.

## [0.1.0] - In development\n\n### Added\n- Local read-only data snapshots for system information, hardware counters, files, security registration, network adapters, launchers, installed applications, storage, processes, and Windows tools.\n- Module refresh and contextual Windows utility actions.\n- Explicit source, permission, and safety notes on module pages.\n\n### Safety\n- No automatic file deletion, process termination, Defender changes, or network configuration changes.\n- Unsupported temperatures and fan readings are reported as unavailable.\n\n## [0.0.1] - Foundation

### Added
- Initial Windows desktop application foundation using Avalonia UI.
- Dark graphite interface with purple accent and module navigation.
- Basic host, Windows, processor, and installed-memory information.
- Initial solution structure and Windows x64 target.

### Notes
- This is a development foundation, not a production-ready release.
- Advanced telemetry, scanning, file operations, and other planned modules are not implemented yet.

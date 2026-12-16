# Feature status

Legend: **Implemented** = present in source; **Partial** = foundation exists but scope is limited or awaiting full validation; **Planned** = not yet implemented.

| Area | Status | Current scope |
|---|---|---|
| Application shell | Partial | Redesigned dark command deck, layered surfaces, responsive layout and navigation |
| Opening intro | Partial | Three-second branded opening sequence with animated progress and fade-out; awaiting Windows CI validation |
| Hover sidebar | Partial | Compact left rail expands on pointer hover; version label sits at the bottom |
| Motion design | Partial | Animated sidebar width, button states, card hover, page fade and intro; full motion system is ongoing |
| Windows application icon | Implemented | Custom generated N monogram embedded into the executable and used by the app window |
| Installer branding | Implemented | Branded Inno Setup icon and application shortcuts |
| Uninstaller | Implemented | Windows uninstall registration and Start Menu uninstall shortcut; automated smoke test validates removal |
| Dashboard | Partial | Basic local device snapshot and release information with redesigned visual layout |
| System information | Partial | Host, OS, processor and installed RAM summary |
| Hardware monitor | Planned | Live CPU/GPU/sensor telemetry with source and availability details |
| File manager | Planned | Safe file operations, search, previews, and confirmation |
| Security center | Planned | Defender status and optional scanning integrations |
| Network toolkit | Planned | Diagnostics, DNS, latency and speed testing |
| Universal launcher | Planned | User-managed application shortcuts |
| Game center | Planned | Game library and launch integration |
| Application manager | Planned | Installed apps and startup entries |
| Storage & cleanup | Planned | Storage analysis with deletion previews |
| Process manager | Planned | Process and startup visibility |
| Tools library | Planned | Local utility tools |
| Settings & extensions | Planned | Preferences, reduced-motion control and future module system |

## Information and interaction standard

Every feature should explain its purpose, what information it reads or changes, where its data comes from, what permissions or dependencies it needs, what each available action does, and any risks or limitations. Show source, timestamp, units, and unavailable states wherever relevant. Never fabricate sensor values, security verdicts, scan results, or completion status.

Planned features are not advertised as working functionality.

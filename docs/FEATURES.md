# Feature status

Legend: **Implemented** = present in source; **Partial** = foundation exists but scope is limited; **Planned** = not yet implemented.

| Area | Status | Current scope |
|---|---|---|
| Application shell | Implemented | Dark Avalonia window, navigation, NixON identity |
| Windows application icon | Implemented | Custom generated N monogram embedded into the executable and used by the app window |
| Installer branding | Implemented | Branded Inno Setup installer icon and application shortcuts |
| Uninstaller | Implemented | Windows uninstall registration, Start Menu uninstall shortcut, and CI uninstall verification |
| Motion styling | Partial | Smooth button transitions and animated dashboard-card hover states; richer page transitions and motion graphics remain planned |
| Dashboard | Partial | Basic local device snapshot and release information |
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
| Settings & extensions | Planned | Preferences and future module system |

## Information and interaction standard

Every feature should explain its purpose, what information it reads or changes, where its data comes from, what permissions or dependencies it needs, what each available action does, and any risks or limitations. Show source, timestamp, units, and unavailable states wherever relevant. Never fabricate sensor values, security verdicts, scan results, or completion status.

Planned features are not advertised as working functionality.

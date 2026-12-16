# Feature status

Legend: **Implemented** = present in source; **Partial** = foundation exists but scope is limited or awaiting full validation; **Planned** = not yet implemented.

| Area | Status | Current scope |
|---|---|---|
| Application shell | Partial | Dark command deck, layered surfaces, navigation, hover sidebar, three-second intro |
| Opening intro | Partial | Three-second branded opening sequence with animated progress and fade-out; awaiting Windows CI validation |
| Hover sidebar | Partial | Compact left rail expands on pointer hover; version label sits at the bottom |
| Motion design | Partial | Animated sidebar width, button states, card hover, page fade and intro; full motion system is ongoing |
| Windows application icon | Implemented | Custom generated N monogram embedded into the executable and used by the app window |
| Installer branding | Implemented | Branded Inno Setup icon and application shortcuts |
| Uninstaller | Implemented | Windows uninstall registration and Start Menu uninstall shortcut; automated smoke test validates removal |
| Dashboard | Partial | Local device snapshot; detailed live cards remain limited |
| System information | Partial | WMI OS, CPU, motherboard, BIOS, graphics, memory, and drive inventory |
| Hardware monitor | Partial | Windows CPU load and memory counters; temperature/fan sensors unavailable |
| File manager | Partial | Standard user folder inventory and counts; no file mutation |
| Security center | Partial | Windows Security Center registered antivirus names; no scan or protection verdict |
| Network toolkit | Partial | Adapter state, IPv4, gateway, and DNS inventory |
| Universal launcher | Partial | Common Start Menu shortcut discovery; full launch/search workflow pending |
| Game center | Partial | Common game launcher path detection |
| Application manager | Partial | Read-only classic uninstall registry inventory |
| Storage & cleanup | Partial | Drive capacity/free-space view; cleanup actions disabled |
| Process manager | Partial | Read-only process list with working-set memory |
| Tools library | Partial | Catalog of Windows utility launch targets |
| Settings & extensions | Partial | Local-first defaults and Windows Settings links; in-app preferences pending |

## Information and interaction standard

Every feature should explain its purpose, what information it reads or changes, where its data comes from, what permissions or dependencies it needs, what each available action does, and any risks or limitations. Show source, timestamp, units, and unavailable states wherever relevant. Never fabricate sensor values, security verdicts, scan results, or completion status.

Planned features are not advertised as working functionality.

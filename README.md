# NixON PC Command Center

**Everything. Under One Control.**

NixON is a free, Windows-first desktop command center designed to bring everyday PC information and utilities into one cohesive application.

> **Development target: `0.1.0` — first feature milestone.**
>
> This is an early development build. Features shown in the roadmap are planned, not claims about functionality already implemented.

## Creative direction

NixON is being designed as a premium, distinctive desktop experience—not a generic utility dashboard. The visual direction includes a custom angular identity, deep graphite surfaces, electric-violet light, refined typography, layered panels, fluid transitions, purposeful micro-interactions, and expressive motion graphics. Animation should communicate state and guide attention rather than distract from the work.

Every module and setting should explain what it does, why it matters, the information it can provide, its requirements, and the impact of available actions. Where a feature is not implemented or a data source is unavailable, NixON must say so clearly rather than show invented information.

## Project goals

- Free to use, with no subscriptions, paid APIs, advertisements, or mandatory account.
- Local-first processing and privacy-respecting defaults.
- A premium, motion-led interface with smooth transitions and thoughtful interaction design.
- Detailed explanations, status, context, and safe guidance throughout every feature.
- Clear user confirmation before destructive or privileged operations.
- Modular architecture so features can be added without destabilizing the application.

## Platform and distribution

- Initial target: Windows 10 and Windows 11 (64-bit).
- Distribution: Windows installer with branded application/setup icons.
- The installer creates Start Menu and optional desktop shortcuts.
- Windows Add/Remove Programs registration and a dedicated Start Menu uninstaller shortcut are included.
- Other operating systems are not supported in this initial phase.

## v0.1.0 feature milestone

The v0.1.0 milestone expands the foundation with local read-only module snapshots, Windows system inventory, network configuration, storage information, process visibility, application registration inventory, and shortcuts to Windows utilities. Unsupported sensor data and unavailable Windows information are labelled clearly. Some destructive or privileged workflows remain intentionally disabled until separately tested.

## Planned modules

Dashboard · System Information · Hardware Monitor · File Manager · Security Center · Network Toolkit · Universal Launcher · Game Center · Application Manager · Storage & Cleanup · Process & Startup Manager · Tools Library · Settings & Extensions.

See [the roadmap](docs/ROADMAP.md) and [feature status](docs/FEATURES.md).

## Build from source

Requirements:
- .NET 10 SDK
- Windows 10/11 x64 for the initial target
- Inno Setup 6 only when building the Windows installer

Generate the branded icon before building:

```powershell
.\build\Generate-AppIcon.ps1
```

Then build and run:

```powershell
dotnet restore NixON.sln
dotnet build NixON.sln --configuration Release
dotnet run --project src/NixON.App/NixON.App.csproj
```

To create the installer after publishing the app:

```powershell
dotnet publish src/NixON.App/NixON.App.csproj --configuration Release --runtime win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o artifacts/publish/win-x64
& "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" installer/NixON.iss
```

The GitHub Actions Windows workflow generates the icon, builds the app and installer, checks the executable icon, launches the installed application, and verifies that the uninstaller removes the installation directory.

## Privacy and security

NixON is not an antivirus replacement and does not claim to provide complete endpoint protection. Planned security features will integrate with existing Windows security capabilities and optional user-installed tools. NixON will not disable Microsoft Defender, silently delete files, or silently upload personal data.

Read [SECURITY.md](SECURITY.md) before reporting a vulnerability.

## Contributing

Contributions are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) and open an issue before undertaking large changes.

## License

MIT. Third-party dependencies retain their own licenses; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) as dependencies are added.

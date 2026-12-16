# NixON PC Command Center

**Everything. Under One Control.**

NixON is a free, Windows-first desktop command center designed to bring everyday PC information and utilities into one clean, focused application.

> **Current development version: `0.0.1` — foundation phase.**
>
> This is an early development build. Features shown in the roadmap are planned, not claims about functionality already implemented.

## Project goals

- Free to use, with no subscriptions, paid APIs, advertisements, or mandatory account.
- Local-first processing and privacy-respecting defaults.
- A premium dark interface with restrained animation.
- Clear user confirmation before destructive or privileged operations.
- Modular architecture so features can be added without destabilizing the application.

## Platform

- Initial target: Windows 10 and Windows 11 (64-bit).
- Distribution plan: Windows installer.
- Other operating systems are not supported in this initial phase.

## v0.0.1 foundation

The first development milestone establishes the application shell, navigation, dashboard overview, settings persistence, diagnostics, and build/test automation. Hardware readings and advanced tools will be integrated in later increments and will only display values actually reported by the host system.

## Planned modules

Dashboard · System Information · Hardware Monitor · File Manager · Security Center · Network Toolkit · Universal Launcher · Game Center · Application Manager · Storage & Cleanup · Process & Startup Manager · Tools Library · Settings & Extensions.

See [the roadmap](docs/ROADMAP.md) and [feature status](docs/FEATURES.md).

## Build from source

Requirements:
- .NET 10 SDK
- Windows 10/11 x64 for the initial target

```powershell
dotnet restore NixON.sln
dotnet build NixON.sln --configuration Release
dotnet test NixON.sln --configuration Release
dotnet run --project src/NixON.App/NixON.App.csproj
```

## Privacy and security

NixON is not an antivirus replacement and does not claim to provide complete endpoint protection. Planned security features will integrate with existing Windows security capabilities and optional user-installed tools. NixON will not disable Microsoft Defender, silently delete files, or silently upload personal data.

Read [SECURITY.md](SECURITY.md) before reporting a vulnerability.

## Contributing

Contributions are welcome. Please read [CONTRIBUTING.md](CONTRIBUTING.md) and open an issue before undertaking large changes.

## License

MIT. Third-party dependencies retain their own licenses; see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) as dependencies are added.

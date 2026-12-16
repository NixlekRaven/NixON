# Contributing to NixON

Thanks for considering a contribution.

## Before starting
1. Check existing issues and pull requests for duplicate work.
2. For a substantial change, open an issue to discuss the approach first.
3. Keep changes focused and explain the user impact.

## Development setup
- Windows 10/11 x64
- .NET 10 SDK
- Git

```powershell
dotnet restore NixON.sln
dotnet build NixON.sln --configuration Release
```

## Pull requests
- Include a clear summary and testing notes.
- Do not include secrets, personal data, proprietary binaries, or generated build output.
- Add or update tests when practical.
- Never claim a feature is complete unless it is implemented and verified.

## Design principles
Privacy-first, offline-first, explicit consent for destructive actions, no paid dependencies, and no hidden telemetry.

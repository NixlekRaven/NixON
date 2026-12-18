; NixON installer definition — compile with Inno Setup 6.
#define AppName "NixON PC Performance Monitor"
#define AppVersion "0.1.0"
#define AppPublisher "NixON"
#define AppExeName "NixON.App.exe"

[Setup]
AppId={{B60A76D1-2A8D-4E2A-9B5C-8B1C7E2D8F31}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
AppPublisherURL=https://github.com/NixlekRaven/NixON
AppSupportURL=https://github.com/NixlekRaven/NixON/issues
AppUpdatesURL=https://github.com/NixlekRaven/NixON/releases
DefaultDirName={autopf}\NixON
DefaultGroupName={#AppName}
OutputDir=output
OutputBaseFilename=NixON-Setup-{#AppVersion}-win-x64
SetupIconFile=..\src\NixON.App\Assets\nixon.ico
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=lowest
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
Uninstallable=yes
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExeName}
CloseApplications=yes
RestartApplications=no

[Files]
Source: "..\artifacts\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{group}\Uninstall NixON"; Filename: "{uninstallexe}"
Name: "{autodesktop}\NixON"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"

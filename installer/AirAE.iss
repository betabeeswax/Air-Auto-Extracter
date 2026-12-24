[Setup]
AppId={{6F8D6E41-BC0C-4E79-AB6A-4D6E8A2A90E1}
AppName=Air AE
AppVersion=4.0.0
AppPublisher=AIR Inc.
DefaultDirName={localappdata}\Programs\Air AE
DefaultGroupName=Air AE
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\installer-output
OutputBaseFilename=AirAE-Setup-x64
SetupIconFile=..\airae.ico
UninstallDisplayIcon={app}\AirAE.exe
ArchitecturesInstallIn64BitMode=x64
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=yes

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked

[Files]
Source: "..\publish\AirAE.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Air AE"; Filename: "{app}\AirAE.exe"
Name: "{autodesktop}\Air AE"; Filename: "{app}\AirAE.exe"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: none; ValueName: "Air AE"; Flags: deletevalue uninsdeletevalue

[Run]
Filename: "{app}\AirAE.exe"; Description: "Launch Air AE"; Flags: nowait postinstall skipifsilent

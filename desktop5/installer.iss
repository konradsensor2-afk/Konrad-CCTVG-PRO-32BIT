[Setup]
AppName=CCTVG Centrum Dowodzenia
AppVersion=6.1.0
DefaultDirName={localappdata}\Programs\CCTVG5
DefaultGroupName=CCTVG
PrivilegesRequired=lowest
OutputDir=out
OutputBaseFilename=CCTVG_6_1_AI_HUB_Setup_x86
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\CCTVG.exe
[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion
[Icons]
Name: "{group}\CCTVG"; Filename: "{app}\CCTVG.exe"
Name: "{userdesktop}\CCTVG"; Filename: "{app}\CCTVG.exe"
[Run]
Filename: "{app}\CCTVG.exe"; Description: "Uruchom CCTVG"; Flags: nowait postinstall skipifsilent


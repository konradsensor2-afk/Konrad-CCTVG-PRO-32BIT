[Setup]
AppName=CCTVG Centrum Dowodzenia
AppVersion=6.1.1
DefaultDirName={localappdata}\Programs\CCTVG5
DefaultGroupName=CCTVG
PrivilegesRequired=lowest
OutputDir=out
OutputBaseFilename=CCTVG_6_1_1_PRO_FIX_Setup_x86
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\CCTVG.exe
SetupIconFile=cctvg.ico
CloseApplications=yes
RestartApplications=no
ArchitecturesAllowed=x86compatible
MinVersion=10.0
[Files]
Source: "publish\x86\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion
[Icons]
Name: "{group}\CCTVG"; Filename: "{app}\CCTVG.exe"
Name: "{userdesktop}\CCTVG"; Filename: "{app}\CCTVG.exe"
[Run]
Filename: "{app}\CCTVG.exe"; Description: "Uruchom CCTVG"; Flags: nowait postinstall skipifsilent

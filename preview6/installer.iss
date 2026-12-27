#ifndef Arch
#define Arch "x86"
#endif
[Setup]
AppId=CCTVG-6-PRO-PREVIEW
AppName=CCTVG Centrum Dowodzenia 6.0 PRO TEST
AppVersion=6.0.0
DefaultDirName={localappdata}\Programs\CCTVG6Preview
DefaultGroupName=CCTVG 6 PRO TEST
PrivilegesRequired=lowest
OutputDir=out
OutputBaseFilename=CCTVG_6_0_PRO_TEST_Setup_{#Arch}
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\CCTVG.exe
SetupIconFile=cctvg.ico
CloseApplications=yes
RestartApplications=no
#if Arch == "x64"
ArchitecturesAllowed=x64compatible
#endif
[Files]
Source: "publish\{#Arch}\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion
[Icons]
Name: "{group}\CCTVG 6 PRO TEST"; Filename: "{app}\CCTVG.exe"
Name: "{userdesktop}\CCTVG 6 PRO TEST"; Filename: "{app}\CCTVG.exe"
[Run]
Filename: "{app}\CCTVG.exe"; Description: "Uruchom CCTVG"; Flags: nowait postinstall skipifsilent

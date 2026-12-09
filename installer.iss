[Setup]
AppName=Konrad CCTVG PRO
AppVersion=2.0
DefaultDirName={localappdata}\Programs\Konrad CCTVG PRO
DefaultGroupName=Konrad CCTVG PRO
OutputDir=output
OutputBaseFilename=Konrad_CCTVG_PRO_Setup_x86
Compression=lzma
SolidCompression=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x86compatible
[Files]
Source: "dist\Konrad_CCTVG_PRO.exe"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\Konrad CCTVG PRO"; Filename: "{app}\Konrad_CCTVG_PRO.exe"
Name: "{userdesktop}\Konrad CCTVG PRO"; Filename: "{app}\Konrad_CCTVG_PRO.exe"
[Run]
Filename: "{app}\Konrad_CCTVG_PRO.exe"; Description: "Uruchom aplikację"; Flags: nowait postinstall skipifsilent

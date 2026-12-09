[Setup]
AppName=CCTVG CENTRUM DOWODZENIA
AppVersion=2.2
DefaultDirName={localappdata}\Programs\Konrad CCTVG PRO
DefaultGroupName=CCTVG CENTRUM DOWODZENIA
OutputDir=output
OutputBaseFilename=CCTVG_CENTRUM_DOWODZENIA_2_2_x86
SetupIconFile=manager.ico
UninstallDisplayIcon={app}\Konrad_CCTVG_PRO.exe
Compression=lzma
SolidCompression=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x86compatible
[Files]
Source: "dist\Konrad_CCTVG_PRO.exe"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{group}\CCTVG CENTRUM DOWODZENIA"; Filename: "{app}\Konrad_CCTVG_PRO.exe"
Name: "{userdesktop}\CCTVG CENTRUM DOWODZENIA"; Filename: "{app}\Konrad_CCTVG_PRO.exe"
[Run]
Filename: "{app}\Konrad_CCTVG_PRO.exe"; Description: "Uruchom aplikację"; Flags: nowait postinstall skipifsilent

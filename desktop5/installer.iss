[Setup]
AppName=CCTVG Centrum Dowodzenia 5.5.0 Test
AppId=CCTVG-Centrum-Dowodzenia-550-Test
AppVersion=5.5.0
AppPublisher=CCTVG Konrad Szewc
AppPublisherURL=https://konradszewcctvg.org
AppSupportPhone=731 263 588
DefaultDirName={localappdata}\Programs\CCTVG55-Test
DefaultGroupName=CCTVG 5.5.0 Test
PrivilegesRequired=lowest
OutputDir=out
OutputBaseFilename=CCTVG_5_5_0_Setup_x86
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\CCTVG.exe
UninstallDisplayName=CCTVG Centrum Dowodzenia 5.5.0

[Languages]
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"

[Tasks]
Name: "desktopicon"; Description: "Utwórz skrót na pulpicie"; GroupDescription: "Skróty:"

[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion
Source: "MicrosoftEdgeWebview2Setup.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall; Check: not WebView2Installed

[Icons]
Name: "{group}\CCTVG Centrum Dowodzenia"; Filename: "{app}\CCTVG.exe"
Name: "{group}\Odinstaluj CCTVG"; Filename: "{uninstallexe}"
Name: "{userdesktop}\CCTVG Centrum Dowodzenia 5.5.0 Test"; Filename: "{app}\CCTVG.exe"; Tasks: desktopicon

[Run]
Filename: "{tmp}\MicrosoftEdgeWebview2Setup.exe"; Parameters: "/silent /install"; StatusMsg: "Instalowanie Microsoft Edge WebView2 (potrzebne do czatów AI)..."; Check: not WebView2Installed; Flags: waituntilterminated
Filename: "{app}\CCTVG.exe"; Description: "Uruchom CCTVG Centrum Dowodzenia"; Flags: nowait postinstall skipifsilent

[Code]
const WV2Key = 'Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';
function HasPv(Root: Integer; Key: String): Boolean;
var V: String;
begin
  Result := RegQueryStringValue(Root, Key, 'pv', V) and (V <> '') and (V <> '0.0.0.0');
end;
function WebView2Installed: Boolean;
begin
  Result := HasPv(HKLM, 'SOFTWARE\WOW6432Node\' + WV2Key) or HasPv(HKLM, 'SOFTWARE\' + WV2Key) or HasPv(HKCU, 'Software\' + WV2Key);
end;


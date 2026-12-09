[Setup]
AppName=CCTVG CENTRUM DOWODZENIA
AppVersion=4.2
DefaultDirName={localappdata}\Programs\Konrad CCTVG PRO
DefaultGroupName=CCTVG CENTRUM DOWODZENIA
OutputDir=..\output
OutputBaseFilename=CCTVG_CENTRUM_DOWODZENIA_4_2_x86
SetupIconFile=..\manager.ico
UninstallDisplayIcon={app}\CCTVG_Centrum_Dowodzenia.exe
Compression=lzma2
SolidCompression=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x86compatible
WizardStyle=modern
[Languages]
Name: "polish"; MessagesFile: "compiler:Languages\Polish.isl"
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\MicrosoftEdgeWebview2Setup.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall
[Icons]
Name: "{group}\CCTVG CENTRUM DOWODZENIA"; Filename: "{app}\CCTVG_Centrum_Dowodzenia.exe"
Name: "{userdesktop}\CCTVG CENTRUM DOWODZENIA"; Filename: "{app}\CCTVG_Centrum_Dowodzenia.exe"
[Run]
Filename: "{tmp}\MicrosoftEdgeWebview2Setup.exe"; Parameters: "/silent /install"; StatusMsg: "Instalowanie WebView2..."; Check: NeedsWebView; Flags: waituntilterminated
Filename: "{app}\CCTVG_Centrum_Dowodzenia.exe"; Description: "Uruchom Centrum Dowodzenia"; Flags: nowait postinstall skipifsilent
[Code]
function NeedsWebView: Boolean;
var
  Version: String;
  Key: String;
begin
  Key := 'SOFTWARE\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}';
  Result := True;
  if RegQueryStringValue(HKLM32, Key, 'pv', Version) then
    if (Version <> '') and (Version <> '0.0.0.0') then Result := False;
  if RegQueryStringValue(HKCU, Key, 'pv', Version) then
    if (Version <> '') and (Version <> '0.0.0.0') then Result := False;
end;

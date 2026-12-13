; Inno Setup Skript für File Lib Comander
; Build: ISCC.exe Installer\FileLibComander.iss (nach dem dotnet publish nach publish\win-x64)
; Version aus der App (src\FileLibComander.App\FileLibComander.App.csproj) hier von Hand mitpflegen.

#define AppName "File Lib Comander"
; Die Pipeline übergibt die Version per /DAppVersion=... (siehe .github/workflows/installer.yml)
#ifndef AppVersion
  #define AppVersion "0.2.21"
#endif
#define AppPublisher "Enrico Meister"
#define AppExe "FileLibComander.exe"

[Setup]
AppId={{CE95CF9C-DE0E-418C-98B0-F293647CB1EE}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher={#AppPublisher}
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
UninstallDisplayName={#AppName}
UninstallDisplayIcon={app}\{#AppExe}
OutputDir=output
OutputBaseFilename=FileLibComander-Setup-{#AppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=admin
LicenseFile=..\LICENSE
SetupLogging=yes

[Languages]
Name: "german"; MessagesFile: "compiler:Languages\German.isl"

[Tasks]
Name: "startmenuicon"; Description: "Eintrag im Startmenü erstellen"; GroupDescription: "Verknüpfungen:"; Flags: checkedonce
Name: "desktopicon"; Description: "Verknüpfung auf dem Desktop erstellen"; GroupDescription: "Verknüpfungen:"; Flags: unchecked

[Dirs]
; Die App speichert settings.json und Standard-Libraries im Ordner save neben dem Programm.
; Nutzer dürfen daher in den Installationsordner schreiben.
Name: "{app}"; Permissions: users-modify

[Files]
Source: "..\publish\win-x64\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\LICENSE"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: startmenuicon
Name: "{group}\{#AppName} deinstallieren"; Filename: "{uninstallexe}"; Tasks: startmenuicon
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{#AppName} jetzt starten"; Flags: nowait postinstall skipifsilent

[Code]
// Prüft, ob die .NET 10 Desktop-Laufzeit (x64) installiert ist.
function DotNetDesktopInstalled: Boolean;
var
  Names: TArrayOfString;
  FindRec: TFindRec;
  I: Integer;
begin
  // Zuerst der Ordner der Laufzeit (zuverlässig), danach der Registry-Schlüssel als Zweitprüfung.
  Result := FindFirst(ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App\10.*'), FindRec);
  if Result then
    FindClose(FindRec)
  else if RegGetSubkeyNames(HKLM64, 'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App', Names) then
    for I := 0 to GetArrayLength(Names) - 1 do
      if Copy(Names[I], 1, 3) = '10.' then
        Result := True;
end;

function InitializeSetup(): Boolean;
var
  ResultCode: Integer;
begin
  Result := True;
  if not DotNetDesktopInstalled then
  begin
    if MsgBox('Für File Lib Comander wird die .NET 10 Desktop-Laufzeit (x64) benötigt. Sie ist nicht installiert.' + #13#10 +
              'Soll die Download-Seite geöffnet werden?', mbConfirmation, MB_YESNO) = IDYES then
      ShellExec('open', 'https://dotnet.microsoft.com/download/dotnet/10.0', '', '', SW_SHOWNORMAL, ewNoWait, ResultCode);
    Result := False;
  end;
end;

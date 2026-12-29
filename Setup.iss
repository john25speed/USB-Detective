[Setup]
AppId=SoschenUsbDetective
AppName=USB Detective
AppVersion=0.1.1
AppPublisher=john25speed
DefaultDirName={localappdata}\Programs\USB-Detective
PrivilegesRequired=lowest
SetupIconFile=ok.ico
UninstallDisplayIcon={app}\USB-Detective.exe
OutputDir=build
OutputBaseFilename=USB-Detective-Setup-0.1.1
WizardStyle=modern
[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"
[Files]
Source: "USB-Detective.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "LICENSE"; DestDir: "{app}"
[Icons]
Name: "{userprograms}\USB Detective"; Filename: "{app}\USB-Detective.exe"
[Run]
Filename: "{app}\USB-Detective.exe"; Flags: nowait postinstall skipifsilent

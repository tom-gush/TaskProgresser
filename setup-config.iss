#define MyAppName "Task Progresser"
#define MyAppPublisher "GUSH PRODUCTION"
#define MyAppExeName "Task Progresser.exe"
#define MyIconName "TaskProgresser.ico"
#define MyInstallerAppName "Task.Progresser"

#ifndef MyOutputDir
 #define MyOutputDir "Output"
#endif

#ifndef MyAppVersion
  #define MyAppVersion "0.0.0"
#endif
  
#ifndef SourceDir
  #define SourceDir "TaskProgresser.WinForms\bin\Release"
#endif

[Setup]
; General info about application
AppId={{366EF195-D617-4CF9-B73A-AB50FBB010DA}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}

UninstallDisplayIcon={app}\{#MyAppExeName}
DefaultDirName={autopf}\{#MyAppName}

; App can run only on x64 arch
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible

; Create only app icon instead app folder in start menu 
DisableProgramGroupPage=yes

; Install even if app is opened
CloseApplications=yes
RestartApplications=yes

; Minimize exe size
Compression=lzma2/max
SolidCompression=yes

; Output and setup settings
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog
WizardStyle=modern dynamic windows11
SetupIconFile={#SourceDir}\Resources\{#MyIconName}
OutputDir={#MyOutputDir}
OutputBaseFilename={#MyInstallerAppName}-{#MyAppVersion}-setup

[Languages]
Name: "ukrainian"; MessagesFile: "compiler:Languages\Ukrainian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: checkedonce

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb"

[Run]
; skipifsilent is speccially removed to app can start after silent auto-update
Filename: {app}\{#MyAppExeName} ; Flags: nowait postinstall

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon


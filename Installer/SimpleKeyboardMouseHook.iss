; ================================================
; SimpleKeyboardMouseHook.iss - Simple Keyboard Mouse Hook 安装脚本 (Inno Setup 7+)
; 支持 /DTargetArch=x64|arm64、/DMyAppVersion=x.y.z、/DBuildOutputDir=...
; ================================================
#if Ver < EncodeVer(7,0,0)
  #error Inno Setup 7.0 or newer is required to compile this installer.
#endif

; ==================== 应用基本信息 ====================
#define MyAppName "SimpleKeyboardMouseHook"
#define MyAppDisplayName "Simple Keyboard Mouse Hook"
#define MyAppPublisher "RainbowWolfer"
#define MyAppCompanyName "RainbowWolfer"
#define MyAppURL "https://github.com/RainbowWolfer/SimpleKeyboardMouseHook"
#define MyAppExeName "SimpleKeyboardMouseHook.exe"
; 沿用 1.0.5 原有 AppId，确保旧版本可无缝原地覆盖升级
#define MyAppId "{{439FFD12-64B9-41C9-B7F3-5DFA9A54CE2B}"
#define MyAppDataDir "{localappdata}\" + MyAppCompanyName + "\" + MyAppName

; ==================== 目标架构 ====================
#ifndef TargetArch
  #define TargetArch "x64"
#endif

#if TargetArch == "arm64"
  #define TargetRid "win-arm64"
  #define ArchTag "ARM64"
  #define ArchAllowed "arm64"
  #define ArchInstall64 "arm64"
#else
  #define TargetRid "win-x64"
  #define ArchTag "Win64"
  #define ArchAllowed "x64compatible"
  #define ArchInstall64 "x64compatible"
#endif

; ==================== 构建产物与版本 ====================
#ifndef BuildOutputDir
  #define BuildOutputDir "..\KeyboardMouseHook\bin\Publish\" + TargetRid
#endif

#define MainExePath BuildOutputDir + "\" + MyAppExeName
#define CopyrightYear GetDateTimeString('yyyy', '', '')
#if FileExists(MainExePath)
  #define ExeFileVersion GetVersionNumbersString(MainExePath)
#else
  #define ExeFileVersion "1.2.0.0"
#endif

#ifndef MyAppVersion
  #if Copy(ExeFileVersion, Len(ExeFileVersion) - 1, 2) == ".0"
    #define MyAppVersion Copy(ExeFileVersion, 1, Len(ExeFileVersion) - 2)
  #else
    #define MyAppVersion ExeFileVersion
  #endif
#endif

; ==================== 安装包输出 ====================
#ifndef SetupOutputDir
  #define SetupOutputDir ".\Output"
#endif

#ifndef SetupOutputBaseFilename
  #define SetupOutputBaseFilename MyAppName + "_V" + MyAppVersion + "_" + ArchTag + "_Installer"
#endif

[Setup]
AppId={#MyAppId}
AppName={#MyAppDisplayName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppDisplayName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}

VersionInfoVersion={#ExeFileVersion}
VersionInfoTextVersion={#MyAppVersion}
VersionInfoProductName={#MyAppDisplayName}
VersionInfoProductVersion={#ExeFileVersion}
VersionInfoProductTextVersion={#MyAppVersion}
VersionInfoCompany={#MyAppCompanyName}
VersionInfoDescription={#MyAppDisplayName} Installer
VersionInfoCopyright=Copyright (C) {#CopyrightYear} {#MyAppPublisher}

DefaultDirName={autopf}\{#MyAppCompanyName}\{#MyAppName}
SetupIconFile=..\KeyboardMouseHook\AppIcon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

WizardStyle=modern dynamic
CloseApplications=yes
RestartApplications=no
ChangesAssociations=no
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ShowLanguageDialog=auto

Compression=lzma2/ultra
SolidCompression=yes
OutputDir={#SetupOutputDir}
OutputBaseFilename={#SetupOutputBaseFilename}

LicenseFile=..\LICENSE.txt
ArchitecturesAllowed={#ArchAllowed}
ArchitecturesInstallIn64BitMode={#ArchInstall64}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

#include "UninstallEx_Languages.iss"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"
Name: "uninstshortcut"; Description: "{cm:CreateUninstallShortcut}"; GroupDescription: "{cm:AdditionalIcons}"

[InstallDelete]
; 仅精确清理主程序与旧版残余，禁止使用 *.exe 以免覆盖升级时误删 unins000.exe
Type: files; Name: "{app}\{#MyAppExeName}"
Type: files; Name: "{app}\KeyboardMouseHook.exe"
Type: files; Name: "{app}\*.dll"
Type: files; Name: "{app}\*.pdb"
Type: files; Name: "{app}\*.deps.json"
Type: files; Name: "{app}\*.runtimeconfig.json"

[Files]
Source: "{#BuildOutputDir}\*"; DestDir: "{app}"; Excludes: "*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Registry]
Root: HKA; Subkey: "Software\Microsoft\Windows\CurrentVersion\App Paths\{#MyAppExeName}"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName}"; Flags: uninsdeletekey

[Icons]
Name: "{autoprograms}\{#MyAppCompanyName}\{#MyAppDisplayName}\{#MyAppDisplayName}"; Filename: "{app}\{#MyAppExeName}"; WorkingDir: "{app}"
Name: "{autodesktop}\{#MyAppDisplayName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppCompanyName}\{#MyAppDisplayName}\{cm:UninstallProgram}"; Filename: "{uninstallexe}"; Tasks: uninstshortcut

[UninstallDelete]
Type: filesandordirs; Name: "{app}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppDisplayName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
#include "CodeDependencies.iss"

function InitializeSetup: Boolean;
begin
  Dependency_AddDotNet100Desktop;
  Result := True;
end;

#include "UninstallEx.iss"

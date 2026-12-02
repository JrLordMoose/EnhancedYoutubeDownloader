; Enhanced YouTube Downloader - Inno Setup Script
; This script creates a Windows installer with desktop shortcut and launch options

#define MyAppName "Enhanced YouTube Downloader"
#define MyAppVersion "0.4.17"
#define MyAppPublisher "Thiink Media Graphics"
#define MyAppURL "https://github.com/JrLordMoose/EnhancedYoutubeDownloader"
#define MyAppExeName "EnhancedYoutubeDownloader.exe"
#define MyAppIcon "favicon.ico"
; Terms of Use + Privacy Policy version shown on the license page. build-installer.ps1 passes the
; values from "Installer Docs\terms.json"; these defaults must match it.
#ifndef TermsVersion
  #define TermsVersion "1.1"
#endif
#ifndef TermsDate
  #define TermsDate "2026-12-01"
#endif
#define TermsFile "Installer Docs\v" + TermsVersion + " " + TermsDate + "\v" + TermsVersion + " Terms and Privacy.txt"

[Setup]
; NOTE: The value of AppId uniquely identifies this application.
; Do not use the same AppId value in installers for other applications.
AppId={{A8F3D9E1-7B4C-4A2E-9F1D-3C5E8A6B2D4F}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}/issues
AppUpdatesURL={#MyAppURL}/releases
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile={#TermsFile}
OutputDir=release
OutputBaseFilename=EnhancedYoutubeDownloader-Setup-v{#MyAppVersion}
SetupIconFile={#MyAppIcon}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
; Create uninstaller in the installation directory for easy access
CreateUninstallRegKey=yes
; Show uninstaller in Add/Remove Programs - place in root directory
UninstallFilesDir={app}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Messages]
WizardLicense=Terms of Use and Privacy Policy
LicenseLabel=Please read the Terms of Use and Privacy Policy (version {#TermsVersion}, last updated {#TermsDate}) before continuing.
LicenseLabel3=You must accept the Terms of Use and Privacy Policy to install [name]. Use "Save as text file" to keep a copy.
LicenseAccepted=I &accept the Terms of Use and Privacy Policy
LicenseNotAccepted=I &do not accept

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: checkedonce
Name: "launchafterinstall"; Description: "Launch {#MyAppName} after installation"; GroupDescription: "Post-installation:"; Flags: checkedonce

[Files]
Source: "src\Desktop\bin\Release\net9.0-windows10.0.17763.0\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
; NOTE: Don't use "Flags: ignoreversion" on any shared system files
; Terms text for the "Save as text file" button on the license page (not installed)
Source: "{#TermsFile}"; DestName: "terms.txt"; Flags: dontcopy

[Icons]
; App shortcuts. The optional "Uninstall" shortcut is created in [Code] at the place the user
; picks on the "Uninstall shortcut" page (first install only).
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Comment: "Launch {#MyAppName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; Comment: "Launch {#MyAppName}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent; Tasks: launchafterinstall

[UninstallDelete]
; Automatic updates add and replace files in the install folder that the original uninstall
; log doesn't list (e.g. new DLLs), so remove the whole app folder. It only ever holds the app.
Type: filesandordirs; Name: "{app}"
; Windows notification registration (written by the app when notifications are turned on)
Type: filesandordirs; Name: "{localappdata}\ToastNotificationManagerCompat\Apps\ThiinkMG.EnhancedYoutubeDownloader"

; App data ({userappdata}\EnhancedYoutubeDownloader: settings, cache, download progress) is
; removed only when the user answers Yes in the uninstall prompt ([Code] below).
; Downloaded videos are NEVER deleted.

[Code]
const
  UninstallRegKey = 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{A8F3D9E1-7B4C-4A2E-9F1D-3C5E8A6B2D4F}_is1';
  AppRegKey = 'Software\ThiinkMG\EnhancedYoutubeDownloader';
  UninstallLinkName = 'Uninstall {#MyAppName}.lnk';

var
  WasInstalled: Boolean;
  UninstallShortcutPage: TInputOptionWizardPage;
  UninstallFolderPage: TInputDirWizardPage;
  SaveTermsButton: TNewButton;
  DeclineHint: TNewStaticText;
  // Inno Setup's own radio-button handlers (they enable/disable Next); ours must call them
  PrevAcceptClick, PrevDeclineClick: TNotifyEvent;

function InitializeSetup(): Boolean;
begin
  // Reinstall/upgrade: keep the earlier choices and don't ask again
  WasInstalled := RegKeyExists(HKCU, UninstallRegKey);
  Result := True;
end;

procedure SaveTermsClick(Sender: TObject);
var
  FileName: String;
begin
  FileName := 'Enhanced YouTube Downloader Terms v{#TermsVersion}.txt';
  if GetSaveFileName('Save the Terms of Use and Privacy Policy', FileName,
       ExpandConstant('{userdocs}'), 'Text files (*.txt)|*.txt', 'txt') then
  begin
    ExtractTemporaryFile('terms.txt');
    if CopyFile(ExpandConstant('{tmp}\terms.txt'), FileName, False) then
      MsgBox('Saved to:' + #13#10 + FileName, mbInformation, MB_OK)
    else
      MsgBox('The file could not be saved to:' + #13#10 + FileName, mbError, MB_OK);
  end;
end;

{ Shows a hint under the accept/decline choices while "I do not accept" is selected }
procedure AcceptRadioClick(Sender: TObject);
begin
  PrevAcceptClick(Sender);
  DeclineHint.Visible := False;
end;

procedure DeclineRadioClick(Sender: TObject);
begin
  PrevDeclineClick(Sender);
  DeclineHint.Visible := True;
end;

procedure InitializeWizard();
begin
  // Decline hint (positioned in LayoutLicensePage once the window has its final size)
  DeclineHint := TNewStaticText.Create(WizardForm);
  DeclineHint.Parent := WizardForm.LicensePage;
  DeclineHint.AutoSize := False;
  DeclineHint.Height := ScaleY(16);
  DeclineHint.Font.Color := $00006CC2; // amber, readable on the white page
  DeclineHint.Caption := 'You need to accept the terms to install. Click Cancel to exit; nothing will be installed.';
  DeclineHint.Visible := WizardForm.LicenseNotAcceptedRadio.Checked;
  PrevAcceptClick := WizardForm.LicenseAcceptedRadio.OnClick;
  PrevDeclineClick := WizardForm.LicenseNotAcceptedRadio.OnClick;
  WizardForm.LicenseAcceptedRadio.OnClick := @AcceptRadioClick;
  WizardForm.LicenseNotAcceptedRadio.OnClick := @DeclineRadioClick;

  // "Save as text file" button, shown only on the Terms page (left of the Back button)
  SaveTermsButton := TNewButton.Create(WizardForm);
  SaveTermsButton.Parent := WizardForm;
  SaveTermsButton.Caption := '&Save as text file';
  SaveTermsButton.Width := ScaleX(130);
  SaveTermsButton.Height := WizardForm.BackButton.Height;

  SaveTermsButton.OnClick := @SaveTermsClick;
  SaveTermsButton.Visible := False;

  UninstallShortcutPage := CreateInputOptionPage(wpSelectTasks,
    'Uninstall shortcut (optional)',
    'Do you want an extra shortcut that uninstalls {#MyAppName}?',
    'You can always uninstall from Windows Settings > Apps > Installed apps, or in the app from Settings > Advanced > Uninstall. If you also want an "Uninstall {#MyAppName}" shortcut, choose where to put it:',
    True, False);
  UninstallShortcutPage.Add('No uninstall shortcut (recommended)');
  UninstallShortcutPage.Add('On the Desktop');
  UninstallShortcutPage.Add('In the Start menu folder');
  UninstallShortcutPage.Add('In a folder I choose (next page)');
  UninstallShortcutPage.SelectedValueIndex := 0;

  UninstallFolderPage := CreateInputDirPage(UninstallShortcutPage.ID,
    'Uninstall shortcut location',
    'Where should the uninstall shortcut go?',
    'Choose the folder for the "Uninstall {#MyAppName}" shortcut, then click Next.',
    False, '');
  UninstallFolderPage.Add('');
  UninstallFolderPage.Values[0] := ExpandConstant('{userdocs}');
end;

var
  LicenseLaidOut: Boolean;

{ Runs when the Terms page is shown, so it uses the window's final layout:
  "Save as text file" goes in the button row (left, level with Cancel) and the decline hint
  goes under "I do not accept", with the terms box shortened once to make room. }
procedure LayoutLicensePage();
begin
  SaveTermsButton.Top := WizardForm.CancelButton.Top;
  SaveTermsButton.Height := WizardForm.CancelButton.Height;
  SaveTermsButton.Left := WizardForm.ClientWidth - WizardForm.CancelButton.Left - WizardForm.CancelButton.Width;

  if not LicenseLaidOut then
  begin
    WizardForm.LicenseMemo.Height := WizardForm.LicenseMemo.Height - ScaleY(20);
    WizardForm.LicenseAcceptedRadio.Top := WizardForm.LicenseAcceptedRadio.Top - ScaleY(20);
    WizardForm.LicenseNotAcceptedRadio.Top := WizardForm.LicenseNotAcceptedRadio.Top - ScaleY(20);
    LicenseLaidOut := True;
  end;
  DeclineHint.Left := WizardForm.LicenseNotAcceptedRadio.Left;
  DeclineHint.Top := WizardForm.LicenseNotAcceptedRadio.Top + WizardForm.LicenseNotAcceptedRadio.Height + ScaleY(2);
  DeclineHint.Width := WizardForm.LicensePage.ClientWidth - DeclineHint.Left;
  DeclineHint.Visible := WizardForm.LicenseNotAcceptedRadio.Checked;
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  SaveTermsButton.Visible := CurPageID = wpLicense;
  if CurPageID = wpLicense then
    LayoutLicensePage();
end;

function ShouldSkipPage(PageID: Integer): Boolean;
var
  Accepted: String;
begin
  Result := False;
  if PageID = wpLicense then
    // Update B: reinstalling with terms already accepted doesn't ask again
    Result := RegQueryStringValue(HKCU, AppRegKey, 'TermsAcceptedVersion', Accepted)
              and (Accepted = '{#TermsVersion}')
  else if PageID = UninstallShortcutPage.ID then
    Result := WasInstalled
  else if PageID = UninstallFolderPage.ID then
    Result := WasInstalled or (UninstallShortcutPage.SelectedValueIndex <> 3);
end;

procedure MakeUninstallLink(LinkPath: String);
begin
  ForceDirectories(ExtractFileDir(LinkPath));
  CreateShellLink(LinkPath, 'Uninstall {#MyAppName}', ExpandConstant('{app}\uninstall.exe'),
    '', ExpandConstant('{app}'), ExpandConstant('{app}\{#MyAppExeName}'), 0, SW_SHOWNORMAL);
end;

{ Fix an existing "Uninstall" shortcut (older installers pointed it at unins000.exe). }
procedure RepairUninstallLink(LinkPath: String);
begin
  if FileExists(LinkPath) then
  begin
    MakeUninstallLink(LinkPath);
    RegWriteStringValue(HKCU, AppRegKey, 'UninstallShortcut', LinkPath);
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  UninstallPath: String;
  CustomUninstallPath: String;
  Folder: String;
  Saved: String;
begin
  if CurStep = ssPostInstall then
  begin
    // Rename unins000.exe to uninstall.exe
    UninstallPath := ExpandConstant('{app}\unins000.exe');
    CustomUninstallPath := ExpandConstant('{app}\uninstall.exe');

    if FileExists(UninstallPath) then
    begin
      CopyFile(UninstallPath, CustomUninstallPath, False);
      DeleteFile(UninstallPath);

      // Also copy unins000.dat to uninstall.dat
      if FileExists(ExpandConstant('{app}\unins000.dat')) then
      begin
        CopyFile(ExpandConstant('{app}\unins000.dat'),
                 ExpandConstant('{app}\uninstall.dat'), False);
        DeleteFile(ExpandConstant('{app}\unins000.dat'));
      end;
    end;

    // Windows "Installed apps" pointed at unins000.exe (renamed above), so uninstalling from
    // Windows Settings failed. Point it at uninstall.exe.
    RegWriteStringValue(HKCU, UninstallRegKey, 'UninstallString', '"' + CustomUninstallPath + '"');
    RegWriteStringValue(HKCU, UninstallRegKey, 'QuietUninstallString', '"' + CustomUninstallPath + '" /SILENT');

    // Record the terms the user accepted on the license page, so the app doesn't ask again
    if not WizardSilent then
    begin
      RegWriteStringValue(HKCU, AppRegKey, 'TermsAcceptedVersion', '{#TermsVersion}');
      RegWriteStringValue(HKCU, AppRegKey, 'TermsAcceptedAt', GetDateTimeString('yyyy-mm-dd hh:nn', '-', ':'));
    end;

    // Optional uninstall shortcut (first install only)
    if not WasInstalled then
    begin
      Folder := '';
      case UninstallShortcutPage.SelectedValueIndex of
        1: Folder := ExpandConstant('{userdesktop}');
        2: Folder := ExpandConstant('{group}');
        3: Folder := UninstallFolderPage.Values[0];
      end;
      if Folder <> '' then
      begin
        MakeUninstallLink(AddBackslash(Folder) + UninstallLinkName);
        RegWriteStringValue(HKCU, AppRegKey, 'UninstallShortcut', AddBackslash(Folder) + UninstallLinkName);
      end;
    end;

    // Repair uninstall shortcuts made by older installers (desktop / Start menu / saved place)
    RepairUninstallLink(ExpandConstant('{userdesktop}\') + UninstallLinkName);
    RepairUninstallLink(ExpandConstant('{group}\') + UninstallLinkName);
    if RegQueryStringValue(HKCU, AppRegKey, 'UninstallShortcut', Saved) then
      RepairUninstallLink(Saved);
  end;
end;

{ ---------------- Uninstall ---------------- }

function LinkTarget(LinkPath: String): String;
var
  Shell, Link: Variant;
begin
  Result := '';
  try
    Shell := CreateOleObject('WScript.Shell');
    Link := Shell.CreateShortcut(LinkPath);
    Result := Link.TargetPath;
  except
    Result := '';
  end;
end;

{ Delete every .lnk in Folder that starts this app or its uninstaller. }
procedure DeleteShortcutsIn(Folder: String; AppDir: String);
var
  FindRec: TFindRec;
  Path, Target: String;
begin
  if not DirExists(Folder) then
    exit;
  if FindFirst(AddBackslash(Folder) + '*.lnk', FindRec) then
  begin
    try
      repeat
        Path := AddBackslash(Folder) + FindRec.Name;
        Target := Lowercase(LinkTarget(Path));
        if (Target <> '') and (Pos(AppDir, Target) = 1) then
          DeleteFile(Path);
      until not FindNext(FindRec);
    finally
      FindClose(FindRec);
    end;
  end;
end;

procedure RemoveAllShortcuts();
var
  AppDir, Saved, Pinned: String;
begin
  AppDir := Lowercase(AddBackslash(ExpandConstant('{app}')));
  Pinned := ExpandConstant('{userappdata}\Microsoft\Internet Explorer\Quick Launch');

  // The optional uninstall shortcut, wherever the user put it
  if RegQueryStringValue(HKCU, AppRegKey, 'UninstallShortcut', Saved) then
    DeleteFile(Saved);

  DeleteShortcutsIn(ExpandConstant('{userdesktop}'), AppDir);
  DeleteShortcutsIn(ExpandConstant('{userprograms}'), AppDir);
  DeleteShortcutsIn(ExpandConstant('{group}'), AppDir);
  RemoveDir(ExpandConstant('{group}'));
  // Pinned to the taskbar / Start (Windows may keep showing the button until it refreshes)
  DeleteShortcutsIn(Pinned, AppDir);
  DeleteShortcutsIn(Pinned + '\User Pinned\TaskBar', AppDir);
  DeleteShortcutsIn(Pinned + '\User Pinned\StartMenu', AppDir);

  RegDeleteKeyIncludingSubkeys(HKCU, AppRegKey);
  RegDeleteKeyIfEmpty(HKCU, 'Software\ThiinkMG');
  // Windows notification registration made by the app
  RegDeleteKeyIncludingSubkeys(HKCU, 'Software\Classes\AppUserModelId\ThiinkMG.EnhancedYoutubeDownloader');
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  AppDataPath: String;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    // Ask whether to remove the app's own data. Defaults to No in silent uninstalls.
    if SuppressibleMsgBox('Do you also want to remove your Enhanced YouTube Downloader settings and saved app data?' + #13#10#10 +
              'This is your settings, the video-info cache and unfinished download progress, stored in:' + #13#10 +
              ExpandConstant('{userappdata}\EnhancedYoutubeDownloader') + #13#10#10 +
              'Choose "Yes" to remove it. Choose "No" to keep it for a future reinstall.' + #13#10 +
              'Your downloaded videos are never deleted.',
              mbConfirmation, MB_YESNO, IDNO) = IDYES then
    begin
      AppDataPath := ExpandConstant('{userappdata}\EnhancedYoutubeDownloader');
      if DirExists(AppDataPath) then
        DelTree(AppDataPath, True, True, True);
    end;

    // Final step: no broken shortcuts left behind
    RemoveAllShortcuts();
  end;
end;

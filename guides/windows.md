# Windows: technical install guide

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#windows)** · [📱 Web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

For Windows 10 (1809 or later) and Windows 11, 64-bit.
Looking for plain, step-by-step instructions? Use the
[Help Center › Install on Windows](https://whimsical-shock-d5d.notion.site/Install-on-Windows-432eeb9638a081588b38c38b1aa934e6) instead.
Other systems: [macOS](macos.md) · [Linux](linux.md) · [Web app](web.md) · [AI agents & Claude Code (developers)](README.md#use-it-with-ai-agents-developers-windows) · [all guides](README.md) · [all download options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html)

## Contents
1. [Download](#download)
2. [Install](#install)
3. [Get past Windows warnings](#get-past-windows-warnings)
4. [Silent install](#silent-install)
5. [What gets installed where](#what-gets-installed-where)
6. [Updates](#updates)
7. [Uninstall and full cleanup](#uninstall-and-full-cleanup)
8. [Troubleshooting](#troubleshooting)
9. [Build from source](#build-from-source)

## Download

| File | Size | Use |
|---|---|---|
| `EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe` | about 93 MB | Install or upgrade. This is the one you want. |
| `EnhancedYoutubeDownloader-X.Y.Z.zip` | about 121 MB | Used by the app's automatic updates. Don't download it. |

Get them from the [latest release](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest).
The installer is self-contained: the .NET 9 runtime, yt-dlp, FFmpeg and a JavaScript runtime for YouTube are bundled.

## Install

1. Run `EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe`. No administrator rights needed (`PrivilegesRequired=lowest`, per-user install).
2. **Terms of Use and Privacy Policy** page: choose **I accept**, then **Next**. **Save as text file** keeps a copy. Acceptance is recorded in
   `HKCU\Software\ThiinkMG\EnhancedYoutubeDownloader\TermsAcceptedVersion`, so the app doesn't ask again until the terms change.
3. Options: desktop shortcut and **Launch after installation** (both ticked by default).
4. **Uninstall shortcut** (first install only): none (default), Desktop, Start menu folder or a folder you choose.
5. **Install**. Running the installer again upgrades in place and keeps settings.

## Get past Windows warnings

The installer isn't code-signed yet, so Windows adds warnings.

| Warning | Fix |
|---|---|
| **"Windows protected your PC"** (SmartScreen) | **More info › Run anyway**. |
| **"Smart App Control blocked an app that may be unsafe"** (Windows 11, no Run anyway button) | Windows search › **Smart App Control** › **Smart App Control settings** (Windows Security › App & browser control) › **Off**, then run the installer again. On many PCs it can't be turned back on without resetting Windows; Defender and SmartScreen keep protecting you. |
| Edge: **"isn't commonly downloaded"** | Downloads (**Ctrl + J**) › hover the file › **⋯ › Keep** (then **Show more › Keep anyway** if asked). |
| Antivirus quarantines the installer | Restore it (or download again), add an exclusion for `%LocalAppData%\Programs\Enhanced YouTube Downloader`. Optional: check it on [VirusTotal](https://www.virustotal.com/). |

<img width="460" alt="Smart App Control blocked an app that may be unsafe" src="../docs/images/smart-app-control-blocked.png" />
<img width="560" alt="Smart App Control settings with Off selected" src="../docs/images/smart-app-control-off.png" />

## Silent install

It's an [Inno Setup](https://jrsoftware.org/ishelp/topic_setupcmdline.htm) installer, so the standard switches work:

```powershell
# No wizard, progress window only
.\EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe /SILENT
# Nothing on screen, no restart prompts, write a log
.\EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /LOG="$env:TEMP\eyd-setup.log"
```

A silent install skips the terms page, so the app asks you to accept the terms once on its first launch.
Uninstall silently with the `QuietUninstallString` from
`HKCU\Software\Microsoft\Windows\CurrentVersion\Uninstall\{AppId}_is1` (`unins000.exe /SILENT`).

## What gets installed where

| What | Where |
|---|---|
| App | `%LocalAppData%\Programs\Enhanced YouTube Downloader\` (`EnhancedYoutubeDownloader.exe`, `yt-dlp.exe`, `ffmpeg.exe`, `unins000.exe`, .NET runtime files) |
| Settings, cache, unfinished downloads | `%AppData%\EnhancedYoutubeDownloader\` (`settings.json`, `cache.db`, `download_state.db`) |
| Your videos | Your **Videos** folder by default (**Settings › Downloads › Default Download Location**) |
| Registry | `HKCU\Software\ThiinkMG\EnhancedYoutubeDownloader` (terms acceptance, uninstall shortcut path) and the uninstall entry under `HKCU\...\Uninstall` |
| Shortcuts | Start menu, optional Desktop shortcut, optional uninstall shortcut |

The app is listed in **Settings › Apps › Installed apps** as *Enhanced YouTube Downloader* by *Thiink Media Graphics*;
the app keeps its version and size there current after automatic updates.

## Updates

- The app checks GitHub Releases at every start and shows **What's new**. Updates are required.
- **Update Now** downloads `EnhancedYoutubeDownloader-X.Y.Z.zip` (via [Onova](https://github.com/Tyrrrz/Onova)), closes the app, replaces the files and restarts it (10–20 seconds). Settings, shortcuts and videos are kept.
- If the release changes the Terms of Use or Privacy Policy, **Update Now** stays disabled until you tick **I accept**.
- v0.4.8 and older can't update themselves: run the latest installer once.
- Get an email for new versions: [sign up](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform).

## Uninstall and full cleanup

Uninstall from **Settings › Apps › Installed apps**, the app's **Settings › Advanced › Uninstall**, or your uninstall shortcut.

- You're asked whether to also remove settings and saved app data (`%AppData%\EnhancedYoutubeDownloader`). **No** keeps them for a reinstall.
- **Downloaded videos are never deleted.**
- Every shortcut that points to the install folder is removed, including pinned ones (a pinned taskbar button may stay visible until Explorer refreshes; right-click › Unpin).
- The app's registry keys are removed.

## Troubleshooting

| Problem | Fix |
|---|---|
| App won't start after install | Run the installer again (repairs in place). Still failing? Check **Event Viewer › Windows Logs › Application** for a .NET error and include it in a [bug report](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform). |
| "Access denied" during install | Close the app (and any `yt-dlp.exe` / `ffmpeg.exe` still running), then run the installer again. Admin rights aren't needed. |
| Update available but it doesn't install | See [Updates](#updates). On v0.4.8 or older, run the latest installer once. |
| Download problems (sign-in, private videos, missing files) | [TROUBLESHOOTING.md › Downloads](../TROUBLESHOOTING.md#downloads) and the [Cookies Guide](../COOKIES_GUIDE.md). |

## Build from source

Needs the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) and PowerShell (tools are downloaded during restore).

```powershell
git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
cd EnhancedYoutubeDownloader
dotnet run --project src/Desktop/EnhancedYoutubeDownloader.csproj
dotnet test src/Tests/EnhancedYoutubeDownloader.Tests.csproj
```

Installer: install [Inno Setup 6](https://jrsoftware.org/isdl.php), then `.\build-installer.ps1 -Version "X.Y.Z"`.
It writes `release\EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe` and the update package `release\EnhancedYoutubeDownloader-X.Y.Z.zip`.

---

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#windows)** · [📱 Web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

<sub>More: [🐞 Report a bug](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [💬 Share feedback or an idea](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [📬 Get new-release emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform) · [⭐ GitHub repository](https://github.com/JrLordMoose/EnhancedYoutubeDownloader)</sub>

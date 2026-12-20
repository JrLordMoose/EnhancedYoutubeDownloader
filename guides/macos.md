# macOS: technical install guide (beta)

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#mac)** · [📱 Web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

For macOS 12 (Monterey) or newer, Apple Silicon or Intel. Beta since v0.5.0: built and checked automatically in CI,
not yet tested on a real Mac. Please [report anything that doesn't work](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform).
Looking for plain, step-by-step instructions? Use the
[Help Center › Install on Mac](https://whimsical-shock-d5d.notion.site/Install-on-Mac-432eeb9638a0813fbe51d80f8b6d854d) instead.
Other systems: [Windows](windows.md) · [Linux](linux.md) · [Web app](web.md) · [AI agents & Claude Code (developers)](README.md#use-it-with-ai-agents-developers-windows) · [all guides](README.md) · [all download options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html)

## Contents
1. [Download the right file](#download-the-right-file)
2. [Install](#install)
3. [First launch (Gatekeeper)](#first-launch-gatekeeper)
4. [What gets installed where](#what-gets-installed-where)
5. [Updates](#updates)
6. [Uninstall and full cleanup](#uninstall-and-full-cleanup)
7. [Troubleshooting](#troubleshooting)
8. [Build from source](#build-from-source)

## Download the right file

| Your Mac | File | Size |
|---|---|---|
| Apple Silicon (M1, M2, M3, M4) | `EnhancedYoutubeDownloader-X.Y.Z-macos-arm64.dmg` | about 115 MB |
| Intel | `EnhancedYoutubeDownloader-X.Y.Z-macos-x64.dmg` | about 125 MB |

Not sure? Apple menu › **About This Mac**: "Chip Apple M…" means Apple Silicon, "Processor Intel" means Intel. In Terminal: `uname -m`
prints `arm64` or `x86_64`. Get the file from the [latest release](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest).

Everything is bundled (self-contained .NET 9, yt-dlp, FFmpeg, a JavaScript runtime for YouTube): no Homebrew, no .NET install.

## Install

1. Open the .dmg.
2. Drag **Enhanced YouTube Downloader** into **Applications**.
3. Eject the .dmg.

## First launch (Gatekeeper)

The app is ad-hoc signed but not notarized by Apple yet, so the first launch is blocked once.

1. Open the app. macOS says it *"could not verify Enhanced YouTube Downloader is free of malware"*. Click **Done**.
2. **System Settings › Privacy & Security**, scroll down to *"Enhanced YouTube Downloader was blocked"*, click **Open Anyway** and enter your password.
3. After that it opens normally.

Terminal alternative (same effect): `xattr -dr com.apple.quarantine "/Applications/Enhanced YouTube Downloader.app"`.

## What gets installed where

| What | Where |
|---|---|
| App | `/Applications/Enhanced YouTube Downloader.app` (tools in `Contents/MacOS`) |
| Settings, cache, unfinished downloads | `~/Library/Application Support/EnhancedYoutubeDownloader/` |
| Your videos | Your **Movies** folder by default (**Settings › Downloads › Default Download Location**) |

Finished-download notifications appear in Notification Center (allow them for **Script Editor** in **System Settings › Notifications** if none show up).

## Updates

The app checks GitHub Releases at every start and shows **What's new**. **Update Now** opens the matching .dmg
(arm64 or x64) in your browser; drag the new app into Applications and choose **Replace**. Settings are kept.
If the release changes the Terms of Use or Privacy Policy, you accept them in the update window first.

## Uninstall and full cleanup

1. Quit the app and drag `/Applications/Enhanced YouTube Downloader.app` to the Trash.
2. Optional, removes settings and cache: `rm -rf ~/Library/Application\ Support/EnhancedYoutubeDownloader`
3. Your downloaded videos are never touched.

## Troubleshooting

| Problem | Fix |
|---|---|
| *"could not verify … is free of malware"* | See [First launch](#first-launch-gatekeeper). You only do it once. |
| *"is damaged and can't be opened"* | The browser quarantined the download. Run `xattr -dr com.apple.quarantine "/Applications/Enhanced YouTube Downloader.app"` and open it again. |
| Nothing happens on an Intel Mac | You may have the arm64 .dmg. Check with `uname -m` and download the x64 one. |
| "Sign in to confirm you're not a bot" and other download errors | [TROUBLESHOOTING.md › Downloads](../TROUBLESHOOTING.md#downloads) and the [Cookies Guide](../COOKIES_GUIDE.md) (Chrome cookies trigger a Keychain prompt on macOS). |

## Build from source

Needs the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) and PowerShell (`brew install --cask powershell`), used to download the bundled tools during restore.

```bash
git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
cd EnhancedYoutubeDownloader
dotnet run --project src/Desktop/EnhancedYoutubeDownloader.csproj
dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r osx-arm64 --self-contained   # or osx-x64
```

The release .dmg files are built by [`.github/workflows/release-unix.yml`](../.github/workflows/release-unix.yml) with
[`packaging/macos/build-dmg.sh`](../packaging/macos/build-dmg.sh) (app bundle, ad-hoc signature, `hdiutil`).

---

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#mac)** · [📱 Web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

<sub>More: [🐞 Report a bug](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [💬 Share feedback or an idea](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [📬 Get new-release emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform) · [⭐ GitHub repository](https://github.com/JrLordMoose/EnhancedYoutubeDownloader)</sub>

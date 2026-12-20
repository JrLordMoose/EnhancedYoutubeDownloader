# Linux: technical install guide (beta)

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#linux)** · [📱 Web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

For x64 Linux: Ubuntu 22.04+, Debian 12+, Fedora, Mint, Arch and most other current distributions. Beta since v0.5.0.
Please [report anything that doesn't work](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform).
Looking for plain, step-by-step instructions? Use the
[Help Center › Install on Linux](https://whimsical-shock-d5d.notion.site/Install-on-Linux-432eeb9638a0815cbcf3c4499072c5d6) instead.
Other systems: [Windows](windows.md) · [macOS](macos.md) · [Web app](web.md) · [AI agents & Claude Code (developers)](README.md#use-it-with-ai-agents-developers-windows) · [all guides](README.md) · [all download options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html)

## Contents
1. [Download](#download)
2. [Run the AppImage](#run-the-appimage)
3. [Or use the .tar.gz](#or-use-the-targz)
4. [What gets installed where](#what-gets-installed-where)
5. [Updates](#updates)
6. [Uninstall and full cleanup](#uninstall-and-full-cleanup)
7. [Troubleshooting](#troubleshooting)
8. [Build from source](#build-from-source)

## Download

| File | Size | Use |
|---|---|---|
| `EnhancedYoutubeDownloader-X.Y.Z-linux-x64.AppImage` | about 150 MB | One file, runs on most distributions. Start here. |
| `EnhancedYoutubeDownloader-X.Y.Z-linux-x64.tar.gz` | about 159 MB (about 340 MB unpacked) | If the AppImage won't start (no FUSE). |

Get them from the [latest release](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest).
They're large because everything is bundled (self-contained .NET 9, yt-dlp, a static FFmpeg, a JavaScript runtime for YouTube),
so nothing else needs installing. Keep about 400 MB free. x64 only for now (no ARM).

## Run the AppImage

```bash
chmod +x EnhancedYoutubeDownloader-*-linux-x64.AppImage
./EnhancedYoutubeDownloader-*-linux-x64.AppImage
```

Or in your file manager: right-click › **Properties › Permissions › Allow executing file as program**, then double-click.

AppImages need FUSE 2. If it doesn't start:

```bash
sudo apt install libfuse2        # Ubuntu 22.04, Debian
sudo apt install libfuse2t64     # Ubuntu 24.04 and newer
sudo dnf install fuse-libs       # Fedora
# or skip FUSE entirely:
./EnhancedYoutubeDownloader-*-linux-x64.AppImage --appimage-extract-and-run
```

Want a menu entry? Tools such as [Gear Lever](https://flathub.org/apps/it.mijorus.gearlever) or AppImageLauncher integrate AppImages into your app menu.

## Or use the .tar.gz

```bash
mkdir -p ~/Applications/EnhancedYoutubeDownloader
tar -xzf EnhancedYoutubeDownloader-*-linux-x64.tar.gz -C ~/Applications/EnhancedYoutubeDownloader
~/Applications/EnhancedYoutubeDownloader/EnhancedYoutubeDownloader
```

## What gets installed where

| What | Where |
|---|---|
| App | Wherever you keep the AppImage or the unpacked .tar.gz (nothing is installed system-wide) |
| Settings, cache, unfinished downloads | `~/.config/EnhancedYoutubeDownloader/` |
| Your videos | Your **Videos** folder by default (**Settings › Downloads › Default Download Location**) |
| Notifications | `notify-send` (`libnotify-bin` on Debian/Ubuntu, `libnotify` on Fedora) |

## Updates

The app checks GitHub Releases at every start and shows **What's new**. **Update Now** opens the new AppImage download
in your browser; replace the old file with it (make it executable again). Settings are kept.
If the release changes the Terms of Use or Privacy Policy, you accept them in the update window first.

## Uninstall and full cleanup

1. Delete the AppImage (or the unpacked folder).
2. Optional, removes settings and cache: `rm -rf ~/.config/EnhancedYoutubeDownloader`
3. Your downloaded videos are never touched.

## Troubleshooting

| Problem | Fix |
|---|---|
| Double-clicking does nothing | Make it executable (see [Run the AppImage](#run-the-appimage)). Run it from a terminal to see the error. |
| *"AppImages require FUSE to run"* / `libfuse.so.2` missing | Install FUSE 2 (above), use `--appimage-extract-and-run`, or use the .tar.gz. |
| Download stopped partway / file looks too small | Compare with the size on the release page and download again on a steadier connection. |
| No "download finished" notification | Install `notify-send` (see the table above). |
| Download errors ("Sign in to confirm you're not a bot", private videos) | [TROUBLESHOOTING.md › Downloads](../TROUBLESHOOTING.md#downloads) and the [Cookies Guide](../COOKIES_GUIDE.md). |

## Build from source

Needs the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) and PowerShell (`pwsh`), used to download the bundled tools during restore.

```bash
git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
cd EnhancedYoutubeDownloader
dotnet run --project src/Desktop/EnhancedYoutubeDownloader.csproj
dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r linux-x64 --self-contained
```

The release AppImage and .tar.gz are built by [`.github/workflows/release-unix.yml`](../.github/workflows/release-unix.yml) with
[`packaging/linux/build-appimage.sh`](../packaging/linux/build-appimage.sh) (`PUBLISHED_DIR` packages an existing build).
On Windows you can test the Linux build in WSL with WSLg (it needs libICE/libSM, which the AppImage bundles).

---

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#linux)** · [📱 Web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

<sub>More: [🐞 Report a bug](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [💬 Share feedback or an idea](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [📬 Get new-release emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform) · [⭐ GitHub repository](https://github.com/JrLordMoose/EnhancedYoutubeDownloader)</sub>

# Troubleshooting - Enhanced YouTube Downloader

Fixes for the most common install and download problems. Step-by-step install guides per system: [Windows](guides/windows.md) · [macOS](guides/macos.md) · [Linux](guides/linux.md). The same guide, with more topics, is in the
[Help Center › Troubleshooting & FAQ](https://whimsical-shock-d5d.notion.site/5-Troubleshooting-FAQ-429eeb9638a081dc9f96dd426e5bc703).

> 💡 **Found a fix that isn't listed here?** For example, a workaround for another browser, antivirus or
> Windows setting. Please share it so we can help others:
> [Bug Report & Suggestion Form](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform)
> or email [Team@thiinkmediagraphics.com](mailto:Team@thiinkmediagraphics.com).

## Contents
1. [Installing on Windows](#installing-on-windows)
   - ["Smart App Control blocked an app that may be unsafe"](#smart-app-control-blocked-an-app-that-may-be-unsafe)
   - [Edge says the file "isn't commonly downloaded"](#edge-says-the-file-isnt-commonly-downloaded)
   - ["Windows protected your PC" (SmartScreen)](#windows-protected-your-pc-smartscreen)
   - [Antivirus blocks or deletes the installer](#antivirus-blocks-or-deletes-the-installer)
2. [macOS and Linux (beta)](#macos-and-linux-beta)
3. [Downloads](#downloads)
4. [Updates](#updates)
5. [Web app](#web-app)
6. [Still stuck?](#still-stuck)

---

## Installing on Windows

> 🛡️ **Is it safe?** Yes: the app is open source, with no viruses, backdoors, ads, tracking or tracking cookies. Windows warns only because the installer isn't code-signed yet. Details: [README › Is it safe to download?](README.md#is-it-safe).

The installer is free and open source, but it isn't digitally signed yet (signing certificates cost money
every year). Because of that, Windows and some browsers add extra warnings. Here's how to get past each one.

### "Smart App Control blocked an app that may be unsafe"

<img width="460" alt="Smart App Control blocked an app that may be unsafe" src="docs/images/smart-app-control-blocked.png" />

**What it is:** Smart App Control is a Windows 11 security feature. It blocks apps that aren't signed and
that Windows doesn't know yet. Unlike SmartScreen, there's **no "Run anyway" button**, so clicking
**Okay** just closes the installer.

**Fix:** turn Smart App Control off, then run the installer again.

1. Click the **Windows search bar** (or press the Windows key) and type **Smart App Control**.
2. Click **Smart App Control settings** when it appears. This opens
   **Windows Security › App & browser control › Smart App Control settings**.
3. Choose **Off**.

   <img width="560" alt="Windows Security, Smart App Control settings with Off selected" src="docs/images/smart-app-control-off.png" />

4. Run `EnhancedYoutubeDownloader-Setup-vX.X.X.exe` again from your Downloads folder.

> ⚠️ **Good to know:** on many Windows 11 PCs, Smart App Control **can't be turned back on** without
> resetting or reinstalling Windows. Microsoft Defender antivirus and SmartScreen keep protecting your PC
> either way. If you'd rather not change it, you can wait: we're working on code-signing the installer so
> this step isn't needed.

### Edge says the file "isn't commonly downloaded"

Microsoft Edge shows *"EnhancedYoutubeDownloader-Setup-….exe isn't commonly downloaded. Make sure you
trust it before you open it."*

<img width="280" alt="Edge Downloads panel showing isn't commonly downloaded" src="docs/images/edge-downloads-not-commonly-downloaded.png" />

1. Open Edge's **Downloads** panel (Ctrl + J).
2. Hover over the file and click **⋯ (More actions) › Keep**.
3. If Edge asks again, click **Show more › Keep anyway**.

Other browsers (Chrome, Firefox, Brave, Opera) may show a similar warning. Choose **Keep** or **Download anyway**.
If your browser needs different steps, please [tell us](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform)
so we can add them here.

### "Windows protected your PC" (SmartScreen)

A blue screen says Microsoft Defender SmartScreen prevented an unrecognized app from starting.

1. Click **More info**.
2. Click **Run anyway**.

More detail is in the [Windows guide](guides/windows.md#get-past-windows-warnings).

### Antivirus blocks or deletes the installer

Some antivirus programs are cautious with new, unsigned files.

1. Restore the file from your antivirus quarantine, or download it again from the
   [latest release](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest).
2. Add an exception for `%LocalAppData%\Programs\Enhanced YouTube Downloader`.
3. Optional: scan the installer on [VirusTotal](https://www.virustotal.com/) first, for peace of mind.

---

## macOS and Linux (beta)

Native downloads for macOS and Linux are available since v0.5.0. Full install guides: [macOS](guides/macos.md) · [Linux](guides/linux.md) (Windows: [guides/windows.md](guides/windows.md)).

| Problem | Fix |
|---|---|
| macOS: *"Apple could not verify Enhanced YouTube Downloader is free of malware"* | The app isn't notarized yet. Click **Done**, open **System Settings › Privacy & Security**, scroll down and click **Open Anyway** next to the app's name, then enter your password. You only do this once. |
| macOS: *"is damaged and can't be opened"* | Downloaded with a browser that marks files as quarantined. In Terminal: `xattr -dr com.apple.quarantine "/Applications/Enhanced YouTube Downloader.app"`, then open it again. |
| macOS: which .dmg do I need? | Apple menu › **About This Mac**. "Chip: Apple M…" → `macos-arm64`. "Processor: Intel" → `macos-x64`. |
| Linux: double-clicking the AppImage does nothing | Make it executable first: right-click › **Properties › Permissions › Allow executing**, or `chmod +x EnhancedYoutubeDownloader-*.AppImage`. |
| Linux: *"AppImages require FUSE to run"* / `libfuse.so.2` missing | Ubuntu 22.04: `sudo apt install libfuse2`. Ubuntu 24.04: `sudo apt install libfuse2t64`. Or run it with `--appimage-extract-and-run`, or use the `.tar.gz` instead. |
| Linux: the download is much bigger than the Windows one | Expected: about 150 MB (AppImage) or 159 MB (.tar.gz), about 340 MB unpacked. It carries its own .NET runtime, yt-dlp and a full static FFmpeg so nothing else needs installing. If it stops partway, download it again on a steadier connection; the release page shows the exact size to compare. |
| Linux: no "download finished" notification | Notifications use `notify-send`. Install it with `sudo apt install libnotify-bin` (Fedora: `libnotify`). |
| Update doesn't install by itself | On macOS and Linux the app tells you about the update and opens the download; replace the old app (drag the new one into Applications, or swap the AppImage file). Settings are kept. |

---

## Downloads

| Problem | Fix |
|---|---|
| "Sign in to confirm you're not a bot" | Add a cookies.txt in **Settings › Advanced › Cookies File** ([Cookies Guide](COOKIES_GUIDE.md)). Cookies expire, so export a fresh one if it stops working. |
| Instagram, Reddit or Vimeo won't download | These sites need you signed in. Export cookies.txt while logged in to that site. |
| "Video not available" or "private" | It may be removed, region-locked, private or members-only. If you can watch it in your browser while signed in, try a cookies.txt from that account. |
| Subtitles don't show in my video player | With **Embedded** subtitles the track is inside the video. VLC shows it (Subtitle menu), but the built-in Windows player may not. Set **Settings › Subtitle style** to **External File (.srt)** to get a separate subtitle file instead, or use [VLC](https://www.videolan.org/vlc/) (free). More in the [Subtitles Guide](SUBTITLES_GUIDE.md). |
| No subtitles, or "No subtitles from the site this time" | YouTube sometimes refuses caption requests for a while; the app retries 3 times. **Restart** the download later, or turn on **Settings › AI Subtitle Generation** to create them on your computer. See the [Subtitles Guide](SUBTITLES_GUIDE.md). |
| Where did my file go? | Click **Open** on the finished download. The default is your **Videos** folder (**Settings › Downloads › Default Download Location**). |

## Updates

| Problem | Fix |
|---|---|
| Update available but it doesn't install | v0.4.8 and older can't update themselves. Download the latest installer once. On newer versions, click **Update Now** and wait 10–20 seconds for the app to reopen. |
| The update asks me to accept the terms | The Terms of Use or Privacy Policy changed in that version. Read them, tick **I accept**, then **Update Now**. |

---

## Web app

The [web app](https://enhanced-youtube-downloader-web.onrender.com/) runs on a small shared server, so it has limits the desktop app doesn't. What each one means: [guides/web.md › Limits, explained](guides/web.md#limits-explained).

| Problem | What to do |
|---|---|
| "This video is longer than 60 minutes" | The web app takes videos up to 60 minutes. Use the desktop app for longer ones. |
| The file is too large (over 500 MB) | Pick a lower quality, or MP3 for audio only. |
| "Too many requests" | Up to 10 downloads per hour per visitor. Wait a few minutes. |
| The file is gone / the link stopped working | Files are deleted from the server about 30 minutes after they're ready. Paste the link again. |
| "…marked this as sensitive or age-restricted" | Many sites (TikTok, YouTube, Instagram, X, Facebook, Reddit and others) show these posts only to signed-in adults, and the web app's server can't use your sign-in (being logged in on your phone doesn't help). Use the desktop app with a cookies.txt from that site ([Cookies Guide](COOKIES_GUIDE.md)). Details: [guides/web.md › Sensitive or age-restricted posts](guides/web.md#sensitive-or-age-restricted-posts). |
| "Prove it isn't a bot" or "needs a signed-in account" | The site is blocking the server for now. Try later, or use the desktop app with your own sign-in. |
| "…is limiting requests from our server" | Usually Instagram. Wait a few minutes and try again. |
| Bilibili or Rumble links are refused | They block the web app's server. Use the desktop app. |
| The link isn't accepted | Only single videos or posts from the [supported sites](guides/web.md#supported-sites). |

---

## Still stuck?

- 📖 [Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2): tutorials, every setting explained, glossary and FAQ
- 🐞 [Bug Report & Suggestion Form](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform)
- ✉️ Email [Team@thiinkmediagraphics.com](mailto:Team@thiinkmediagraphics.com)
- 📬 [Get new-release emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform)

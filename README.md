# Enhanced YouTube Downloader

<p>
  <a href="https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest"><img alt="Latest release" src="https://img.shields.io/github/v/release/JrLordMoose/EnhancedYoutubeDownloader?label=latest&color=F9A825"></a>
  <a href="https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases"><img alt="Downloads" src="https://img.shields.io/github/downloads/JrLordMoose/EnhancedYoutubeDownloader/total?color=2b2e2e"></a>
  <img alt="Windows 10/11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D6?logo=windows&logoColor=white">
  <img alt="macOS and Linux beta" src="https://img.shields.io/badge/macOS%20%7C%20Linux-beta-6b7273">
  <img alt=".NET 9" src="https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white">
  <a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/badge/license-MIT-green"></a>
  <a href="https://github.com/JrLordMoose/EnhancedYoutubeDownloader/commits/main"><img alt="Last commit" src="https://img.shields.io/github/last-commit/JrLordMoose/EnhancedYoutubeDownloader"></a>
  <a href="https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2"><img alt="Help Center" src="https://img.shields.io/badge/Help%20Center-Notion-000000?logo=notion&logoColor=white"></a>
</p>

> [!NOTE]
> **🆕 New: the web version is here.** No computer? Download YouTube & online videos on the go, right from your phone: **[Open the web app →](https://enhanced-youtube-downloader-web.fly.dev/)**
> Paste a link, pick MP4 or MP3, save. Works with YouTube, TikTok, Instagram, X, Facebook and 8 more sites. Free, no install, no account.
>
> **🐧🍎 macOS and Linux (beta)** desktop downloads start with v0.5.0: see [macOS](#macos-beta) and [Linux](#linux-beta) (the Linux download is about 160 MB).

| | Topic | What to know |
|---|---|---|
| 📱 | **Web version (new)** | No PC? [Use it in your phone's browser](https://enhanced-youtube-downloader-web.fly.dev/): YouTube & online videos as MP4 or MP3, nothing to install. |
| 🐧 | **macOS & Linux (beta)** | From v0.5.0: [.dmg for macOS](#macos-beta) and [AppImage for Linux](#linux-beta). The Linux download is large (~160 MB) because everything is bundled. |
| 🎉 | **Automatic updates** | Fixed in v0.4.10 and newer. On **v0.4.8 or older**? Download the [latest installer](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest) once; after that the app updates itself. |
| 🛠️ | **Installer blocked?** | Windows 11 *Smart App Control*, Edge or SmartScreen warnings: see [Troubleshooting](#troubleshooting) (steps, screenshots, each browser). |
| 📬 | **Release emails** | [Sign up](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform) for an email when a new version is out, from **Thiink Media Graphics**. [Unsubscribe any time](https://whimsical-shock-d5d.notion.site/6-Get-Help-Contact-429eeb9638a081d8b55ac50a65e134d7). |
| 🐞 | **Bug or idea?** | Tell us on the [Bug Report & Suggestion Form](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform). Your reports shape the next release. |
| 📖 | **New to the app?** | The [Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2) has tutorials, every setting explained, a glossary and an FAQ. |

A free, open-source app for Windows (macOS and Linux in beta from v0.5.0) for downloading videos and audio from YouTube, TikTok, X / Twitter, Facebook and 1,800+ other sites, with a clean queue, subtitles, MP3 export and automatic updates.

**Created by Mustapha C.A Jr** · designed in partnership with **[Thiink Media Graphics](https://www.thiinkmediagraphics.com/)**

## 🌐 [View Landing Page](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/)

<br>
<img width="1186" alt="Enhanced YouTube Downloader main window with finished TikTok, YouTube and X/Twitter downloads and their Link, Open, Restart and Delete buttons" src="docs/images/ytd-main-app-screenshot%281%29.png" />
</br>
<p>&nbsp;</p>

The landing page has the download button, screenshots, an install walkthrough and an FAQ.

---

## Features

<br>
<img width="49%" alt="Download setup dialog with quality, format and save location" src="docs/images/app-download-dialog.png" />
<img width="49%" alt="Main window in light theme" src="docs/images/app-main-window-light.png" />
<br>

### Core Features
- ✅ Windows 10/11 (installer with automatic updates), plus macOS and Linux (beta) from v0.5.0
- ✅ Download single videos, playlists, and channels
- ✅ MP4, WebM and MP3 (with selectable MP3 bitrate)
- ✅ Subtitles in your language: embedded, burned-in, or a separate .srt file
- ✅ Optional AI-generated subtitles (Whisper) when a video has none
- ✅ Metadata tagging and thumbnails
- ✅ **Sign-in support (cookies)** - Choose a `cookies.txt` file (or use Firefox's cookies) in Settings → Advanced → Authentication. Needed for private/age-restricted videos, Instagram, Reddit, and YouTube's "Sign in to confirm you're not a bot" check. On Windows, Chrome/Edge/Brave cookies can't be read directly, so export a `cookies.txt` instead. **[Step-by-step cookies guide](COOKIES_GUIDE.md)** (what it is, when you need it, setup, and fixes).

### Enhanced Features
- 🚀 **Unified Queue Management** - Single pane for all download states
- 🚀 **Pause and Restart** - Pause a download and continue it later (it restarts from the beginning)
- 🚀 **Enhanced Error Handling** - User-friendly messages with actions, plus an automatic sign-in prompt
- 🚀 **Multi-Platform Downloads** - YouTube, TikTok, X/Twitter, Facebook, Dailymotion, SoundCloud and 1,800+ sites via yt-dlp, with real titles and thumbnails (Instagram, Reddit and Vimeo need a cookies.txt)
- 🚀 **Automatic Updates** - Checked every time the app starts; new versions are required, show what's new and install with a progress window (Windows)
- 🚀 **Light and Dark Themes** - Follows Windows automatically or pick one
- 🚀 **Copy or Open the Original Link** - Every download has a **Link** button: copy the video's link or open the original video on its site
- 🚀 **Duplicate Downloads** - Already have that video? Choose **Replace existing video**, **Keep both** (saved as "Video (N).mp4", the next number up) or **Rename and save**. Remember your choice, or set it in Settings › Advanced
- 🚀 **Bulk Downloads** - Paste several links at once (separated by commas, spaces or new lines, from one or more sites). A Bulk Download window shows one card per video with its own quality, format, subtitles and save location, an optional "apply this change to all" prompt, a "save all to one folder" option (with **New folder…**), and duplicate handling per video before you click **Download All**
- 🚀 **Terms You Accept Once** - Accept the Terms of Use and Privacy Policy before using the app (in the installer, or once in the app). Updates only ask again if the terms change, and you can save them as a text file
- 🚀 **Clean Install and Uninstall** - Optional "Uninstall" shortcut wherever you want it, Windows Installed apps shows the right version, publisher and size, and uninstalling removes every shortcut and never deletes your videos
- 🚀 **Choose Your Download Folder** - The app asks where to save downloads the first time you open each new version (and after a settings reset)
- 🚀 **Windows Notifications** - A native Windows notification each time a download finishes (kept in the notification center), with **Open file** and **Show in folder** buttons (opt-in)
- 🚀 **Better Feedback** - Selectable/copyable text, a built-in How-to-Use guide and a [Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)
- 🚀 **Performance Optimization** - Parallel downloads and retry logic

## 📘 How to Use

1. **Paste a link (or search).** Paste a video, Short, playlist or channel link from any supported site, or type words to search YouTube, then press Enter or **Download**. The app fetches the real title and thumbnail first.
2. **Pick quality, format and where to save.** MP4 is video that plays everywhere, WebM is smaller video, and MP3 is audio only. Choose a quality (Best, 1080p, 720p, 480p, 360p or Audio Only) and where to save; single videos also let you toggle subtitles and tags. For playlists, tick the videos you want.
3. **Manage downloads.** Each one shows progress, speed and time left. You can Pause, Resume (starts that download again from the beginning), Cancel, Restart, **Link** (copy the video's link or open the original video), **Open** (shows the file in its folder) or Delete (removes it from the list; the file stays). Select any title or error and right-click › **Copy**.
4. **If a site asks you to sign in,** the app asks automatically. Choose a `cookies.txt` file. See the **[🍪 Cookies Guide](COOKIES_GUIDE.md)**.

The first time you open a new version, the app asks **where your downloads should be saved**. Pick a folder or keep the current one; change it later in Settings › Downloads › Default Download Location.

Click **Tutorial** in the app any time for the full guide.

<img width="49%" alt="Where should your downloads be saved? prompt" src="docs/images/app-folder-prompt.png" />
<img width="49%" alt="Video link box with Copy Link and Open original video" src="docs/images/app-video-link.png" />

**Already downloaded it?** If a file with the same name is already in the folder, the app asks what to do: **Replace existing video**, **Keep both (save as a new copy)** or **Rename and save…**. Copies use the next number up: with `Video.mp4` and `Video (1).mp4` in the folder, the new one is `Video (2).mp4`. Tick **Remember my choice** to stop being asked, or change it in Settings › Advanced › Duplicate Downloads.

<img width="49%" alt="Duplicate download dialog with Replace, Keep both and Rename and save" src="docs/images/app-duplicate-dialog.png" />
<img width="49%" alt="Settings, Advanced, Duplicate Downloads options" src="docs/images/app-settings-duplicates.png" />


<img width="49%" alt="How-to-Use tutorial (dark)" src="docs/images/app-tutorial.png" />
<img width="49%" alt="How-to-Use tutorial (light)" src="docs/images/app-tutorial-light.png" />

### Supported Platforms

| | Platforms |
|---|---|
| ✅ **Works out of the box** | YouTube (videos, Shorts, playlists, channels, youtu.be and m.youtube.com links), TikTok, X / Twitter, Facebook, Dailymotion, Twitch clips, SoundCloud (audio), direct video links (.mp4) |
| 🔐 **Needs sign-in (cookies.txt)** | Instagram, Reddit, Vimeo, and YouTube videos that are private, age-restricted or blocked by "Sign in to confirm you're not a bot" |
| ➕ **Also** | 1,800+ other sites supported by yt-dlp. Paste the link and try it. DRM-protected videos (paid streaming) can't be downloaded. |

### Settings Explained

| Tab | Setting | What it does |
|---|---|---|
| **General** | Theme | Light, Dark, or Auto (follows Windows) |
| | Automatic Updates | Always on: checks for a new version every time the app starts. New versions are required (**Update Now**, or **Decline and close** and be asked again next launch). To check any time, click **Check for updates now**. |
| **Downloads** | Parallel Downloads | How many download at once (the rest wait in line) |
| | Default Quality / Format / MP3 Quality | What the download window starts with; MP3 Quality sets the audio bitrate (Best VBR, 320, 192, 128 kbps) |
| | Subtitles / Subtitle Language / Style | Download subtitles in your language: **Embedded** (toggle in your player), **Burned-In** (always visible) or a separate **.srt** file |
| | AI Subtitles | Creates subtitles on your PC with OpenAI Whisper ("base" model) when a video has none. Slower than downloading; downloads a ~141 MB model once, then works offline. Shows real progress and tells you if it fails |
| | Tags | Adds title, artist and cover art to the file |
| | Auto-start / Open Folder / Notify When Done | Start downloads right away, open the folder when one finishes, and get a Windows notification each time one finishes. **Send test notification** and **Windows notification settings** sit right below it |
| | Storage | Default download folder (the app also asks once after each update), and where it keeps its cache (restart after changing) |
| **Advanced** | Authentication | A **cookies.txt** file for sites that need sign-in (recommended), or browser cookies (only Firefox works on Windows). See the [Cookies Guide](COOKIES_GUIDE.md). |
| | Cache Management | Shows the size of saved video info and clears it |
| | Installation | Where the app is installed (updates go here), with **Open in Explorer** and **Uninstall** |
| | Duplicate Downloads | What happens when the file already exists: **Always ask every time** (default), **Replace existing video**, **Download as a new copy** (`Video (N).mp4`, highest number + 1) or **Rename and save** (a Save window to type a new name) |
| | Startup & Reset | **Ask for download folder at startup** (off by default) asks every time the app opens. **Reset All Settings** restores defaults and asks the first-run questions again |
| | About | Your version, credits, Terms and Privacy links, and **Check for Updates** |

<img width="49%" alt="Settings, Downloads tab: Notify When Done with Send test notification" src="docs/images/app-settings-notifications.png" />
<img width="49%" alt="Settings, Advanced tab with cookies sign-in" src="docs/images/app-settings-advanced.png" />

### Updating

The app checks for a new version **every time it starts** (and from Settings › General › **Check for updates now**). **Updates are required:** the **Update available** window shows **What's new** in that version and two buttons:

- **Update Now** shows the download progress and the install folder, then the app closes, installs and reopens by itself (about 10–20 seconds).
- **Decline and close** (after a "Go back / Close app" check) closes the app. It asks again every time you open it, until you update.
- **Terms:** if the Terms of Use or Privacy Policy changed in that version, the window shows the new terms and **Update Now** stays disabled until you tick **I accept**. If they didn't change and you accepted them before, it just says *Terms unchanged (v1.0, last updated …)* with a link and a **Download terms (.txt)** button.
- If you're offline or the update can't download, the app keeps working and tries again next time.

Updates replace the app's files in place: your settings, download folder, shortcuts and videos stay as they are.

<img width="49%" alt="Update available window with What's new, Terms unchanged, Decline and close and Update Now" src="docs/images/app-update-dialog.png" />
<img width="49%" alt="One-time Terms of Use and Privacy Policy window with a required checkbox" src="docs/images/app-terms-dialog.png" />

> **On v0.4.8 or older?** Those versions can't finish an automatic update. Download and run the latest installer from [Releases](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest). It updates in place and keeps your downloads. On **v0.4.9**, choose **Update Now** (not Later) when prompted.

---

## 📬 Release emails: sign up or unsubscribe

- **Sign up:** [update emails form](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform). One email per new version, nothing else.
- **Unsubscribe:** click **Unsubscribe** at the bottom of any release email, or use the [Unsubscribe form](https://docs.google.com/forms/d/e/1FAIpQLSciYk9-ac73dBPDb1qkbIW0o9gFH8h9raRcITR7YLvJdl0zYA/viewform) with the address you signed up with. You'll get one confirmation email within about 12 hours.
- **Changed your mind?** Sign up again any time; your newest choice wins. The app itself keeps working and updating either way.

👉 Full how-to (email option, "still getting emails?" and privacy): **[Help Center › Get Help & Contact](https://whimsical-shock-d5d.notion.site/6-Get-Help-Contact-429eeb9638a081d8b55ac50a65e134d7)**

<a id="troubleshooting"></a>

## 🛠️ Troubleshooting

Installer blocked, download failing or update not installing? Quick fixes are below. The full guide is **[TROUBLESHOOTING.md](TROUBLESHOOTING.md)**, and the same help lives in the [Help Center › Troubleshooting & FAQ](https://whimsical-shock-d5d.notion.site/5-Troubleshooting-FAQ-429eeb9638a081dc9f96dd426e5bc703).

| Problem | Quick fix | Details |
|---|---|---|
| Windows 11: **"Smart App Control blocked an app that may be unsafe"** | Windows search › *Smart App Control settings* › **Off**, then run the installer again | [Steps + screenshots](#smart-app-control-windows-11) |
| **"Windows protected your PC"** (blue SmartScreen screen) | **More info** › **Run anyway** | [Steps](#smartscreen-windows-protected-your-pc) |
| Browser says the file **"isn't commonly downloaded"** or blocks it | Choose **Keep** / **Keep anyway** in your browser's downloads | [Each browser](#browser-download-warnings) |
| Antivirus blocks or deletes the installer | Restore it from quarantine, or re-download | [TROUBLESHOOTING.md](TROUBLESHOOTING.md#antivirus-blocks-or-deletes-the-installer) |
| **"Sign in to confirm you're not a bot"** | Add a cookies.txt in Settings › Advanced | [Cookies Guide](COOKIES_GUIDE.md) |
| Update available but it doesn't install | v0.4.8 and older: install the [latest version](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest) once | [TROUBLESHOOTING.md](TROUBLESHOOTING.md#updates) |

### Smart App Control (Windows 11)

<img width="460" alt="Smart App Control blocked an app that may be unsafe" src="docs/images/smart-app-control-blocked.png" />

There's no "Run anyway" button here; clicking **Okay** just closes the installer. The installer is open source but not code-signed yet, which is why Windows blocks it.

1. Click the Windows search bar (or press the Windows key) and type **Smart App Control**.
2. Click **Smart App Control settings**. It opens Windows Security › App & browser control › Smart App Control.
3. Choose **Off**.

   <img width="520" alt="Smart App Control settings with Off selected" src="docs/images/smart-app-control-off.png" />
4. Run `EnhancedYoutubeDownloader-Setup-vX.X.X.exe` again from your Downloads folder.

> ⚠️ On many PCs Smart App Control can't be turned back on without resetting Windows. Microsoft Defender and SmartScreen keep protecting you either way.

### SmartScreen ("Windows protected your PC")

<img width="420" alt="Windows protected your PC" src="https://github.com/user-attachments/assets/3ad1fcbf-4f86-4520-afa6-2285c0baaa95" />

Click **More info**, then **Run anyway**. More detail: [Installation Guide](INSTALLATION_GUIDE.md#windows-smartscreen-warning).

### Browser download warnings

<details open>
<summary><b>Microsoft Edge</b> ✅ tested</summary>

<img width="280" alt="Edge Downloads panel: isn't commonly downloaded" src="docs/images/edge-downloads-not-commonly-downloaded.png" />

1. Open **Downloads** (Ctrl + J), or click the download icon in the toolbar.
2. Hover over the file and click **⋯ (More actions)** › **Keep**.
3. If asked again, click **Show more** › **Keep anyway**.
4. Click **Open file**. If Windows then shows Smart App Control or SmartScreen, see above.
</details>

<details>
<summary><b>Google Chrome</b> (general steps, not yet tested by us)</summary>

1. Open **Downloads** (Ctrl + J).
2. If the file shows a warning, click **Keep** (or **⋮** › **Download dangerous file / Keep anyway**).
3. Open the file from the Downloads list.
</details>

<details>
<summary><b>Mozilla Firefox</b> (general steps, not yet tested by us)</summary>

1. Open the **Downloads** panel (Ctrl + Shift + Y or the arrow icon).
2. If the file says it may be harmful, right-click it › **Allow download**.
3. Click the file to open it.
</details>

<details>
<summary><b>Brave / Opera</b> (general steps, not yet tested by us)</summary>

Both are based on Chrome: open Downloads (Ctrl + J) and choose **Keep** on the warning, then open the file.
</details>

> 💡 **Tested a browser we haven't?** Or found a workaround for an antivirus or setting? Share it on the [Bug Report & Suggestion Form](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) or email [Team@thiinkmediagraphics.com](mailto:Team@thiinkmediagraphics.com) and we'll add it (and mark it tested).

## Technology Stack

- **Framework**: .NET 9.0
- **UI**: Avalonia UI 11.x with Material Design
- **Download engine**: [yt-dlp](https://github.com/yt-dlp/yt-dlp) (bundled) with a bundled QuickJS runtime for YouTube's player
- **Media processing**: FFmpeg 7.x (bundled) for merging, MP3 conversion and burned-in subtitles
- **Video info**: YoutubeExplode 6.6 for titles, thumbnails, playlists and search
- **AI subtitles**: Whisper (optional, downloaded on first use)
- **Updates**: Onova (ZIP packages from GitHub Releases)
- **Database**: SQLite for caching
- **Testing**: xUnit

## Getting Started

### Installation (End Users)

#### Windows
Download and run the installer:
1. **[Download EnhancedYoutubeDownloader-Setup-v0.4.17.exe](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/download/v0.4.17/EnhancedYoutubeDownloader-Setup-v0.4.17.exe)** (~93 MB)
2. Run the installer and follow the setup wizard

**⚠️ Windows SmartScreen Warning**

You may see a red warning screen saying "Windows protected your PC".

<br>
<p>&nbsp;</p>

<img width="530" height="494" alt="ytscreenshot23" src="https://github.com/user-attachments/assets/3ad1fcbf-4f86-4520-afa6-2285c0baaa95" />

<br>
<p>&nbsp;</p>

**This is normal and safe!** The warning appears because the installer isn't digitally signed (signing costs $200-500/year).
**To proceed:**
1. Click **"More info"** on the warning screen
2. Click **"Run anyway"** button that appears
3. The installer is safe - all code is open-source and can be reviewed on GitHub

**🛡️ "Smart App Control blocked an app that may be unsafe" (Windows 11)**

<img width="460" alt="Smart App Control blocked an app that may be unsafe" src="docs/images/smart-app-control-blocked.png" />

Smart App Control has **no "Run anyway" button**. To install:
1. Type **Smart App Control** in the Windows search bar and click **Smart App Control settings** (Windows Security › App & browser control › Smart App Control settings).
2. Choose **Off**, then run the installer again.

<img width="520" alt="Smart App Control settings with Off selected" src="docs/images/smart-app-control-off.png" />

> ⚠️ On many PCs it can't be turned back on without resetting Windows; Defender and SmartScreen still protect you. Edge may also say the file *"isn't commonly downloaded"*: open Downloads (Ctrl + J) › **⋯ › Keep**. More fixes: [Troubleshooting](TROUBLESHOOTING.md).


3. **Terms of Use and Privacy Policy:** read them, choose **I accept**, then **Next** (you can't continue without accepting; with **I do not accept** a note explains that **Cancel** exits and nothing is installed). **Save as text file** keeps a copy. You accept once: the app won't ask again unless the terms change.

   <img width="420" alt="Installer Terms of Use and Privacy Policy page" src="docs/images/installer-terms-page.png" />
4. Choose installation options:
   - ✅ Create desktop shortcut (default: checked)
   - ✅ Launch after installation (default: checked)
5. **Uninstall shortcut (optional, first install only):** *No uninstall shortcut* is selected by default. You can instead put an "Uninstall Enhanced YouTube Downloader" shortcut **on the Desktop**, **in the Start menu folder**, or **in a folder you choose**.
6. Click Install and you're ready to download!

**Features:**
- Per-user install (no admin needed) to `%LocalAppData%\Programs\Enhanced YouTube Downloader`
- Terms of Use and Privacy Policy page (current version 1.3, accept once, save as .txt)
- Desktop and Start menu shortcuts, plus an optional uninstall shortcut where you choose
- Listed in Windows **Settings › Apps › Installed apps** with the current version, publisher (Thiink Media Graphics), size and a working Uninstall button
- Automatic updates keep shortcuts, settings and videos as they are
- FFmpeg + yt-dlp bundled for video download and conversion (no extra installs)
- Dependency validation on startup with download links

#### Uninstalling (Windows)

Use any of these: **Settings › Apps › Installed apps › Enhanced YouTube Downloader › Uninstall**, the app's **Settings › Advanced › Uninstall**, or your uninstall shortcut if you created one.

- You're asked whether to also remove your **settings and saved app data** (settings, video-info cache and unfinished download progress in `%AppData%\EnhancedYoutubeDownloader`). Choose **No** to keep them for a reinstall.
- **Your downloaded videos are never deleted.**
- Every shortcut the installer made is removed (Desktop, Start menu, your uninstall shortcut wherever you put it), plus shortcuts pinned to the taskbar or Start. Windows doesn't let apps unpin themselves, so a pinned taskbar button can stay visible until Explorer refreshes or you sign out; it no longer opens anything and you can right-click › Unpin it.
- FFmpeg + yt-dlp bundled for video download and conversion (no extra installs)
- Dependency validation on startup with download links

#### macOS (beta)

> 🆕 **Native macOS and Linux downloads start with the next release (v0.5.0).** They're marked **beta**: they're built and checked automatically, but we haven't tested them on a real Mac yet. Please [report anything that doesn't work](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform).

1. On the [latest release](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest), download the file for your Mac:
   - **Apple Silicon (M1, M2, M3, M4):** `EnhancedYoutubeDownloader-X.Y.Z-macos-arm64.dmg`
   - **Intel:** `EnhancedYoutubeDownloader-X.Y.Z-macos-x64.dmg`
   - Not sure? Apple menu › **About This Mac**: "Chip: Apple M…" means Apple Silicon.
2. Open the .dmg and drag **Enhanced YouTube Downloader** into **Applications**.
3. **First launch only:** the app isn't notarized by Apple yet, so macOS says it *"could not verify"* the app. Click **Done**, then open **System Settings › Privacy & Security**, scroll to *"Enhanced YouTube Downloader was blocked"* and click **Open Anyway** (enter your password). After that it opens normally.
4. Everything is bundled (yt-dlp, FFmpeg, the JavaScript runtime): no Homebrew or .NET needed. macOS 12 or newer.

**Updates:** the app tells you when a new version is out and opens the new .dmg for you; drag it into Applications again to replace the old copy. Your settings (in `~/Library/Application Support/EnhancedYoutubeDownloader`) are kept.

#### Linux (beta)

> 📦 **Heads-up: the Linux download is large, about 160 MB** (AppImage; the .tar.gz is about 170 MB and unpacks to about 340 MB), compared with about 93 MB for the Windows installer. It bundles its own .NET runtime, yt-dlp and a full static FFmpeg so it runs on any distribution without installing anything. Use a good connection, and keep about 400 MB free.

1. On the [latest release](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest), download `EnhancedYoutubeDownloader-X.Y.Z-linux-x64.AppImage` (one file that runs on most distributions: Ubuntu 22.04+, Debian 12+, Fedora, Mint, Arch, …).
2. Make it executable: right-click › **Properties › Permissions › Allow executing file as program**, or:
   ```bash
   chmod +x EnhancedYoutubeDownloader-*-linux-x64.AppImage
   ```
3. Double-click it (or run `./EnhancedYoutubeDownloader-*-linux-x64.AppImage`).
4. **Doesn't open?** Ubuntu 22.04 and newer need FUSE 2 for AppImages: `sudo apt install libfuse2` (Ubuntu 24.04: `libfuse2t64`). Or run it with `--appimage-extract-and-run`, or use the `.tar.gz` (extract and run `EnhancedYoutubeDownloader`).
5. Everything is bundled (yt-dlp, FFmpeg, the JavaScript runtime): no .NET or other installs needed. x64 only for now.

**Updates:** the app tells you when a new version is out and opens the new AppImage download; replace the old file with it. Settings live in `~/.config/EnhancedYoutubeDownloader`. Finished-download notifications use `notify-send` (installed on most desktops).

| | Windows | macOS (beta) | Linux (beta) |
|---|---|---|---|
| Download | Setup .exe (~93 MB) | .dmg (Apple Silicon / Intel) | .AppImage (~160 MB) or .tar.gz (~170 MB) |
| Updates | Automatic, in place | Notified, opens the download | Notified, opens the download |
| Notifications | Windows notification center | Notification Center | notify-send |
| First-launch warning | SmartScreen / Smart App Control | "Open Anyway" in Privacy & Security | none (make it executable) |

### Building from Source

#### Prerequisites
- .NET 9.0 SDK
- PowerShell (for FFmpeg download)
- Inno Setup 6+ (optional, for building Windows installer)

#### Build Steps

1. Clone the repository:
```bash
git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
cd EnhancedYoutubeDownloader
```

2. Restore dependencies:
```bash
dotnet restore
```

3. Build the solution:
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run --project src/Desktop/EnhancedYoutubeDownloader.csproj
```

### Building for Distribution

#### Standard Distribution
```bash
dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r win-x64 --self-contained
dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r linux-x64 --self-contained
dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r osx-arm64 --self-contained
```
The build downloads the right yt-dlp, FFmpeg/ffprobe and QuickJS for the target system (PowerShell 7 `pwsh` is needed on Linux/macOS).

#### Linux AppImage and macOS dmg
Built by GitHub Actions: **Actions › Build Linux & macOS › Run workflow** (version, and "upload" to add the files to the release). Locally: `packaging/linux/build-appimage.sh X.Y.Z` (Linux) and `packaging/macos/build-dmg.sh X.Y.Z osx-arm64` (macOS). Never upload a `.zip` for Linux/macOS: Windows auto-updates use `EnhancedYoutubeDownloader-*.zip`.

#### Windows Installer
Build a professional Windows installer with desktop shortcut and launch options:

**Automated Build (PowerShell):**
```powershell
.\build-installer.ps1
```

**Manual Build:**
```bash
# 1. Publish self-contained application
dotnet publish src/Desktop/EnhancedYoutubeDownloader.csproj -c Release -r win-x64 --self-contained

# 2. Build installer with Inno Setup
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" setup.iss

# Installer output: release/EnhancedYoutubeDownloader-Setup-v0.4.17.exe
```

**Installer Features:**
- Terms of Use + Privacy Policy page from `Installer Docs/` (current version in `Installer Docs/terms.json`)
- Desktop shortcut creation (default: enabled)
- Launch application after installation (default: enabled)
- Start Menu shortcut, plus an optional uninstall shortcut (Desktop, Start menu or any folder)
- Add/Remove Programs integration (kept current by the app after automatic updates)
- Uninstall removes every shortcut and, if the user agrees, the app data; never videos

**Releases:** see `.claude/agents/release-version-manager-agent.md` and `scripts/prepare-release.py` (version bump, CHANGELOG, What's new, terms marker), and [CHANGELOG.md](CHANGELOG.md).

See [CLAUDE.md](CLAUDE.md) for detailed build instructions.

## Architecture

The application follows a clean architecture pattern with clear separation of concerns:

```
src/
├── Core/           # Business logic and services
├── Desktop/        # Avalonia UI application
├── Shared/         # Shared models and interfaces
└── Tests/          # Unit and integration tests
```

### Key Components

<br>
<img width="1186" alt="Download queue while a download is starting" src="docs/images/app-download-progress.png" />
<br>
<p>&nbsp;</p>

- **YtDlpDownloadService**: Runs yt-dlp/FFmpeg per download, with pause, cancel, restart and parallel limits
- **QueryResolver**: Turns links and search words into videos, playlists or channels
- **CacheService**: Handles metadata caching with SQLite
- **YtDlpErrorClassifier / BrowserCookieHelper**: Detects sign-in walls and supplies cookies (cookies.txt or Firefox)
- **UpdateService / UpdateCoordinator**: Checks GitHub Releases, shows progress and installs updates
- **DashboardViewModel**: Main UI logic and queue management

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests for new functionality
5. Submit a pull request

## Credits

- **Mustapha C.A Jr** - Creator and developer
- **[Thiink Media Graphics](https://www.thiinkmediagraphics.com/)** ([ThiinkMG](https://github.com/ThiinkMG) on GitHub) - Design, graphics and landing page

## Terms of Use & Privacy

**In short:** the app is free and open source, has no accounts, ads, analytics or telemetry, and keeps your downloads, settings and cookies on your computer. Use it only for content you have the right to download and follow each site's rules.

You accept the terms once (when installing, or the first time you open the app). The current version is **1.3, last updated December 8, 2026** (v1.2 added the web version; v1.3 covers the macOS and Linux beta: where each system keeps your settings, its notifications, and how updates work there; the app asks for it with the next update); every version is kept in [Installer Docs](Installer%20Docs). Updates only ask again when the version changes.

- 📜 [Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5)
- 🔒 [Privacy Policy](https://whimsical-shock-d5d.notion.site/Privacy-Policy-429eeb9638a08158873bd917e45e91f9)
- 📖 [Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- Original [YoutubeDownloader](https://github.com/Tyrrrz/YoutubeDownloader) by Tyrrrz
- [Thiink Media Graphics](https://www.thiinkmediagraphics.com/) for design and landing page
- [yt-dlp](https://github.com/yt-dlp/yt-dlp) and [FFmpeg](https://ffmpeg.org/) for downloading and conversion
- [YoutubeExplode](https://github.com/Tyrrrz/YoutubeExplode) for video info
- [Avalonia UI](https://avaloniaui.net/) for cross-platform UI
- [Material Design](https://material.io/) for design system

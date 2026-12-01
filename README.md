# Enhanced YouTube Downloader

> **🎉 Automatic updates are fixed (v0.4.10 and newer).** Versions **v0.4.8 and older** can't update themselves because of bugs. Please download the [latest installer](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest) once; after that the app updates itself.
>
> 📬 **Get notified of new releases:** [Sign up for update emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform). We'll email you directly from **Thiink Media Graphics** whenever a new version is out.
>
> 🐞 **Found a bug or have an idea?** Tell us on the [Bug Report & Suggestion Form](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform). Your reports shape the next release.
>
> 📖 **New to the app?** The [Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2) has tutorials, every setting explained, a glossary and an FAQ.

A free, open-source Windows app for downloading videos and audio from YouTube, TikTok, X / Twitter, Facebook and 1,800+ other sites, with a clean queue, subtitles, MP3 export and automatic updates.

**Created by Mustapha C.A Jr** · designed in partnership with **[Thiink Media Graphics](https://www.thiinkmediagraphics.com/)**

## 🌐 [View Landing Page](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/)

<br>
<img width="1186" alt="Enhanced YouTube Downloader main window with a finished download and its Link, Open, Restart and Delete buttons" src="docs/images/app-main-window.png" />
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
- ✅ Windows 10/11 (installer with automatic updates)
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
- 🚀 **Automatic Updates** - Prompted on startup with a progress window, or check any time from Settings › General › Check for updates now (Windows)
- 🚀 **Light and Dark Themes** - Follows Windows automatically or pick one
- 🚀 **Copy or Open the Original Link** - Every download has a **Link** button: copy the video's link or open the original video on its site
- 🚀 **Duplicate Downloads** - Already have that video? Choose **Replace existing video**, **Keep both** (saved as "Video (N).mp4", the next number up) or **Rename and save**. Remember your choice, or set it in Settings › Advanced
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
| | Automatic Updates | Checks for a new version at startup and asks before installing. To check any time, click **Check for updates now** right below it. |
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

The app checks for updates at startup and asks **Update Now / Later**. Update Now shows the download progress and the install folder, then the app closes, installs and reopens by itself (about 10–20 seconds). Later installs it the next time you close the app.

> **On v0.4.8 or older?** Those versions can't finish an automatic update. Download and run the latest installer from [Releases](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/latest). It updates in place and keeps your downloads. On **v0.4.9**, choose **Update Now** (not Later) when prompted.

---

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
1. **[Download EnhancedYoutubeDownloader-Setup-v0.4.15.exe](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/download/v0.4.15/EnhancedYoutubeDownloader-Setup-v0.4.15.exe)** (~93 MB)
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

3. Choose installation options:
   - ✅ Create desktop shortcut (default: checked)
   - ✅ Launch after installation (default: checked)
4. Click Install and you're ready to download!

**Features:**
- Professional Windows installer with desktop shortcut
- Start Menu integration with uninstall shortcut
- Add/Remove Programs integration
- Custom uninstaller (uninstall.exe) in install folder
- Smart uninstaller with optional data cleanup
- FFmpeg + yt-dlp bundled for video download and conversion (no extra installs)
- Dependency validation on startup with download links

> ⚠️ **Note:** Only Windows is currently supported and tested. The download pipeline expects Windows builds of yt-dlp/FFmpeg, so the macOS and Linux steps below are experimental and may not work.

#### Mac & macOS
Currently, Mac support is experimental. To run Enhanced YouTube Downloader on Mac:

1. **Install .NET 9.0 Runtime**:
   - Download from [dotnet.microsoft.com/download/dotnet/9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
   - Choose "macOS" → "x64" or "ARM64" (for M1/M2 Macs)
   - Run the installer package

2. **Download and Run**:
   ```bash
   # Clone the repository
   git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
   cd EnhancedYoutubeDownloader

   # Restore dependencies
   dotnet restore

   # Run the application
   dotnet run --project src/Desktop/EnhancedYoutubeDownloader.csproj
   ```

**Note:** Full Mac installer coming soon!

#### Linux
To run on Linux:

1. **Install .NET 9.0 Runtime**:
   ```bash
   # Ubuntu/Debian
   wget https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb -O packages-microsoft-prod.deb
   sudo dpkg -i packages-microsoft-prod.deb
   sudo apt-get update && sudo apt-get install -y dotnet-runtime-9.0

   # Fedora/RHEL
   sudo dnf install dotnet-runtime-9.0

   # Arch Linux
   sudo pacman -S dotnet-runtime
   ```

2. **Download and Run**:
   ```bash
   # Clone the repository
   git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
   cd EnhancedYoutubeDownloader

   # Restore dependencies
   dotnet restore

   # Run the application
   dotnet run --project src/Desktop/EnhancedYoutubeDownloader.csproj
   ```

**Note:** Experimental. You'll likely need to install `yt-dlp` and `ffmpeg` yourself (for example `sudo apt install ffmpeg` and `pipx install yt-dlp`).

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
dotnet publish -c Release -r win-x64 --self-contained
# Experimental:
dotnet publish -c Release -r linux-x64 --self-contained
dotnet publish -c Release -r osx-x64 --self-contained
```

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

# Installer output: release/EnhancedYoutubeDownloader-Setup-v0.4.15.exe
```

**Installer Features:**
- Desktop shortcut creation (default: enabled)
- Launch application after installation (default: enabled)
- Start Menu shortcuts (app + uninstaller)
- Add/Remove Programs integration
- Smart data cleanup on uninstall with user confirmation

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

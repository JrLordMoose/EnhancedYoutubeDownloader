# Web app: technical guide

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#web)** · [🌐 Open the web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

For any device with a browser: desktop (Windows, Mac, Linux, Chromebook), tablet or phone (iPhone, iPad, Android). Nothing to download or install, no account.
Looking for plain, step-by-step instructions? Use the
[Help Center › Use the web app](https://whimsical-shock-d5d.notion.site/Use-the-web-app-on-your-phone-432eeb9638a081749996e7fb047bc083) instead.
Other systems: [Windows](windows.md) · [macOS](macos.md) · [Linux](linux.md) · [AI agents & Claude Code (developers)](README.md#use-it-with-ai-agents-developers-windows) · [all guides](README.md) · [all download options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html)

## Contents
1. [Web app or desktop app?](#web-app-or-desktop-app)
2. [How to use it](#how-to-use-it)
3. [Supported sites](#supported-sites)
4. [Limits, explained](#limits-explained)
5. [Where your file goes](#where-your-file-goes)
6. [Privacy and safety](#privacy-and-safety)
7. [Troubleshooting](#troubleshooting)
8. [Run your own copy](#run-your-own-copy)

## Web app or desktop app?

| | Web app | Desktop app (Windows, macOS, Linux) |
|---|---|---|
| Install | Nothing, opens in the browser | Installer / .dmg / AppImage |
| Formats | MP4 or MP3 | MP4, WebM, MP3 |
| Videos | One at a time, up to 60 min and 1080p | Playlists, channels, any length, highest quality available |
| Sites | 13 popular sites ([list](#supported-sites)) | 1,800+ sites, plus sites that need you signed in |
| Extras | | Queue, pause/resume, subtitles (embedded, burned-in, AI), tags and cover art |

**Developers:** neither app is driven by AI agents. For that, use **eyd**, the command-line version that Claude Code, Codex, Cursor, Gemini CLI and other coding agents can run on a Windows PC: [how to install and add it](README.md#use-it-with-ai-agents-developers-windows).

## How to use it

1. Copy a video link (in the YouTube, TikTok, Instagram… app: **Share › Copy link**).
2. Open **<https://enhanced-youtube-downloader-web.onrender.com/>** and paste it (the **Paste** button reads your clipboard).
3. Tap **Get video**, choose **MP4** (video) or **MP3** (audio) and a quality, then **Download**.
4. When it's ready, tap **Save video** and save the file.

**Android:** install it as an app (browser menu › **Install app** / **Add to Home screen**). It then appears in the **Share** menu of other apps,
so you can send a video straight to it. **iPhone/iPad:** Share › **Add to Home Screen** opens it like an app (sharing straight to it isn't supported by iOS; copy and paste the link).

## Supported sites

Single videos or posts from: YouTube (videos, Shorts, youtu.be), TikTok, Instagram (Reels and video posts), X (Twitter), Facebook (public videos and Reels),
Dailymotion, Twitch (clips and past broadcasts), SoundCloud (tracks, saved as MP3), Streamable, Pinterest (video pins) and Bluesky.

**Not on the web app:** playlists, channels and profiles; live streams; private or members-only videos; posts a site marks as sensitive,
mature or age-restricted; anything else that needs you signed in (Reddit and Vimeo now do). Being logged in to the site on your device doesn't help,
because the web app downloads from our server, which can't use your sign-in ([why](#sensitive-or-age-restricted-posts)). Bilibili and Rumble block our server's address. The desktop app handles these with your own sign-in ([Cookies Guide](../COOKIES_GUIDE.md)).

## Limits, explained

The footer of the web app says: *"Web version limits: videos up to 60 minutes and 500 MB. Files are deleted from our server after 30 minutes."*
It runs on one small shared server that downloads the video for you and then sends the file to your phone, so these limits keep it fast and free
for everyone. The desktop app has none of them. They may change ([Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5), section 6).

| Limit | What it means | If you hit it |
|---|---|---|
| **Videos up to 60 minutes** | Longer videos take too long to process on a shared server | You're told before anything downloads. Use the desktop app |
| **Files up to 500 MB** | Your file waits on the server until you save it, so its size is capped | Pick a lower quality, or MP3 for audio only |
| **Quality up to 1080p** | Higher resolutions make files too large | Use the desktop app for the highest quality available |
| **10 downloads per hour per visitor** | Keeps it fair for everyone | "Too many requests": wait a few minutes |
| **Deleted after about 30 minutes** | The file is removed automatically once it's ready, sooner if the download fails or the server restarts | Save it straight away. Missed it? Paste the link again |

The current numbers are always shown in the web app's footer and come from the server settings (`/api/config`).

## Where your file goes

- **iPhone/iPad:** Safari asks to download it; it goes to **Files › Downloads**. To put a video in **Photos**, open it in Files, tap **Share › Save Video**.
- **Android:** your **Downloads** folder; videos also appear in Google Photos under **Library › Download**.
- **Computer:** your browser's Downloads folder.

## Privacy and safety

- Open source, no account, no ads, no tracking, no cookies.
- The server receives the link you paste and your IP address, uses them only to finish your download and stop abuse, keeps the IP in memory for about an hour,
  and deletes your file after about 30 minutes. Full details: [Privacy Policy](https://whimsical-shock-d5d.notion.site/Privacy-Policy-429eeb9638a08158873bd917e45e91f9), section 4.
- Nothing is installed on your device.

## Troubleshooting

| Problem | Fix |
|---|---|
| "…marked this as sensitive or age-restricted" | See [Sensitive or age-restricted posts](#sensitive-or-age-restricted-posts) below. Use the desktop app with your own sign-in. |
| "Prove it isn't a bot" / "signed-in account" | The site is blocking our server for now. Try again later, or use the desktop app with your own sign-in. |
| "…is limiting requests from our server" (often Instagram) | Wait a few minutes and try again, or use the desktop app. |
| "Bilibili / Rumble blocks downloads from our web server" | Those sites refuse our server's address. The desktop app downloads them from your own connection. |
| "This video is longer than 60 minutes" / too large | Pick a lower quality or MP3, or use the desktop app. |
| "Too many requests" | Wait a few minutes (10 downloads per hour per visitor). |
| Private or members-only | Can't be downloaded on the web app. If you have access, the desktop app can use your sign-in. |
| The link isn't accepted | Only the [supported sites](#supported-sites) work, and only single videos or posts. |
| The file is gone | Files are deleted after about 30 minutes. Paste the link again. |

### Sensitive or age-restricted posts

<a id="sensitive-tiktok-posts"></a>

**What you see:** *"[Site] marked this as sensitive or age-restricted, so it only opens for signed-in adults…"* with a **Get the free Desktop app** button.

**Which sites:** any site that hides some posts from signed-out visitors. For example:

| Site | What the site calls it |
|---|---|
| TikTok | *"This post may not be comfortable for some audiences"* |
| YouTube | Age-restricted (*"Sign in to confirm your age"*) |
| Instagram, Facebook | Sensitive content / age-restricted posts |
| X (Twitter), Bluesky | Sensitive media / adult content warnings |
| Reddit | NSFW / over 18 (Reddit needs a sign-in for most posts on the web app anyway) |
| Dailymotion, Twitch, Vimeo | Age-restricted or mature content |

Sites change these rules often, so a post that opened last month may need a sign-in today.

**Why:** these posts only open for a signed-in adult account. The web app doesn't download in your browser: our server fetches the video
and sends you the file. The server has no account on these sites, and it can't use yours, so being logged in on your phone or computer
doesn't help. Browsers deliberately stop websites from using your sign-in on other sites, and we don't ask for your login or cookies:
handing a website your login session is risky, and the web app keeps no account data at all.

**Fix:** use the [desktop app](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html) (Windows, Mac, Linux). When it says the
post needs a sign-in, choose your browser's cookies or a cookies.txt file exported from the site while you're signed in ([Cookies Guide](../COOKIES_GUIDE.md)).
Your sign-in stays on your computer and is never sent to us. Tested December 2026: a sensitive post fails on the web app and downloads in
the desktop app with a cookies.txt.

More help: [TROUBLESHOOTING.md › Web app](../TROUBLESHOOTING.md#web-app) · [Help Center FAQ](https://whimsical-shock-d5d.notion.site/5-Troubleshooting-FAQ-429eeb9638a081dc9f96dd426e5bc703).

## Run your own copy

The web app is ASP.NET Core 9 with yt-dlp and FFmpeg, packaged as a Docker image. Endpoints, safety measures, every setting and Render deployment
are in [src/Web/README.md](../src/Web/README.md).

```bash
git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
cd EnhancedYoutubeDownloader
dotnet run --project src/Web
```

---

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#web)** · [🌐 Open the web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

<sub>More: [🐞 Report a bug](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [💬 Share feedback or an idea](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [📬 Get new-release emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform) · [⭐ GitHub repository](https://github.com/JrLordMoose/EnhancedYoutubeDownloader)</sub>

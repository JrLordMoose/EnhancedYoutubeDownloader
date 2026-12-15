# 💬 Subtitles Guide

How subtitles and AI subtitles work in Enhanced YouTube Downloader, which video player to use, and what to do when subtitles don't show up.

> **🛠️ We're actively working on the subtitle features.** Subtitles depend on what each site sends, and YouTube sometimes refuses caption requests for a while. Since v0.5.3 the app retries, tells you on the download card when no subtitles arrived, and can create them with AI. If something still doesn't work for you, please [report it](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/issues).

## Contents

- [Quick start](#quick-start)
- [The three subtitle styles](#the-three-subtitle-styles)
- [Which video player to use (we recommend VLC)](#which-video-player-to-use-we-recommend-vlc)
- [AI subtitles (free, on your computer)](#ai-subtitles-free-on-your-computer)
- [MP3 downloads](#mp3-downloads)
- [When subtitles don't show up](#when-subtitles-dont-show-up)
- [Other apps for making subtitles from a video](#other-apps-for-making-subtitles-from-a-video)

## Quick start

1. Open **Settings › Downloads** and turn on **Download Subtitles**.
2. Choose your **Subtitle Language** and a **Subtitle Style** (see below).
3. For videos that have no subtitles, also turn on **AI Subtitle Generation**.
4. Watch the video in **[VLC](https://www.videolan.org/vlc/)** (free) if you picked **Embedded**.

The download window also has a **Subtitles** switch, so you can turn them on or off for one download.

## The three subtitle styles

| Style | What you get | Works in |
|---|---|---|
| **Embedded (Basic)** | A subtitle track inside the video file. You switch it on in your player. | VLC, mpv and most desktop players. **Not** the built-in Windows player (see below). |
| **Burned-In (Styled)** | Subtitles drawn into the picture, Netflix-style. Always visible, can't be turned off. | Every player, phone and website. Takes longer (the video is re-encoded). |
| **External File (.srt)** | A separate `Video.en.srt` file next to the video. | Almost every player: keep the `.srt` in the same folder with the same name. Also good for editing and uploading. |

Not sure? Pick **External File (.srt)**: it works almost everywhere and you can still open it in VLC.

## Which video player to use (we recommend VLC)

**Embedded subtitles show in [VLC media player](https://www.videolan.org/vlc/)** (free, for Windows, Mac and Linux): open the video, then **Subtitle › Sub Track** and pick the track.

**Known issue:** the built-in Windows player (Media Player / Movies & TV) often doesn't show embedded subtitles. We haven't checked QuickTime on macOS or every Linux player yet. We're working on it. Until then:

- use **[VLC](https://www.videolan.org/vlc/)**, or
- set **Subtitle Style** to **External File (.srt)** or **Burned-In**.

## AI subtitles (free, on your computer)

Turn on **Settings › Downloads › AI Subtitle Generation**. When a video has no subtitles in your language, or the site refuses to send them, the app writes them itself with OpenAI's Whisper:

- **Free and private.** It runs on your computer. Nothing is uploaded, there's no account and no limit.
- **One-time download.** The first time, it downloads a ~141 MB model; after that it works offline.
- **Slower than downloading.** Expect roughly real time or faster, depending on your computer. The download card shows the progress.
- **Accuracy.** Good for clear speech; names and noisy audio can have mistakes.
- **AI Subtitle Language.** Leave it on **Auto** unless the language is detected wrongly.

The result follows your **Subtitle Style**: embedded in the video, burned in, or saved as an `.srt`.

## MP3 downloads

An MP3 can't hold subtitles, so with subtitles on, an MP3 download saves a separate `Song.en.srt` (or `Song.srt` from AI subtitles) next to it, whatever style you picked. Since v0.5.3, AI subtitles also work for MP3s.

## When subtitles don't show up

| What you see | Why | What to do |
|---|---|---|
| "Retrying subtitles (1 of 3)..." on the card | The site didn't send them on the first try (YouTube often limits caption requests). | Wait: the app retries by itself. |
| "No subtitles from the site this time (Restart later to try again)" | The video has none in your language, or the site kept refusing. | **Restart** the download later, choose another language, or turn on **AI Subtitle Generation**. |
| "AI subtitles not created: ..." | Whisper couldn't run (the reason is shown). | Check your internet connection for the one-time model download and free disk space, then **Restart**. |
| The video plays but there are no subtitles | You chose **Embedded** and your player doesn't show the track. | Open it in **[VLC](https://www.videolan.org/vlc/)**, or switch the style to **External File (.srt)**. |
| No `.srt` next to an MP4 | With **Embedded**, the subtitles are inside the video, not a separate file. | Choose **External File (.srt)** to get a file. |

Still stuck? See [Troubleshooting](TROUBLESHOOTING.md) or [open an issue](https://github.com/JrLordMoose/EnhancedYoutubeDownloader/issues).

## Other apps for making subtitles from a video

If you need more control (editing, translating, timing), these work with the videos you download. We're not affiliated with any of them; prices and free plans change, so check their sites.

**Free**

| App | Systems | Good for |
|---|---|---|
| [VLC media player](https://www.videolan.org/vlc/) | Windows, Mac, Linux | Watching with embedded or `.srt` subtitles (recommended player) |
| [Subtitle Edit](https://www.nikse.dk/subtitleedit) | Windows (Linux via Mono) | Editing and syncing subtitles; has built-in Whisper "audio to text" |
| [Buzz](https://github.com/chidiwilliams/buzz) | Windows, Mac, Linux | Turning audio or video into subtitles with Whisper, offline |
| [Aegisub](https://aegisub.org/) | Windows, Mac, Linux | Detailed timing and styling of subtitles |
| [mpv](https://mpv.io/) | Windows, Mac, Linux | Lightweight player that shows embedded subtitles |

**Paid (most have a free trial or free plan)**

| App | Good for |
|---|---|
| [MacWhisper](https://goodsnooze.gumroad.com/l/macwhisper) | Fast Whisper subtitles on Mac (free version with smaller models) |
| [Descript](https://www.descript.com/) | Editing video by editing the transcript, with captions |
| [Kapwing](https://www.kapwing.com/) | Auto-subtitles in the browser, for social videos |
| [Happy Scribe](https://www.happyscribe.com/) | Accurate subtitles and translations in many languages |
| [Rev](https://www.rev.com/) | AI or human-made captions when accuracy matters |
| [Adobe Premiere Pro](https://www.adobe.com/products/premiere.html) | Speech-to-text captions inside a professional editor |

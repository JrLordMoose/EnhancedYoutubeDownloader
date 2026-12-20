# Use Enhanced YouTube Downloader with Claude Code (eyd)

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#developers)** · [📱 Web app](https://enhanced-youtube-downloader-web.fly.dev/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

For developers who use [Claude Code](https://code.claude.com). **eyd** is a command-line version of the
downloader, plus a Claude Code plugin, so Claude can download a video or part of one, pull frames,
make contact sheets and transcripts, and get back file paths with the real frame rate, resolution
and duration. Windows today; the tool itself also builds on macOS and Linux.
Other systems: [Windows](windows.md) · [macOS](macos.md) · [Linux](linux.md) · [Web app](web.md)

> EYD **gets and cuts** the video (download, segments, frames, contact sheets, transcripts).
> To have Claude **explain what is in** a video, use a video-watching skill such as `watch`.

## Contents
1. [What you need](#what-you-need)
2. [Install](#install)
3. [Ask Claude](#ask-claude)
4. [The EYD: shortcut](#the-eyd-shortcut)
5. [What you get back](#what-you-get-back)
6. [Contact sheets](#contact-sheets)
7. [Command line](#command-line)
8. [Where files go, cache and updates](#where-files-go-cache-and-updates)
9. [Sign-in](#sign-in)
10. [Limits and rules](#limits-and-rules)

## What you need

- A clone of this repository and the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).
- [Claude Code](https://code.claude.com) on the same PC (for the plugin).
- Optional: the desktop app installed. eyd then uses the app's sign-in settings and its yt-dlp
  when that one is newer.

## Install

```powershell
git clone https://github.com/JrLordMoose/EnhancedYoutubeDownloader.git
cd EnhancedYoutubeDownloader
.\tools\EydCli\install.ps1
```

This builds `eyd.exe` into `~/.eyd/bin` with yt-dlp, FFmpeg, ffprobe and a JavaScript runtime
next to it, then installs the **eyd** plugin for your user (from the local plugin folder
`packaging/claude-plugin`). Start a new Claude Code session afterwards. Run the script again after
pulling updates. `-SkipPlugin` installs only the command-line tool.

Without the script, in Claude Code:

```text
/plugin marketplace add ./packaging/claude-plugin
/plugin install eyd@eyd-tools
```

The plugin works in Claude Code sessions on your PC. Cloud sessions (claude.ai/code) can't reach
it.

## Ask Claude

Pair an action word (download, grab, get, pull, save, rip, fetch, clip, cut, extract) with a
video, link or name:

- "download this video https://youtu.be/…"
- "grab the clip of the dunk from the NBA channel"
- "get keyframes from <link> between 0:10 and 0:20"
- "make a contact sheet of <link> from 2:00 to 2:10, every 5th frame"
- "get the transcript of <link>"

Claude first says what it will download and with which settings, then asks **"Do you want me to
run the Enhanced YouTube Downloader (EYD) skill on this?"** Nothing is downloaded until you say yes.
A name or topic that matches several videos gets a numbered list to pick from.

## The EYD: shortcut

Start a message with `EYD:` to run straight away, with no question:

```text
EYD: <link | video name | topic> | res=1080 | fps=60 | start=1:20 | end=1:45 | frames=keyframes | sheet | out=<folder> | audio-only | subs
```

| Parameter | Values | Default |
|---|---|---|
| `res` | `360` … `2160`, or `best` | best up to 1080p |
| `fps` | `24`, `30`, `60` … | highest available |
| `start`, `end` | `80`, `1:20`, `1:02:03.5`, `1m20s` | whole video (only that part is downloaded) |
| `frames` | `keyframes`, `all` (every frame), `every:N` | none |
| `sheet` | contact sheet(s) | off |
| `audio-only` | MP3 | off |
| `subs` | timestamped transcript (`lang=xx` for another language) | off |
| `out` | a folder | `./_downloads/eyd/<title>_<id>/` |

Example: `EYD: https://www.youtube.com/watch?v=aqz-KE-bpKQ | start=0:10 | end=0:20 | frames=keyframes | sheet`

The first time it runs in another project, Claude offers to add a short EYD usage doc to that
project's tools or plugins folder. Say no and it won't ask again there.

## What you get back

Every command prints one JSON result. For a download:

- `file.path`: the clip; `file.origin`: downloaded, from the cache, or cut from a cached video.
- `media`: `fps` and `fpsRational` (measured with **ffprobe**, e.g. `60/1` or `30000/1001`),
  `avgFps`, `resolution`, `duration`, `frameCount`.
- `frames`: the folder, `frames.json`, and for up to 60 frames the list itself. Each frame has
  `index` (frame number in the clip, from 0), `time` (seconds into the clip), `sourceTime` and
  `sourceFrame` (position in the original video) and `key` (keyframe or not). File names are
  `f<index>_t<seconds>.jpg`.
- `transcript`: `.json` (start, end, text) and `.txt` (`[m:ss.fff] text`).
- `notes`: anything you should know (lower quality than asked, variable frame rate, yt-dlp was
  updated or is old).

## Contact sheets

A grid of frames (5 × 6 per sheet). Each tile is labelled
`#index  t clip-time  src source-time f<source frame>`, keyframes are marked in yellow, and the
header gives the fps from ffprobe, the resolution and where the clip starts in the video, so
frames can be counted straight off the sheet. `sheet` on its own picks about 30 evenly spaced
frames. Layout options: `cols=`, `tile=` (pixels), `per-sheet=`.

## Command line

You can also run eyd yourself:

```text
eyd search  <words> [--limit 5]
eyd info    <url|words>                          details only, no download
eyd get     <url|words> [res=…] [fps=…] [start=…] [end=…] [frames=…] [sheet] [--audio-only] [subs] [out=…] [--full]
eyd frames  <video file> [frames=…] [sheet] [start=…] [end=…]
eyd transcript <url|words> [lang=en] [start=…] [end=…]
eyd update                                       update eyd's yt-dlp
eyd doctor                                       tools in use, yt-dlp version and age
eyd cache | eyd cache clean [--older-than 30d] [--max 5GB] [--all]
```

Exit codes: 0 ok, 1 error, 2 bad arguments, 3 several videos matched (pick one, run again with its URL).
Full reference: [tools/EydCli/README.md](../tools/EydCli/README.md).

## Where files go, cache and updates

| What | Where |
|---|---|
| Results | `./_downloads/eyd/<title>_<id>/` in the folder you run from. `_downloads/` is added to that repository's `.gitignore` |
| Cache | `~/.eyd/cache`, one folder per video. Running the same request again is instant; several ranges of one video can be cut from one download (`--full`) |
| Cache limit | 10 GB by default (`EYD_CACHE_MAX=5GB`, `0` = no limit). Over the limit, eyd removes the videos used longest ago, never the one just used. `eyd cache clean` cleans by hand. Your `_downloads/` results are never touched |
| yt-dlp | eyd uses the newer of its own copy and the desktop app's. `eyd update` updates its own. If a download fails the way an outdated yt-dlp does, eyd updates once and tries again |

## Sign-in

eyd uses the desktop app's sign-in settings (Settings › Advanced › Authentication: a cookies.txt
file or your browser's cookies). You can override it with `--browser firefox` or
`--cookies FILE`. Only the *kind* of sign-in is ever printed; cookie paths and contents never
appear in output or logs. See the [Cookies Guide](../COOKIES_GUIDE.md).

## Limits and rules

- Only download what you have the right to download, and respect each site's terms. eyd is meant
  for private research and reference. See the
  [Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5).
- Downloaded videos and frames are never committed or uploaded by the skill.
- `frames=all` on a long video would mean thousands of images: eyd stops at 1,000 frames
  (`max-frames=`) before downloading anything.

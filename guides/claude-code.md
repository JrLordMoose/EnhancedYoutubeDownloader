# Tutorial 2: Add eyd to Claude Code

**[← All guides](README.md)** · [Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#developers) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

**eyd tutorials:** [1. Install](eyd-install.md) · **2. Add to Claude Code** · [3. Add to other AI agents](ai-agents.md) · [4. Prompt library](eyd-prompts.md)

For developers who use [Claude Code](https://code.claude.com). The **eyd plugin** lets Claude download a
video or part of one, pull frames, make contact sheets and transcripts, and get back file paths with the
real frame rate, resolution and duration. It works in every project on your PC.

> EYD **gets and cuts** the video (download, segments, frames, contact sheets, transcripts).
> To have Claude **explain what is in** a video, use a video-watching skill such as `watch`.

## Contents
1. [Install the plugin](#install-the-plugin)
2. [Check that Claude sees it](#check-that-claude-sees-it)
3. [Ask Claude](#ask-claude)
4. [The EYD: shortcut](#the-eyd-shortcut)
5. [What you get back](#what-you-get-back)
6. [Contact sheets](#contact-sheets)
7. [First run in a new project](#first-run-in-a-new-project)
8. [Where files go, cache and updates](#where-files-go-cache-and-updates)
9. [Sign-in](#sign-in)
10. [Update or remove the plugin](#update-or-remove-the-plugin)
11. [Troubleshooting](#troubleshooting)
12. [Limits and rules](#limits-and-rules)

## Install the plugin

The plugin comes with eyd. Follow [Tutorial 1: Install](eyd-install.md) **without** `-SkipPlugin`: the
installer builds eyd and then runs these commands for you:

```powershell
claude plugin marketplace add ./packaging/claude-plugin
claude plugin install eyd@eyd-tools --scope user
```

Already installed eyd with `-SkipPlugin`? Run the two commands above in PowerShell from the cloned
`EnhancedYoutubeDownloader` folder, or type these in Claude Code opened in that folder:

```text
/plugin marketplace add ./packaging/claude-plugin
/plugin install eyd@eyd-tools
```

The path must start with `./`: Claude Code doesn't accept a full Windows path here.
More about plugins: [Install and manage plugins](https://code.claude.com/docs/en/plugins/install) (Claude Code docs).
**Start a new Claude Code session** afterwards so the plugin loads.

Or paste this prompt into Claude Code and let it do the work (it shows each command first):

```text
Install the EYD (Enhanced YouTube Downloader) plugin for Claude Code. Follow https://github.com/JrLordMoose/EnhancedYoutubeDownloader/blob/main/guides/eyd-install.md, Option B, without -SkipPlugin. Clone the repository into my home folder if it isn't there yet. Stop and tell me if git or the .NET 9 SDK is missing. At the end, run "claude plugin list" and "$HOME\.eyd\bin\eyd.exe doctor" and show me both.
```

<details>
<summary>Plain text version (for copying by hand)</summary>

Install the EYD (Enhanced YouTube Downloader) plugin for Claude Code. Follow https://github.com/JrLordMoose/EnhancedYoutubeDownloader/blob/main/guides/eyd-install.md, Option B, without -SkipPlugin. Clone the repository into my home folder if it isn't there yet. Stop and tell me if git or the .NET 9 SDK is missing. At the end, run "claude plugin list" and "$HOME\.eyd\bin\eyd.exe doctor" and show me both.

</details>

The plugin runs in Claude Code sessions **on your PC** (terminal, desktop app, IDE extensions). Cloud
sessions (claude.ai/code) run on another computer and can't reach it.

## Check that Claude sees it

In a new session, type `/plugin` and look for **eyd** under installed plugins, or in PowerShell:

```powershell
claude plugin list
```

Then try the shortcut below. If Claude answers with a download plan instead of running eyd, see
[Troubleshooting](#troubleshooting).

## Ask Claude

Pair an action word (download, grab, get, pull, save, rip, fetch, clip, cut, extract) with a
video, link or name:

```text
get keyframes from https://www.youtube.com/watch?v=aqz-KE-bpKQ between 0:10 and 0:20
```

Claude first says what it will download and with which settings, then asks **"Do you want me to
run the Enhanced YouTube Downloader (EYD) skill on this?"** Nothing is downloaded until you say yes.
A name or topic that matches several videos gets a numbered list to pick from.

More ready-made requests: [Tutorial 4: Prompt library](eyd-prompts.md).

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

Example:

```text
EYD: https://www.youtube.com/watch?v=aqz-KE-bpKQ | start=0:10 | end=0:20 | frames=keyframes | sheet
```

## What you get back

Claude reports the result as a short summary; eyd itself prints one JSON result:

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

Other skills can read `frames.json` directly, for example to count frames between two events.

## Contact sheets

A grid of frames (5 × 6 per sheet). Each tile is labelled
`#index  t clip-time  src source-time f<source frame>`, keyframes are marked in yellow, and the
header gives the fps from ffprobe, the resolution and where the clip starts in the video, so
frames can be counted straight off the sheet. `sheet` on its own picks about 30 evenly spaced
frames. Layout options: `cols=`, `tile=` (pixels), `per-sheet=`. Claude can open the sheet and look at it.

## First run in a new project

The first time EYD runs in a project, Claude offers to add a short EYD usage doc to that project's
tools or plugins folder. Say no and it won't ask again there (remembered in `~/.eyd/projects.json`,
outside the project).

## Where files go, cache and updates

| What | Where |
|---|---|
| Results | `./_downloads/eyd/<title>_<id>/` in the project. `_downloads/` is added to its `.gitignore` |
| Cache | `~/.eyd/cache`, one folder per video. The same request again is instant; several ranges of one video can be cut from one download (`full`) |
| Cache limit | 10 GB by default (`EYD_CACHE_MAX=5GB`, `0` = no limit). Over the limit, eyd removes the videos used longest ago, never the one just used. Ask Claude to "clean the EYD cache" to do it by hand. `_downloads/` is never touched |
| yt-dlp | eyd uses the newer of its own copy and the desktop app's. Ask Claude to "update EYD" (`eyd update`). If a download fails the way an outdated yt-dlp does, eyd updates once and tries again |

## Sign-in

eyd uses the desktop app's sign-in settings (Settings › Advanced › Authentication: a cookies.txt
file or your browser's cookies). You can override it with `--browser firefox` or
`--cookies FILE`. Only the *kind* of sign-in is ever printed; cookie paths and contents never
appear in output or logs. See the [Cookies Guide](../COOKIES_GUIDE.md).

## Update or remove the plugin

Update (after `git pull` in the cloned folder):

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\EydCli\install.ps1
```

Remove:

```powershell
claude plugin uninstall eyd@eyd-tools
claude plugin marketplace remove eyd-tools
```

To remove eyd itself too, see [Tutorial 1 › Uninstall](eyd-install.md#uninstall).

## Troubleshooting

| Problem | Fix |
|---|---|
| "Invalid marketplace source format" | Use `./packaging/claude-plugin` (relative) from the cloned folder, not a full path |
| `/plugin` doesn't list eyd | Run the installer again without `-SkipPlugin`, then start a **new** session |
| Claude doesn't ask / doesn't run eyd | Start the message with `EYD:`, or say "use the EYD skill". Check `claude plugin list` shows it enabled |
| Claude asks for permission to run `eyd.exe` | Normal the first time; choose to allow it. The plugin only allows `~/.eyd/bin/eyd.exe` |
| "eyd is missing" | Install it: [Tutorial 1](eyd-install.md) |
| Works locally, not on claude.ai/code | Expected: cloud sessions can't run programs on your PC |
| Downloads fail | Ask Claude to run `eyd doctor` and `eyd update`; see [Tutorial 1 › Troubleshooting](eyd-install.md#troubleshooting) |

## Limits and rules

- Only download what you have the right to download, and respect each site's terms. eyd is meant
  for private research and reference. See the
  [Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5).
- Downloaded videos and frames are never committed or uploaded by the skill.
- `frames=all` on a long video would mean thousands of images: eyd stops at 1,000 frames
  (`max-frames=`) before downloading anything.
- Windows only for now (the tool builds on macOS and Linux, but there's no installer there yet).

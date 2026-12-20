# eyd: Enhanced YouTube Downloader for Claude (command line + plugin)

Added: 2026-12-19

`eyd` is a command-line version of the downloader for Claude and scripts. It downloads a video or
only a segment, extracts keyframes, every frame or every Nth frame, builds contact sheets labelled
with frame numbers and times, gets timestamped transcripts, and prints one JSON result: file paths,
fps (measured with ffprobe), resolution, duration and the source URL.

The **`eyd` Claude Code plugin** (`packaging/claude-plugin/eyd`) wraps it in a skill that works in
every project on this PC. **EYD downloads and cuts; the `watch` skill explains what is in a video.**

**Tutorials:** [1. Install](../../guides/eyd-install.md) · [2. Claude Code](../../guides/claude-code.md) · [3. Other AI agents](../../guides/ai-agents.md) · [4. Prompt library](../../guides/eyd-prompts.md) · instructions for any agent: [`packaging/agents/eyd-instructions.md`](../../packaging/agents/eyd-instructions.md)

## Install

```powershell
.\tools\EydCli\install.ps1
```

This publishes `eyd.exe` to `~/.eyd/bin` with yt-dlp, ffmpeg, ffprobe and qjs next to it, then adds
the local marketplace `packaging/claude-plugin` and installs `eyd@eyd-tools` for your user. Start a
new Claude Code session afterwards. `-SkipPlugin` installs only the command-line tool. Re-run after
changes. Local plugins don't reach cloud sessions (claude.ai/code); those would need a remote
server (not built).

## Using it from Claude

| You type | What happens |
|---|---|
| A trigger phrase: download, grab, get, pull, save, rip, fetch, clip, cut or extract + a video, link or name | Claude restates what it will download and asks **"Do you want me to run the Enhanced YouTube Downloader (EYD) skill on this?"** |
| `EYD: <link or name or topic> \| key=value …` | Runs straight away (the plugin's hook spots the prefix) |

```
EYD: <link | video name | topic> | res=1080 | fps=60 | start=1:20 | end=1:45 | frames=keyframes | sheet | out=<folder> | audio-only | subs
```

Full trigger list and parameters: [`packaging/claude-plugin/eyd/skills/eyd/references/triggers.md`](../../packaging/claude-plugin/eyd/skills/eyd/references/triggers.md).
A name or topic that matches several videos lists the top results and asks you to pick.

The first time the skill runs in another project it offers to add a short usage doc to that
project's tools or plugins folder (and remembers a "no" in `~/.eyd/projects.json`).

## Commands

```text
eyd search  <words> [--limit 5]
eyd info    <url|words> [--first]                 details only, no download
eyd get     <url|words> [res=1080] [fps=60] [start=1:20] [end=1:45]
            [frames=keyframes|all|every:N] [sheet] [--audio-only] [subs] [lang=en]
            [out=DIR] [--full] [--no-cache] [--first]
eyd frames  <video file> [frames=…] [sheet] [start=…] [end=…] [out=DIR]
eyd transcript <url|words> [lang=en] [start=…] [end=…] [out=DIR]
eyd update                                       update eyd's own yt-dlp (yt-dlp -U)
eyd doctor                                       tools in use, yt-dlp version and age
eyd cache                                        what's cached, total vs the limit
eyd cache clean [--older-than 30d] [--max 5GB] [--all]
```

`--key value` and `key=value` both work. Exit codes: 0 ok, 1 error, 2 bad arguments,
3 several videos matched (`"status": "choose"`, pick one and run again with its URL).

- **Resolution:** best up to 1080p unless `res=` says otherwise (`res=best` lifts the cap).
- **Segments:** with `start`/`end` only that part is downloaded (cut on exact frames). `--full`
  downloads the whole video once and cuts ranges from it, which is faster for several ranges.
- **Frames:** file names are `f<index>_t<clip seconds>.jpg`; `frames.json` lists index (frame
  number in the clip), time, source time, source frame, keyframe flag and path. `max-frames`
  (default 1000) stops a huge extraction *before* anything is downloaded.
- **Contact sheets:** 5 × 6 tiles per sheet; each tile is labelled `#index  t clip-time
  src source-time f<source frame>`, keyframes in yellow, and the header gives fps (ffprobe, as a
  fraction too), resolution and where the clip starts. `sheet` without `frames=` picks about 30
  evenly spaced frames. Layout: `cols=`, `tile=` (px), `per-sheet=`.
- **Transcript:** manual subtitles first, else automatic captions; `.json` (start, end, text) and
  `.txt` (`[m:ss.fff] text`), trimmed to `start`/`end` when given.

## Where things go

| What | Where |
|---|---|
| Results | `./_downloads/eyd/<title>_<id>/` in the folder you run from. `_downloads/` is added to that repository's .gitignore. `out=` overrides (then .gitignore is left alone) |
| Cache | `~/.eyd/cache/<site>-<id>/` (`EYD_CACHE` overrides). `info.json`, full videos, segments, subtitles. Limit 10 GB (see Cache size) |
| Tools | next to `eyd.exe`, else the installed app (`%LOCALAPPDATA%\Programs\Enhanced YouTube Downloader`), else PATH (`EYD_TOOLS_DIR` overrides) |

## yt-dlp updates

- eyd uses the **newer** of its own yt-dlp (`~/.eyd/bin`) and the installed app's (the app keeps
  its copy up to date). Versions are cached in `~/.eyd/tool-versions.json`, so this costs nothing
  per run. `EYD_TOOLS_DIR` overrides the choice.
- `eyd update` runs `yt-dlp -U` on eyd's own copy and prints the old and new versions.
- When yt-dlp is more than 30 days old, `notes` says so.
- When a download fails the way an outdated yt-dlp does (YouTube changed something: nsig /
  signature / "Unable to extract" / 403 / format not available), eyd updates its copy **once**
  and tries again, and says so in `notes`. Sign-in errors never trigger this.

## Cache size

- After each `get`, if `~/.eyd/cache` is over its limit (default **10 GB**, `EYD_CACHE_MAX=5GB`,
  `0` = no limit), eyd deletes whole cached videos, longest unused first, and never the one the
  command just used. The result then has a `cacheCleanup` entry.
- Each use stamps `last-used.txt` in the video's cache folder.
- `eyd cache clean --older-than 30d` / `--max 5GB` / `--all` cleans by hand and prints what it
  removed. Only `~/.eyd/cache` is ever touched, never `_downloads/` (those results are yours).
  Deleting from the cache only means a re-download later.

## Sign-in

eyd uses the desktop app's sign-in settings (Settings > Advanced > Authentication: cookies.txt or
browser cookies). Override with `--browser firefox` or `--cookies FILE`, or `--no-cookies`. Only the
*kind* of sign-in is ever printed; cookie paths and contents never appear in output or logs.

## Rules

Only download what you asked for and respect the platform's terms (private research and
reference). Downloaded videos and frames are never committed or uploaded.

## Not built yet

- Scene-change frames (`frames=scenes`) and a HealthCheck case for eyd (next round).
- The automatic update-and-retry has not been seen on a real failure yet (it needs YouTube to break
  an older yt-dlp); the error patterns it reacts to are in `YtDlpTool.cs`.
- An MCP server / remote version for cloud sessions.

---
name: eyd
description: >-
  Shortcut "EYD:" runs this skill straight away. Enhanced YouTube Downloader (EYD): gets and cuts
  videos for analysis. Downloads a video or a segment (start/end), extracts keyframes, every frame
  or every Nth frame, builds contact sheets labelled with frame number and time, gets timestamped
  transcripts, and returns file paths plus fps (ffprobe), resolution, duration and source URL as
  JSON so frames can be counted. Use when the user pairs an action word (download, grab, get, pull,
  save, rip, fetch, clip, cut, extract) with a video, link or video name: "download this video
  <link>", "grab the clip of <topic> from <channel>", "get keyframes from <link>", "frames from
  0:10 to 0:20", "contact sheet of <link>". Also any message starting with "EYD:". Not for
  explaining what a video is about (that is the watch skill).
when_to_use: >-
  EYD gets and cuts the video (download, segments, frames, contact sheets, transcripts); the watch
  skill explains what is in it. If the user wants a summary or answers about a video's content,
  use watch; if they want the file, a clip, frames, a sheet or exact timings, use EYD.
argument-hint: "<link | video name | topic> [| res=1080 | fps=60 | start=1:20 | end=1:45 | frames=keyframes | sheet | out=<folder> | audio-only | subs]"
allowed-tools: Bash(~/.eyd/bin/eyd.exe *), Bash(~/.eyd/bin/eyd *)
---

# EYD: Enhanced YouTube Downloader

**Job split:** EYD downloads and cuts (files, segments, frames, contact sheets, transcripts, exact
timings). The `watch` skill explains what is in a video. Do not use EYD to summarise a video's
content, and do not use `watch` to fetch files or count frames.

Everything runs through the `eyd` command-line tool, which prints one JSON result on stdout:
`~/.eyd/bin/eyd.exe` (Windows; `~/.eyd/bin/eyd` elsewhere). Run it with the Bash tool exactly
like that. If it is missing, tell the user to run `tools/EydCli/install.ps1` from the Enhanced
YouTube Downloader repository, and stop.

## 1. Decide whether to ask first

- **Message starts with `EYD:`** → run straight away. No "run it?" question.
- **Trigger phrase** (an action word such as download, grab, get, pull, save, rip, fetch, clip,
  cut or extract, paired with a video, link or video name) → first restate in one or two lines
  what you will download and with which settings (link or search words, range, resolution, frames
  mode, sheet, output folder), then ask exactly:
  **"Do you want me to run the Enhanced YouTube Downloader (EYD) skill on this?"**
  Run only after the user says yes. If they change a setting, restate and ask again.

The full trigger list and every parameter: [references/triggers.md](references/triggers.md).

## 2. Parse the input

For `EYD: <input> | key=value | key=value`, the text before the first `|` is the input (a link, a
video name or a topic); each `|` part is a parameter. For trigger phrases, read the same
parameters from the user's words ("from 1:20 to 1:45" → start/end, "every 5th frame" →
frames=every:5, "in 1080p" → res=1080, "just the audio" → audio-only).

| Parameter | eyd argument | Notes |
|---|---|---|
| `res=1080` | `res=1080` | Best up to that height. Default 1080. `res=best` = no cap |
| `fps=60` | `fps=60` | Preferred frame rate |
| `start=1:20`, `end=1:45` | same | `80`, `1:20`, `1:02:03.5`, `1m20s`. Only that part is downloaded |
| `frames=keyframes` | same | Or `all` (every frame) or `every:N` (every Nth frame) |
| `sheet` / `contact sheet` | `sheet` | Contact sheet(s). Without frames=, picks ~30 evenly spaced frames |
| `audio-only` | `--audio-only` | MP3 |
| `subs` / `transcript` | `subs` (+ `lang=xx`) | Timestamped transcript .json + .txt |
| `out=<folder>` | `out=<folder>` | Default `./_downloads/eyd/<title>_<id>/` |
| `full` | `--full` | Download the whole video once (cached), then cut. Use when several ranges of one video are coming |

Commands:
- `eyd get <url> [params]`: download (or reuse the cache), cut, frames, sheet, transcript.
- `eyd info <url>`: title, duration, available heights, max fps, subtitles, size. No download.
  Use it first when the video is long or the user's ask is vague, to avoid big downloads.
- `eyd search "<words>" --limit 5`: top matches.
- `eyd transcript <url> [lang=en] [start=… end=…]`: transcript only (find "the part where…").
- `eyd frames <local file> [frames=… sheet start=… end=…]`: frames from a file already on disk.
- `eyd update`: update eyd's yt-dlp (`yt-dlp -U`). eyd always uses the newer of its own copy and
  the installed app's.
- `eyd doctor`: which tools it uses and how old yt-dlp is.
- `eyd cache`: what is cached, total against the limit. `eyd cache clean --older-than 30d` /
  `--max 5GB` / `--all` removes cached videos (only `~/.eyd/cache`, never `_downloads/`). Run
  `clean` only when the user asks.

## 3. Names and topics

If the input is not a link, `eyd get`/`info` returns `"status": "choose"` (exit code 3) with the
top results. Show them as a numbered list (title, channel, duration) and ask the user to pick one,
even under `EYD:`. Then run the same command with the chosen URL. Never guess between several.

For long videos and "the part where they talk about X": run `eyd transcript <url>`, read the
.txt it writes, find the moment, then `eyd get` with start/end around it.

## 4. Run and report

Run `~/.eyd/bin/eyd.exe get "<url>" <params>` from the project root (it writes to
`./_downloads/` there and adds `_downloads/` to .gitignore). Progress goes to stderr; parse the
JSON on stdout. Report as structured data, for example:

```
Source: <title> (<channel>), <url>
Clip: <file.path>  (<file.origin>)
Video: <media.resolution>, fps <media.fps> (<media.fpsRational>, avg <media.avgFps>), <media.durationText>, <media.frameCount> frames
Frames: <frames.count> (<frames.mode>) in <frames.dir>; list in <frames.framesJson>
Sheets: <frames.sheets[]>
Transcript: <transcript.txt> (<transcript.segments> lines)
```

- **fps comes from ffprobe** on the downloaded file. Frame `index` is the frame number in the clip
  (0-based); `sourceTime`/`sourceFrame` are positions in the original video. If `notes` says the
  frame rate is variable, count by index, not time × fps.
- Contact sheets: each tile shows `#index`, clip time `t`, source time `src` and source frame;
  keyframes are marked in yellow. To look at a sheet, Read the PNG.
- Show any `notes` (lower resolution or fps than asked) and errors in plain words. A sign-in error
  means: set up sign-in in the app (Settings > Advanced > Authentication) or pass `--browser
  firefox`. Never ask for passwords.
- Another skill can read `frames.json` (paths, index, time, fps) directly.
- If a download fails the way an outdated yt-dlp does, eyd updates yt-dlp once and retries by
  itself; `notes` says so. A note that yt-dlp is old means: suggest `eyd update`.
- `cacheCleanup` in the result means eyd trimmed the cache to its limit (default 10 GB, longest
  unused first, never the video just used). Mention it in one line.

## 5. First run in a project (per-project setup)

Keep track in `~/.eyd/projects.json` (`{"<absolute project path>": {"doc": "<path>"} | {"declined": true}}`).
Never store this inside the project.

The first time the skill runs in a project (path not in that file):
1. Look for the project's plugins/tools/docs folder in its own naming style (e.g. `Plugins/`,
   `plugins/`, `tools/`, `Tools/`, `.claude/`, `docs/tools/`).
2. Found → propose the folder and doc name (match the style, e.g. `tools/EYD.md` or
   `plugins/eyd-usage.md`) and ask before creating anything. Not found → ask:
   "Want me to set up `<path>` with a reference doc for EYD?"
3. On a yes, write the doc from [references/project-doc-template.md](references/project-doc-template.md)
   (fill in today's date and the output folder), add a one-line entry to that folder's index or
   README if one exists, and record `{"doc": ...}`. On a no, record `{"declined": true}` and never
   ask again in that project.
Do this after the user's download is done, not before it.

## Rules

- Only download what the user asked for. Respect the platform's terms; this is for private
  research and reference.
- Downloads stay in `_downloads/` (git-ignored) or the folder the user named. Never commit, upload
  or attach downloaded videos or frames.
- Never put passwords, cookies, tokens or keys in docs, logs, file names or replies. eyd reports
  only the kind of sign-in it used.
- The cache (`~/.eyd/cache`) makes a re-measure instant: run the same command again rather than
  re-downloading by other means.

## EYD: Enhanced YouTube Downloader (eyd command line)

Use the `eyd` command-line tool to download videos, cut clips, extract frames, make contact sheets and get
transcripts. It is installed at `~/.eyd/bin/eyd.exe` (Windows: `%USERPROFILE%\.eyd\bin\eyd.exe`). It prints
one JSON result on stdout (progress goes to stderr). EYD gets and cuts videos; it does not explain what a
video is about.

**When to use it:** the user pairs an action word (download, grab, get, pull, save, rip, fetch, clip, cut,
extract) with a video, link or video name, or starts a message with `EYD:`.

**Ask first:** for an action-word request, restate in one or two lines what you will download (link or search
words, range, resolution, frames, sheet, folder), then ask: "Do you want me to run the Enhanced YouTube
Downloader (EYD) skill on this?" Run only after a yes. A message starting with `EYD:` runs straight away.

**Shortcut syntax:** `EYD: <link | video name | topic> | res=1080 | fps=60 | start=1:20 | end=1:45 | frames=keyframes | sheet | out=<folder> | audio-only | subs`

**Commands**
- `eyd get "<url>" [res=1080] [fps=60] [start=1:20] [end=1:45] [frames=keyframes|all|every:N] [sheet] [--audio-only] [subs] [lang=en] [out=<folder>] [--full]`
- `eyd info "<url>"`: details only, no download. Use it first for long videos or vague requests.
- `eyd search "<words>" --limit 5`
- `eyd transcript "<url>" [lang=en] [start=…] [end=…]`: find "the part where…", then `get` with start/end.
- `eyd frames "<local video>" [frames=…] [sheet] [start=…] [end=…]`
- `eyd doctor`, `eyd update` (yt-dlp), `eyd cache`, `eyd cache clean --older-than 30d|--max 5GB|--all` (clean only when asked)

**Names and topics:** if the input is not a link, `get`/`info` returns `"status": "choose"` (exit code 3) with the
top results. Show them as a numbered list and let the user pick. Never guess.

**Report** from the JSON: source title and URL, `file.path`, `media.resolution`, `media.fps` (from ffprobe,
plus `fpsRational`), `media.durationText`, `media.frameCount`, the frames folder and `frames.json`, contact
sheets, transcript files, and any `notes`. Frame `index` is the frame number in the clip (from 0);
`sourceTime`/`sourceFrame` are positions in the original video.

**Rules**
- Download only what the user asked for; respect each site's terms (private research and reference).
- Results go to `./_downloads/` (eyd adds it to `.gitignore`). Never commit, upload or attach downloaded videos or frames.
- Never put passwords, cookies, tokens or keys in commands you show, docs, logs or file names. For sign-in errors,
  tell the user to set up sign-in in the Enhanced YouTube Downloader app (Settings › Advanced › Authentication) or use `--browser firefox`.
- If `eyd` is missing, tell the user to follow https://github.com/JrLordMoose/EnhancedYoutubeDownloader/blob/main/guides/eyd-install.md and stop.

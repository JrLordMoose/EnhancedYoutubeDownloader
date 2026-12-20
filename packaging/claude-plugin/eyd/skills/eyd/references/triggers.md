# EYD triggers and parameters

## Two ways in

| You type | What happens |
|---|---|
| A **trigger phrase**: an action word + a video, link or name | Claude restates what it will download and with which settings, then asks **"Do you want me to run the Enhanced YouTube Downloader (EYD) skill on this?"** It runs only after you say yes. |
| A message starting with **`EYD:`** | Runs straight away, no question. Text after the colon is the input; `\|` separates parameters. |

## Action words

download, grab, get, pull, save, rip, fetch, clip, cut, extract, snip, trim (and close variants),
paired with a video, a link, a video name, a channel or a topic.

Examples:
- "download this video https://youtu.be/…"
- "grab the clip of the dunk from the NBA channel"
- "get keyframes from https://www.youtube.com/watch?v=…"
- "pull frames 0:10 to 0:20 from <link>, every 2nd frame"
- "save just the audio of <link>"
- "clip 1:20–1:45 of <link> in 1080p 60fps"
- "make a contact sheet of <link> from 2:00 to 2:10"
- "get the transcript of <link>" / "fetch the subtitles"

Not EYD: "what is this video about", "summarise <link>", "what does she say at 3:00" → the `watch` skill.
EYD downloads and cuts; watch explains.

## The EYD: shortcut

```
EYD: <link | video name | topic> | res=1080 | fps=60 | start=1:20 | end=1:45 | frames=keyframes | sheet | out=<folder> | audio-only | subs
```

| Parameter | Values | Default |
|---|---|---|
| `res` | `360` … `2160`, or `best` | best up to 1080 |
| `fps` | `24`, `30`, `60` … | highest available |
| `start`, `end` | `80`, `1:20`, `1:02:03.5`, `1m20s` | whole video |
| `frames` | `keyframes`, `all` (every frame), `every:N` | none |
| `sheet` | (flag) contact sheet(s), each tile labelled `#frame  t clip-time  src source-time fN` | off |
| `audio-only` | (flag) MP3 | off |
| `subs` | (flag) timestamped transcript; `lang=xx` for another language | off |
| `out` | a folder | `./_downloads/eyd/<title>_<id>/` |
| `full` | (flag) download the whole video once, then cut ranges from the cache | off |
| `cols`, `tile`, `per-sheet` | sheet layout | 5, 384 px, 30 |
| `max-frames` | safety limit | 1000 |

A name or topic that matches several videos lists the top results and asks you to pick, even with `EYD:`.

## Examples

```
EYD: https://www.youtube.com/watch?v=aqz-KE-bpKQ | start=0:10 | end=0:20 | frames=keyframes | sheet
EYD: big buck bunny | res=720 | start=1:00 | end=1:05 | frames=every:10 | sheet
EYD: <link> | audio-only
EYD: <link> | subs
```

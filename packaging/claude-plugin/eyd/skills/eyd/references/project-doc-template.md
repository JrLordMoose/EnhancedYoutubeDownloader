# EYD (Enhanced YouTube Downloader) in this project

Added: {{DATE}}

## What it does

EYD gets and cuts videos for analysis: it downloads a video or only a segment, extracts keyframes,
every frame or every Nth frame, builds contact sheets labelled with frame number and time, and gets
timestamped transcripts. It returns file paths plus fps (measured with ffprobe), resolution,
duration and the source URL. The `watch` skill is for explaining what is in a video; EYD is for
files, clips, frames and exact timings.

## How to use it

- **Ask in words** with an action word and a video: "download this video <link>", "grab the clip
  of <topic> from <channel>", "get keyframes from <link>". Claude restates the settings and asks
  "Do you want me to run the Enhanced YouTube Downloader (EYD) skill on this?" before running.
- **Shortcut:** start the message with `EYD:` to run straight away:

  ```
  EYD: <link | video name | topic> | res=1080 | fps=60 | start=1:20 | end=1:45 | frames=keyframes | sheet | out=<folder> | audio-only | subs
  ```

| Parameter | Meaning |
|---|---|
| `res=1080` / `fps=60` | Best up to that height / preferred frame rate |
| `start=1:20` / `end=1:45` | Only that part is downloaded |
| `frames=keyframes` / `all` / `every:N` | Frames to extract |
| `sheet` | Contact sheet(s): each tile shows frame number, clip time and source time |
| `audio-only` | MP3 only |
| `subs` | Timestamped transcript (.json + .txt) |
| `out=<folder>` | Output folder |

Trigger words: download, grab, get, pull, save, rip, fetch, clip, cut, extract.

## Examples

```
EYD: https://www.youtube.com/watch?v=<id> | start=0:10 | end=0:20 | frames=keyframes | sheet
EYD: <video name> | res=720 | frames=every:5 | sheet
EYD: <link> | subs
```

## Where outputs go

`{{OUTPUT}}` (default `_downloads/eyd/<title>_<id>/`), which is git-ignored. Downloaded videos
and frames are never committed. A shared cache in `~/.eyd/cache` makes repeat runs instant.

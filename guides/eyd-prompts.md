# Tutorial 4: eyd prompt library (copy and paste)

**[← All guides](README.md)** · [Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#developers) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

**eyd tutorials:** [1. Install](eyd-install.md) · [2. Add to Claude Code](claude-code.md) · [3. Add to other AI agents](ai-agents.md) · **4. Prompt library**

Ready-made requests for Claude Code or any agent set up with eyd ([Tutorial 2](claude-code.md),
[Tutorial 3](ai-agents.md)). Each one is in a code block (use the copy button) with a plain text version
underneath. Replace `<link>` with a video link and change the times and settings to suit.

- Prompts **starting with `EYD:`** run straight away.
- **Everyday wording** ("download…", "get…") makes the agent show its plan and ask first.

## Contents
1. [Download a video or a clip](#download-a-video-or-a-clip)
2. [Frames and contact sheets](#frames-and-contact-sheets)
3. [Transcripts and finding a moment](#transcripts-and-finding-a-moment)
4. [Find a video by name](#find-a-video-by-name)
5. [Several clips from one video](#several-clips-from-one-video)
6. [Counting frames and timing](#counting-frames-and-timing)
7. [Maintenance](#maintenance)
8. [Write your own](#write-your-own)

## Download a video or a clip

```text
EYD: <link>
```
```text
EYD: <link> | start=1:20 | end=1:45
```
```text
EYD: <link> | res=720 | audio-only
```
```text
download the part of <link> from 2:05 to 2:30 in 1080p at 60 fps
```

<details>
<summary>Plain text versions</summary>

EYD: &lt;link&gt;

EYD: &lt;link&gt; | start=1:20 | end=1:45

EYD: &lt;link&gt; | res=720 | audio-only

download the part of &lt;link&gt; from 2:05 to 2:30 in 1080p at 60 fps

</details>

Only the part between `start` and `end` is downloaded. `res` is a maximum (default 1080); `res=best`
removes the cap.

## Frames and contact sheets

```text
EYD: <link> | start=0:10 | end=0:20 | frames=keyframes | sheet
```
```text
EYD: <link> | start=1:00 | end=1:05 | frames=all
```
```text
make a contact sheet of <link> from 2:00 to 2:10 with every 5th frame
```
```text
EYD: <link> | sheet
```

<details>
<summary>Plain text versions</summary>

EYD: &lt;link&gt; | start=0:10 | end=0:20 | frames=keyframes | sheet

EYD: &lt;link&gt; | start=1:00 | end=1:05 | frames=all

make a contact sheet of &lt;link&gt; from 2:00 to 2:10 with every 5th frame

EYD: &lt;link&gt; | sheet

</details>

- `keyframes`: only the keyframes (fast, few images).
- `all`: every frame. Keep the range short: eyd stops above 1,000 frames before downloading.
- `every:N`: every Nth frame.
- `sheet` alone: about 30 evenly spaced frames across the clip, on one sheet.

## Transcripts and finding a moment

```text
EYD: <link> | subs
```
```text
get the transcript of <link> in Spanish
```
```text
find the part of <link> where they talk about the budget and download 20 seconds around it with keyframes
```

<details>
<summary>Plain text versions</summary>

EYD: &lt;link&gt; | subs

get the transcript of &lt;link&gt; in Spanish

find the part of &lt;link&gt; where they talk about the budget and download 20 seconds around it with keyframes

</details>

Transcripts come as `.txt` (`[m:ss.fff] text`) and `.json`. The agent reads the transcript first and
then downloads only the part it needs.

## Find a video by name

```text
EYD: big buck bunny trailer | start=0:00 | end=0:15 | sheet
```
```text
grab the clip of the final goal from the latest highlights on <channel name>
```

<details>
<summary>Plain text versions</summary>

EYD: big buck bunny trailer | start=0:00 | end=0:15 | sheet

grab the clip of the final goal from the latest highlights on &lt;channel name&gt;

</details>

When a name matches several videos, the agent shows a numbered list (title, channel, length) and waits
for you to pick one, even with `EYD:`.

## Several clips from one video

```text
EYD: <link> | full | start=0:30 | end=0:40 | frames=keyframes | sheet
```

Then, for each next range:

```text
EYD: <link> | full | start=5:00 | end=5:20 | frames=keyframes | sheet
```

<details>
<summary>Plain text versions</summary>

EYD: &lt;link&gt; | full | start=0:30 | end=0:40 | frames=keyframes | sheet

EYD: &lt;link&gt; | full | start=5:00 | end=5:20 | frames=keyframes | sheet

</details>

`full` downloads the whole video once into the cache; every later range is cut from it in about a second.

## Counting frames and timing

```text
EYD: <link> | start=0:10 | end=0:20 | frames=all | sheet
Then tell me the fps from ffprobe and how many frames pass between the first and second keyframe.
```
```text
get <link> from 1:00 to 1:10 and tell me its real frame rate, resolution, duration and frame count. No frames needed.
```

<details>
<summary>Plain text versions</summary>

EYD: &lt;link&gt; | start=0:10 | end=0:20 | frames=all | sheet. Then tell me the fps from ffprobe and how many frames pass between the first and second keyframe.

get &lt;link&gt; from 1:00 to 1:10 and tell me its real frame rate, resolution, duration and frame count. No frames needed.

</details>

Every frame has its number in the clip (`index`), its time, and its position in the original video
(`sourceTime`, `sourceFrame`), in `frames.json` and on the contact sheet tiles.

## Maintenance

```text
run eyd doctor and tell me if anything needs fixing
```
```text
update EYD's yt-dlp
```
```text
show the EYD cache size, then clean videos I haven't used in 30 days
```

<details>
<summary>Plain text versions</summary>

run eyd doctor and tell me if anything needs fixing

update EYD's yt-dlp

show the EYD cache size, then clean videos I haven't used in 30 days

</details>

## Write your own

```text
EYD: <link | video name | topic> | res=<max height> | fps=<fps> | start=<m:ss> | end=<m:ss> | frames=<keyframes|all|every:N> | sheet | subs | audio-only | out=<folder>
```

Leave out anything you don't need. Times can be `80`, `1:20`, `1:02:03.5` or `1m20s`. Full parameter
list: [Tutorial 2 › The EYD: shortcut](claude-code.md#the-eyd-shortcut) · all commands:
[command reference](../tools/EydCli/README.md).

EYD gets and cuts videos. To ask what happens in a video, use a video-watching skill (such as `watch`)
or upload the contact sheet and transcript to a chat app.

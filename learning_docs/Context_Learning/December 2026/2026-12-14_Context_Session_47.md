# Learning Session: yt-dlp Silent Failures (Progress, Subtitles) and Repo Hygiene Traps

**Date**: 2026-12-14
**Category**: api (yt-dlp), build, process
**Severity**: Critical
**Auto-Triggered**: Yes – several bugs that had been silent for many releases, plus three self-inflicted mistakes

## 📝 Summary
The app had never shown real download progress, because YoutubeDLSharp always passes `--print`, which makes current yt-dlp quiet.
Subtitles failed silently whenever YouTube answered with HTTP 429, because `-i` turns that into a warning.
While fixing these and releasing v0.5.3, I also made three repo mistakes:
- Python edits converted CRLF files to LF.
- `git add` aborted on the ignored `scripts/` folder.
- I checked the ZIP size while it was still being written.

## 💡 Lesson
1. **`--print` implies `--quiet` in yt-dlp.** YoutubeDLSharp 1.1.2 always adds `--print "after_move:outfile: %(filepath)s"`, so its progress callback only ever got PreProcessing/Success. Fix: `AddCustomOption("--no-quiet", true)` and `("--newline", true)`, **for the download only**. The metadata fetch parses JSON, so don't add them there.
2. **YoutubeDLSharp passes `-i`, `--no-part` and `-o` itself.** Custom options are appended last, so `--part` overrides `--no-part`. `OverwriteFiles=true` maps to `--force-overwrites`, which includes `--no-continue` and kills resume. Use `OverwriteFiles=false` (`-w`) plus a work folder instead.
3. **A subtitle 429 is only a WARNING under `-i`.** The video completes with no `.srt` and nothing in the UI. Check for the subtitle file after the download, retry with `--skip-download`, and say so on the card. A CLI test **without** `-i` fails hard, which misled me into thinking the app failed too.
4. **Progress reports carry junk.** The "Destination:" and "100% of X" lines come through as `Downloading 0%` with no size. Ignore `Progress<=0 && TotalDownloadSize==""`, or the bar resets to 0 at the end.
5. **`YoutubeDL` defaults to 4 processes.** Pass the real maximum (`new YoutubeDL(10)`), or extra parallel slots silently queue.
6. **`--sub-langs` matching ignores case**, so `en-[A-Z].*` also matched the auto-translation `en-de`. Use explicit lists (`BuildSubLangs`).
7. **WebM can only embed WebVTT**, so use `vtt` for embedded WebM and `srt` everywhere else.
8. **Embedded MP4 subtitles (`mov_text`) show in VLC, not in the built-in Windows player.** This is an open issue, documented in SUBTITLES_GUIDE.md.

## ✅ Correction (The Rule)
- **Always** run the bundled `yt-dlp.exe` with the exact arguments YoutubeDLSharp builds before trusting a CLI repro, **including `-i`**. Record the arguments with a fake exe probe.
- **Never** assume a progress UI works because a bar moves: log the raw `DownloadProgress.State/Progress` sequence.
- **Always** preserve each file's line endings in scripted edits. Read and write bytes, and match HEAD (`eolfix.py` pattern: CRLF if HEAD is CRLF). `git diff --stat` showing thousands of changed lines means the line endings changed.
- **`scripts/` is in .gitignore.** New scripts need `git add -f scripts/x`, and one ignored path makes the whole `git add` fail, so **check `git log -1` after committing**.
- **Never** read a release file's size while `build-installer.ps1` is still running. Wait for the task to finish; `prepare-release.py notes` reports the real size.
- `prepare-release.py bump` still rewrites "since/from v0.5.x" platform text (it happened again). After every bump, grep the diff for lines that aren't download links.
- **CRITICAL REMINDER**: unit tests write fake rows into the real `%AppData%\EnhancedYoutubeDownloader\download_state.db` (open bug). Don't read that DB as evidence of what the user downloaded.

## 🔍 Context
- **File**: `src/Core/Services/YtDlpDownloadService.cs` (download options, progress handler, work folder, `RetrySubtitlesAsync`, `BuildSubLangs`)
- **Error Message**: `WARNING: Unable to download video subtitles for 'en': HTTP Error 429: Too Many Requests` / `WARNING: Only WebVTT subtitles can be embedded in webm files`
- **Solution**: work folder `.eyd-partial/<guid8>` + `PromoteWorkFiles`; `--part --no-quiet --newline`; `InlineProgress<T>`; subtitle retry + AI fallback for MP3
- **Related Files**: `src/Core/Utils/InlineProgress.cs`, `SubtitleBurnInService.cs`, `SUBTITLES_GUIDE.md`, `scripts/dev-build.ps1`

## 🔗 Related Learnings
- [yt-dlp Requires a Bundled JavaScript Runtime](../August%202026/2026-08-22_Context_Session_37.md): same rule, run the real exe first
- [Native Windows Notifications Change the Build Target](2026-12-01_Context_Session_40b.md): Git Bash `sed -i` strips CRLF (same family as the line-ending lesson)
- [Cloud Scheduled Tasks](2026-12-12_Context_Session_46.md): the "starting with" version rewrite

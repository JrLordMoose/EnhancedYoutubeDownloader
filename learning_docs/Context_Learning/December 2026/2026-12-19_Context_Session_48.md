# Learning Session: Building eyd: yt-dlp Format Sort, Frame Budgets, Plugin Install Paths

**Date**: 2026-12-19
**Category**: api (yt-dlp, SkiaSharp), build, process
**Severity**: Medium
**Auto-Triggered**: Yes – several wrong first attempts while building the eyd command line and plugin

## 📝 Summary
Building `tools/EydCli` and the Claude Code plugin hit a format-sort surprise, an expensive failure order, a .NET library API mismatch, an install-path rejection and a file-name clash with CLAUDE.md.

## 💡 Lesson
1. **`-S` order is priority order.** `-S vcodec:h264,res` prefers any h264 (even 360p) over higher resolution. Put `res[:N]` and `fps[:N]` first, codecs after.
2. **Check cost before downloading.** `frames=all` on a long video downloaded 4K, then failed on the frame limit. Validate frame budget from `info` (duration × fps) first.
3. **SkiaSharp 2.88** has no `SKSamplingOptions` and `SKFont.MeasureText(string)` doesn't resolve: use `bitmap.Resize(info, SKFilterQuality.High)` and `new SKPaint(font).MeasureText`.
4. **Frame numbers without decoding**: ffprobe `-show_entries packet=pts_time,flags` gives every frame's time and keyframe flag fast; match ffmpeg `showinfo` `pts_time` to the nearest packet for the index.
5. **`claude plugin marketplace add` rejects absolute Windows paths.** Push-Location to the repo and pass `./packaging/claude-plugin`.
6. **PowerShell 5.1 + native stderr** throws under `$ErrorActionPreference = "Stop"`: set `Continue` around native CLIs.
7. **CSharpier formats .csproj files** in this repo; editing one by hand fails the build until it's reformatted.
8. **Never name a file `claude.md`** on Windows: case-insensitive, it loads as CLAUDE.md instructions.

## ✅ Correction (The Rule)
- **Always** put resolution/fps before codec preferences in yt-dlp `-S`.
- **Always** reject impossible or huge requests before any download.
- **Always** pass relative paths to `claude plugin marketplace add` on Windows.
- **Never** name docs `claude.md` / `CLAUDE.md` outside instruction files (`guides/claude-code.md` instead).
- **Always** escape `<placeholders>` in Notion markdown (`\<link>`) or they're parsed as tags.

## 🔍 Context
- **File**: `tools/EydCli/YtDlp.cs`, `Program.cs` (`CheckFrameBudget`), `ContactSheet.cs`, `install.ps1`
- **Error Message**: `Invalid marketplace source format` / `error CS0246: SKSamplingOptions` / `Was not formatted`
- **Related Files**: `packaging/claude-plugin/**`, `guides/claude-code.md`

## 🔗 Related Learnings
- [yt-dlp Silent Failures](2026-12-14_Context_Session_47.md): run the real exe with the real arguments
- [yt-dlp Requires a Bundled JavaScript Runtime](../August%202026/2026-08-22_Context_Session_37.md): eyd passes `--js-runtimes quickjs:<qjs>`

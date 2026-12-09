# Learning Session: GitHub Actions for the 3-OS Build and Release

**Date**: 2026-12-08
**Category**: build
**Severity**: High
**Auto-Triggered**: Yes – four CI/release workflow failures in a row, each found only on GitHub's machines

## 📝 Summary
The first CI run of the Windows/Linux/macOS matrix and the first run of "Build Linux & macOS" (v0.5.0) failed for reasons that never show locally: a download step that is skipped on a dev PC, file modes lost on Windows, a retired runner image and a PowerShell `switch` that matched twice.

## 💡 Lesson
Anything that only runs on a clean machine (tool downloads, packaging scripts) must be tested on a clean machine before release: an empty folder locally, or the workflow itself before the release day.

## ✅ Correction (The Rule)
- Always end wildcard `switch` cases in PowerShell with `; break`: PowerShell runs EVERY matching case (`osx-arm64` also matched `osx-*` and produced a URL with two file names).
- Never use `Expand-Archive` in scripts that MSBuild runs via `powershell` on GitHub Actions: Windows PowerShell inherits PowerShell 7's module path and fails with "Cannot find an overload for ExtractToDirectory". Use `[System.IO.Compression.ZipFile]::ExtractToDirectory(zip, dest)` (2 args, delete dest first).
- Commit shell scripts from Windows with `git update-index --chmod=+x <file>` AND call them with `bash <script>` in workflows (exit code 126 = not executable).
- Use `-latest` runner labels (`macos-latest`); fixed images like `macos-14` get retired ("The configuration 'macos-14-arm64-us-default' is not supported", job cancelled with no steps).
- Test download scripts in an empty folder (`-OutputPath <scratch>`): locally the MSBuild targets are skipped because ffmpeg/qjs already exist.
- Tests that depend on the OS path format must use a sample path that actually contains what they assert (the Unix kitchen-sink path had no colon).

## 🔍 Context
- **Files**: `src/Desktop/Download-FFmpeg.ps1`, `src/Desktop/Download-JsRuntime.ps1`, `.github/workflows/release-unix.yml`, `packaging/*/*.sh`, `src/Tests/Core/Services/SubtitleBurnInServiceTests.cs`
- **Error Messages**: `Cannot find an overload for "ExtractToDirectory"`; `Process completed with exit code 126`; `The configuration 'macos-14-arm64-us-default' is not supported`; `Invoke-WebRequest ... qjs-darwin-arm64 qjs-darwin-x86_64`
- **Solution**: commits 80576d5, the release-unix fixes and the JsRuntime `break` fix; green runs: CI 48225528337, Build Linux & macOS 48228507161
- **Related Files**: `.github/workflows/ci.yml`

## 🔗 Related Learnings
- [Cross-Platform Builds (Linux/macOS) and WSL Testing](2026-12-08_Context_Session_43.md)

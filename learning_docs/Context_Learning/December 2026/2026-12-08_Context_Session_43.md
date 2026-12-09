# Learning Session: Cross-Platform Builds (Linux/macOS) and WSL Testing

**Date**: 2026-12-08
**Category**: build
**Severity**: Critical
**Auto-Triggered**: Yes – several build/runtime errors hit and resolved while porting to Linux

## 📝 Summary
Making the desktop app build and run on Linux/macOS hit five non-obvious problems: committed Windows
tools hid the Unix downloads, the legacy-settings migration copied the ELF executable as JSON,
Avalonia needs libICE/libSM, Git Bash's tar can't read `C:` paths, and ffprobe silently started
shipping (+110 MB).

## 💡 Lesson
A Windows-only codebase carries Windows assumptions in places that never look platform-specific:
file names without extensions, "legacy" file names, MSBuild `Exists()` checks, shell tools.

## ✅ Correction (The Rule)
- **Always** name tools with `$(ToolExt)` in the csproj and `ToolPaths` in C# (`.exe` only on Windows). `yt-dlp.exe`/`qjs.exe` are committed in git, so a condition like `!Exists('yt-dlp.exe') AND !Exists('yt-dlp')` skips the Linux download.
- **Never** migrate a legacy settings file without checking it's JSON: on Linux/macOS the legacy name (`EnhancedYoutubeDownloader`) IS the executable. `LooksLikeJson` + move bad files to `.invalid`.
- **Always** bundle `libICE.so.6` + `libSM.so.6` in the Linux package (WSL and minimal installs lack them; the app crashes at start).
- **Use** `System32/tar.exe` (forward slash) on a Windows host in PowerShell scripts; Git Bash GNU tar treats `C:` as a remote host. Guard `chmod` with `$IsLinux -or $IsMacOS`.
- **Check the publish folder size after build changes**: ffprobe was never bundled (v0.4.17 had none); a generic tool item added it (+110 MB/OS). It stays unbundled; burn-in progress degrades gracefully.
- **Never upload a `.zip` for Linux/macOS** to a release: Onova on Windows installs any `EnhancedYoutubeDownloader-*.zip`.
- **CRITICAL REMINDER**: test builds of the Windows installer use version **99.0.0** and `release/` is deleted afterwards; never build with the published version number (it overwrites local release files and edits setup.iss).

## 🔍 Context
- **Files**: `src/Desktop/EnhancedYoutubeDownloader.csproj`, `src/Desktop/Services/SettingsService.cs`, `src/Desktop/Download-*.ps1`, `packaging/linux/build-appimage.sh`, `packaging/macos/build-dmg.sh`, `src/Core/Utils/ToolPaths.cs`
- **Error Messages**: `'0x7F' is an invalid start of a value` (settings.json was the ELF binary); `libICE.so.6: cannot open shared object file`; `tar: Cannot connect to C: resolve failed`
- **Solution**: see rules above

### WSL / WSLg testing gotchas
- `wsl.exe -- bash -c '... $var ...'` from Git Bash loses `$var`: write a script file (strip CRLF) and run it with `MSYS_NO_PATHCONV=1 wsl.exe -d Ubuntu -- bash /mnt/c/.../x.sh`.
- `pkill -f Name` inside `bash -c "...Name..."` kills its own shell: use `pkill -f "[N]ame"`.
- WSLg windows (msrdc.exe) often take the first click only to focus: click again; keys need a click first.
- A WSL app dies when the `wsl.exe` call that started it returns: run it as a background task with `timeout`.
- No FUSE in WSL: run AppImages with `APPIMAGE_EXTRACT_AND_RUN=1`. No .NET in WSL: publish on Windows (`-r linux-x64`), copy to `~` (not /mnt/c, exec bits).

## 🔗 Related Learnings
- [Native Windows Notifications Change the Build Target](2026-12-01_Context_Session_40b.md) (TFM is now conditional: Windows only)
- [Latent Runtime Crashes + Test-Update Safety](../November%202026/2026-11-25_Context_Session_39c.md) (99.0.0 rule)

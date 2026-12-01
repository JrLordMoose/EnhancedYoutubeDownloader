# Learning Session: Native Windows Notifications Change the Build Target

**Date**: 2026-12-01
**Category**: build
**Severity**: Critical
**Auto-Triggered**: Yes – package compatibility check before coding

## 📝 Summary
Adding Windows notifications required a Windows-specific target framework, which moved the publish
folder. `build-installer.ps1` and `setup.iss` hard-code that folder, so a missed update would have
packaged an old or empty build into the installer and the auto-update ZIP.

## 💡 Lesson
`DesktopNotifications.Avalonia` 1.3.1 targets **Avalonia 0.10** (our app is 11.3). The maintained build
is **`DesktopNotificationsNet8.Avalonia` 1.3.3** (same author, pr8x). It, and every other way to show
Windows toasts from .NET, needs `net*-windows10.0.17763.0`.

## ✅ Correction (The Rule)
- Desktop project targets **`net9.0-windows10.0.17763.0`** (Core/Shared/Tests stay `net9.0`).
- Publish folder is now `src\Desktop\bin\Release\net9.0-windows10.0.17763.0\win-x64\publish`. It's
  referenced in `build-installer.ps1` (`$PublishDir`) and `setup.iss` (`[Files] Source`). **Always
  update both if the TFM changes**, then confirm the built DLL's FileVersion and that the ZIP contains
  `DesktopNotifications.Windows.dll`.
- `WindowsApplicationContext.FromCurrentProcess(name, aumid)` **writes a Start-menu shortcut named
  `name`**. Installed builds pass `Enhanced YouTube Downloader\Enhanced YouTube Downloader` (re-saves the
  installer's own shortcut with our AUMID); dev builds (exe under `\bin\`) pass a "(Dev)" name so they
  never repoint the real shortcut. Create the manager lazily (`SystemNotificationService`).
- macOS/Linux builds no longer compile from source with this TFM (they were already experimental).
- **CRITICAL REMINDER**: the dev build shares `%AppData%\EnhancedYoutubeDownloader\settings.json` with
  the installed app. Prompts answered in a dev build change the user's real settings.

## 🔍 Context
- **Files**: `src/Desktop/EnhancedYoutubeDownloader.csproj`, `src/Desktop/Services/SystemNotificationService.cs`,
  `build-installer.ps1`, `setup.iss`
- **Reading package APIs**: Windows PowerShell 5 can't load .NET 8 assemblies; read the source with
  `gh api repos/<owner>/<repo>/contents/<path> --jq .content | base64 -d`.

## 🔁 Also learned (process, Medium)
- **Git Bash `sed -i` converts CRLF files to LF** and inline `python - <<'PY'` heredocs break on
  apostrophes/backslashes through the Bash tool. Write edit scripts to the scratchpad and run them;
  re-normalize to CRLF (`git ls-files --eol` shows `i/crlf`) before committing.
- `gh` default account is ThiinkMG (no push rights): `gh auth switch -u JrLordMoose` → push/release →
  switch back.
- AI subtitle model is `ggml-base.bin` = **147,951,465 bytes (~141 MB)**, not 74 MB.

## 🔗 Related Learnings
- [yt-dlp Requires a Bundled JavaScript Runtime](../August%202026/2026-08-22_Context_Session_37.md) (repo is CRLF; CSharpier)
- [Auto-Update Must Prompt, Show Progress and Exit in 15s](../November%202026/2026-11-25_Context_Session_39b.md)

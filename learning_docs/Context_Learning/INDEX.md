# Context Learning Index

**Last Updated**: 2026-12-19 · **Total**: 17 · **Critical**: 7

---

## 🔴 Critical Learnings (Always Apply)

| Date | Title | Category | Key Takeaway |
|---|---|---|---|
| 2026-12-14 | [yt-dlp Silent Failures (Progress, Subtitles) and Repo Hygiene Traps](December%202026/2026-12-14_Context_Session_47.md) | api/build/process | `--print` makes yt-dlp quiet (add `--no-quiet --newline`); subtitle 429 is only a warning under `-i` (check, retry, tell the user); keep CRLF in scripted edits; `scripts/` needs `git add -f`; never read release sizes mid-build; tests write the real download_state.db. |
| 2026-12-08 | [Cross-Platform Builds (Linux/macOS) and WSL Testing](December%202026/2026-12-08_Context_Session_43.md) | build | Tool names via `$(ToolExt)`/`ToolPaths` (yt-dlp.exe is in git); never migrate a non-JSON legacy settings file; bundle libICE/libSM; no Unix .zip on releases; installer test builds = 99.0.0 only. |
| 2026-12-01 | [Native Windows Notifications Change the Build Target](December%202026/2026-12-01_Context_Session_40b.md) | build | Desktop TFM is `net9.0-windows10.0.17763.0` on Windows (`net9.0` on Linux/macOS since Session 43); publish path lives in build-installer.ps1 + setup.iss. Use DesktopNotificationsNet8 (Avalonia 11). Dev builds use a "(Dev)" shortcut and share the real settings file. |
| 2026-11-25 | [Latent Runtime Crashes + Test-Update Safety](November%202026/2026-11-25_Context_Session_39c.md) | ui/process | Fixing UI that never rendered exposed a MultiBinding+IValueConverter crash. Render every variant before release. Pseudo updates: local only, version 99.0.0, clean Onova cache, never a GitHub release. |
| 2026-11-25 | [Auto-Update Must Prompt, Show Progress and Exit in 15s](November%202026/2026-11-25_Context_Session_39b.md) | build/ui | Onova LaunchUpdater waits ~15s for the app to exit, then installs nothing. Use UpdateCoordinator; test vN→vN+1 locally with EYD_UPDATE_SOURCE before every release. |
| 2026-11-25 | [Sign-in Walls, Settings Load Order, One Dialog at a Time](November%202026/2026-11-25_Context_Session_39.md) | auth/config/ui | YouTube bot check needs cookies.txt (Chromium cookies unreadable on Windows). Load settings before services read them. Never nest DialogManager dialogs. Marshal DownloadStatusChanged to the UI thread. |
| 2026-09-02 | [Visible Dialog, Broken Data Handoff](September%202026/2026-09-02_Context_Session_38.md) | ui | Test the full state transition, not merely whether a dialog opens. Wire required data, commands, selected subset, and downstream settings. |
| 2026-08-22 | [yt-dlp Requires a Bundled JavaScript Runtime](August%202026/2026-08-22_Context_Session_37.md) | build | A yt-dlp `403` is a **missing JS runtime** until proven otherwise. Run the bundled `yt-dlp.exe` manually and read stderr before touching C# code. Ship QuickJS alongside it. |

---

## 📅 Recent (Last 7 Days)

| Date | Title | Category | Key Takeaway |
|---|---|---|---|
| 2026-12-20 | [Free Hosts, YouTube 429s, Throwaway Cookies and Chained Git Commands](December%202026/2026-12-20_Context_Session_49.md) | deploy/api/process | Shared free-host IPs get YouTube 429s; Render public-URL Blueprints need Manual sync; export cookies from a window with only the throwaway; `git add` on an ignored path breaks `&&` chains (push as the wrong account). |
| 2026-12-19 | [Building eyd: yt-dlp Format Sort, Frame Budgets, Plugin Install Paths](December%202026/2026-12-19_Context_Session_48.md) | api/build/process | `-S` res/fps before codec; check frame budget before downloading; SkiaSharp 2.88 API; relative path for `claude plugin marketplace add`; never name a file claude.md on Windows. |
| 2026-12-14 | [yt-dlp Silent Failures (Progress, Subtitles) and Repo Hygiene Traps](December%202026/2026-12-14_Context_Session_47.md) | api/build/process | See Critical. Embedded MP4 subtitles show in VLC, not the built-in Windows player (open). |
| 2026-12-12 | [Cloud Scheduled Tasks: connectors, public repo, state](December%202026/2026-12-12_Context_Session_46.md) | process | Name connectors explicitly; IDs in prompts not the public repo; state in ledger State tab; yt-dlp.exe is in git. Addendum: release helper must write the blog post; never name the current version as a "starting with" version. |
| 2026-12-11 | [Web App Failures Are Server-Side Blocks](December%202026/2026-12-11_Context_Session_45.md) | api | Read `fly logs` and test the URL from the server (`fly ssh console`); TikTok sensitive posts need a signed-in adult; never route via ssstik/app API or accept cookies on the web; null vcodec = video. |
| 2026-12-10 | [Responsive Checks Must Look Past overflow: clip](December%202026/2026-12-10_Context_Session_44.md) | ui | `section { overflow-x: clip }` hides cut-off content from scrollWidth checks. Run the element/clip-parent check at 320–1440 px on every docs page; `min-width: 0` on flex children; buttons must be able to wrap. |
| 2026-12-08 | [Cross-Platform Builds (Linux/macOS) and WSL Testing](December%202026/2026-12-08_Context_Session_43.md) | build | Tool names via `$(ToolExt)`/`ToolPaths` (yt-dlp.exe is in git); never migrate a non-JSON legacy settings file; bundle libICE/libSM; no Unix .zip on releases; installer test builds = 99.0.0 only. |
| 2026-12-08 | [GitHub Actions for the 3-OS Build and Release](December%202026/2026-12-08_Context_Session_43b.md) | build | PowerShell `switch` needs `; break`; no `Expand-Archive` under Actions (use ZipFile); `chmod +x` via git + `bash` in workflows; `macos-latest` not `macos-14`; test download scripts in an empty folder. |
| 2026-12-01 | [Gmail Connector Rewrites Email HTML; Redact Public Screenshots](December%202026/2026-12-01_Context_Session_42.md) | api/process | Use background-color + bgcolor (never `background:`); images only as inline cid attachments from the repo; verify the draft + send a [Preview]. Redact usernames/faces/bookmarks in screenshots. |
| 2026-12-01 | [Installer and Update Testing Gotchas](December%202026/2026-12-01_Context_Session_41.md) | build | Position Inno controls in CurPageChanged; chain Inno radio OnClick handlers; uninstall.exe relaunches from %TEMP%; test env vars leak into child processes (Explorer). |
| 2026-12-01 | [How Windows Connects a Desktop App to Notifications](December%202026/2026-12-01_Context_Session_40c.md) | ui | No Windows permission prompt; an app shows in Windows notification settings only after its first toast. Diagnose via registry + a PowerShell test toast. Always send the toast; set DisplayName/icon ourselves. |
| 2026-12-01 | [Dialogs That Look Fine in Code but Render Wrong](December%202026/2026-12-01_Context_Session_40.md) | ui | Fixed dialog widths; no ScrollViewer in DialogHost content; Runs on one line; screenshot every changed dialog at 800 px, dark + light. |
| 2026-12-01 | [Native Windows Notifications Change the Build Target](December%202026/2026-12-01_Context_Session_40b.md) | build | See Critical. Also: Git Bash sed -i strips CRLF; write edit scripts to files. |
| 2026-08-22 | [yt-dlp Requires a Bundled JavaScript Runtime](August%202026/2026-08-22_Context_Session_37.md) | build | Also: update-yt-dlp and add-JS-runtime must be tested as **separate variables**; updating alone produces a convincing false fix. |
| 2026-08-22 | [Download Latency — Measure Phases, Not Wall-Clock](August%202026/2026-08-22_Context_Session_37b.md) | process | First download ~12–16s, then ~6–8s. QuickJS is **~5.6s slower than Deno** at the solve, but it's cached per player version — keeping QuickJS. **Never compare implementations by wall-clock when network I/O dominates.** |

---

## 📁 By Category

### Build

- [2026-12-08 — Cross-Platform Builds (Linux/macOS) and WSL Testing](December%202026/2026-12-08_Context_Session_43.md)
- [2026-12-08 — GitHub Actions for the 3-OS Build and Release](December%202026/2026-12-08_Context_Session_43b.md)
- [2026-12-01 — Native Windows Notifications Change the Build Target](December%202026/2026-12-01_Context_Session_40b.md)
  - Publish path: `bin\Release\net9.0-windows10.0.17763.0\win-x64\publish` (update build-installer.ps1 + setup.iss together)
- [2026-08-22 — yt-dlp Requires a Bundled JavaScript Runtime](August%202026/2026-08-22_Context_Session_37.md)
  - Bundle QuickJS (~2 MB), not Deno (~97 MB)
  - CSharpier formats `.csproj` too — keep `<None>` entries on one line
  - Repo is **CRLF**; LF writes fail the build
  - GitHub token lacks `workflow` scope — isolate `.github/workflows/**` changes
  - Never silent-install the built EXE to verify (shared `AppId` overwrites the real install)

### Process

- [2026-08-22 — Download Latency: Measure Phases, Not Wall-Clock](August%202026/2026-08-22_Context_Session_37b.md)
  - **Methodology**: never compare two implementations by total wall-clock when network I/O dominates — isolate the phase. A first attempt here concluded "QuickJS ≈ Deno" and was wrong by ~5.6s.
  - **Red flag**: if adding work makes something *faster*, the instrument is noise-dominated — change method, don't record the result.
  - QuickJS solve ~6.9s vs Deno ~1.3s, but **cached per player version** → occasional, not per-download
  - Keep QuickJS: Deno saves ~5.6s occasionally, costs +95 MB permanently
  - First download ~12–16s; steady state ~6–8s
  - Never pin `youtube:player_client` for speed — no gain, degrades quality
  - Only per-download lever left: ~1.9s PyInstaller startup

### UI

- [2026-12-10 — Responsive Checks Must Look Past overflow: clip](December%202026/2026-12-10_Context_Session_44.md)
  - Overflow check script, 320–1440 px on every page, min-width: 0, wrapping buttons, menu link widths
- [2026-12-01 — Dialogs That Look Fine in Code but Render Wrong](December%202026/2026-12-01_Context_Session_40.md)
  - Fixed widths, no ScrollViewer in dialog content, Runs on one line, IsDestructive for resets
- [2026-09-02 - A Visible Dialog Can Still Have a Broken Data Handoff](September%202026/2026-09-02_Context_Session_38.md)
  - Verify resolved data reaches the dialog view model.
  - Exercise every command and confirm only selected items reach downstream work.

### API

_(none yet)_

### Auth

- See the **cross-reference warning** in the build learning: Session 34's cookie/auth 403 fix is a *different* bug from the Session 37 JS-runtime 403. Same symptom, unrelated cause.

### Database / Testing / Config

_(none yet)_

---

## 📁 Problem Areas

| Path | Known Issue |
|---|---|
| `src/Core/Services/YtDlpDownloadService.cs` | External runtime dependency (JS engine). Downloads fail app-wide with a misleading 403 if `qjs.exe` is missing from the output directory. |
| `src/Desktop/yt-dlp.exe` | Goes stale and breaks against YouTube within months. Startup self-update now mitigates this — do not remove it. |
| `.github/workflows/` | Pushes rejected - token lacks `workflow` scope. |
| `src/Desktop/Views/Dialogs/MessageBoxDialog.axaml` | Content row must stay Auto + Border; a ScrollViewer collapses inside DialogHost. |
| `build-installer.ps1`, `setup.iss` | Hard-coded publish path tied to the Desktop TFM. |
| `src/Desktop/ViewModels/Dialogs/DownloadMultipleSetupViewModel.cs` | Batch UI was historically scaffold-only; test full state handoff when changing playlist, channel, or search workflows. |
| `src/Core/Services/YtDlpDownloadService.cs`, `SubtitleBurnInService.cs` | **Open (noted 2026-12-14, not fixed):** "Embedded" subtitles (mov_text track in MP4, WebVTT in WebM) show in VLC but not in the laptop's built-in Windows player (Media Player / Movies & TV). Not yet checked on macOS (QuickTime) or Linux players. Ideas when picked up: save an `.srt` next to the video too for Embedded, or set the track's language tag (it is `und` today) and disposition; test each OS's default player. |

---

## 📈 Statistics

Most common categories: `build` (1), `process` (1) · Problem areas tracked: 3 · Last self-diagnosis: n/a

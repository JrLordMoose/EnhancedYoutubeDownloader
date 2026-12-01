# Menu & Sub-menu Audit — Enhanced YouTube Downloader v0.4.11

**Date:** 2026-12-01
**Scope:** every user-facing menu, button, toggle and dialog in `src/Desktop` (9 AXAML views), traced to the command/setting it drives and the service that reads it.
**Status:** research only — **no fixes from this list have been made yet** (except the Tutorial items marked ✅, which were part of the tutorial redesign in this session).

Legend — **Works?** ✅ works as intended · ⚠️ works but confusing/incomplete · ❌ bug

> What the app does **not** have: there is no hamburger/app menu, no tray icon, no right-click menu on download cards, and no keyboard shortcuts beyond Enter (link box) and Enter/Esc in dialogs. The only context menu is **Copy / Select All** on selectable text.

---

## 1. Main window (`Views/MainView.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Title bar "Enhanced YouTube Downloader vX" | Shows app name + version | ✅ | None |
| **Tutorial** button (:51) | Opens the How-to-Use dialog (disabled while busy) | ✅ | Add **F1** shortcut |
| **Settings** button (:54) | Opens Settings (disabled while busy) | ✅ | Add **Ctrl+,** shortcut |
| Link / search box (:86) | Paste a URL or type a search; Enter = Download | ⚠️ | Placeholder lists Instagram as if it works without sign-in — add "(some sites need sign-in)" or drop Instagram from the hint |
| **Download** button (:94) | Resolves the link/search and opens the setup dialog | ❌ | Line 98 binds `IsEnabled` to `ProcessQueryCommand.CanExecute` (a method, not a bool) — remove that line; the `Command` already handles enabled state |
| Error text under the box (:102) | Shows why a link failed | ✅ | None |
| Empty-list hint (:274) | "Paste a link to get started" when queue is empty | ✅ | None |
| Loading overlay (:285) | Spinner while resolving | ✅ | None |
| Notification **X** (SnackbarHost:102) | Dismisses a toast | ✅ | None |
| Notification action button (SnackbarHost:93) | Optional action on a toast | ⚠️ | Never used by any caller — either use it (e.g. "Open folder" on Download complete, "Undo" on Delete) or remove |
| Right-click **Copy / Select All** on text | Copies titles / errors | ✅ | None |
| *(no UI)* "Clear completed / Clear inactive" | Commands exist (`RemoveSuccessfulDownloads`, `RemoveInactiveDownloads`) | ⚠️ | Add a small "Clear finished" button above the list — the code is already written |

## 2. Download card buttons (`MainView.axaml:217-263`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Progress bar + status line | Shows %, size, time | ⚠️ | **Observed live 2026-12-01:** a 12-min 4K video showed a full white bar + "Starting download..." for ~25 s, then jumped straight to 100% — no percentage, speed or time-left in between, even though the Tutorial promises them. Parse yt-dlp `[download] xx%` lines while running (or show an indeterminate bar + "Downloading…") |
| **Start** | Starts a queued item (when Auto-start is off) | ❌ | After cancelling a *queued* item `CanStart` stays true, so Start and Restart both show and Start does nothing (`YtDlpDownloadService.cs:206-220`). Reset `CanStart` on cancel |
| **Pause** | Stops the running download | ✅ | None |
| **Resume** | Starts that download again **from the beginning** | ⚠️ | Label suggests continuing. Either implement real `.part` resume (open follow-up #5) or rename to "Restart" / tooltip "starts over" |
| **Cancel** | Stops and deletes partial files | ⚠️ | No confirmation — fine for queued, but add confirm for in-progress items over ~50% |
| **Open** | Shows the finished file selected in Explorer | ⚠️ | Rename to **"Show in folder"**, and add a **Play/Open file** action |
| **Restart** | Downloads again | ⚠️ | Also shown on completed items; re-downloads to the same path. Confirm before overwriting an existing file |
| **Delete** | Removes the card from the list | ❌ | Never deletes the file, always visible (even mid-download, where it silently cancels), no confirmation. Rename to **"Remove from list"**, hide during active download or confirm, optionally offer "Delete file too" |

## 3. Settings — General tab (`SettingsDialog.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Theme (Auto / Light / Dark) | Switches theme live | ✅ | None |
| Automatic Updates toggle | Checks at startup | ✅ | None |
| **Check for updates now** (:89) | Only switches to the Advanced tab | ❌ | Make it actually run `CheckForUpdatesCommand`, or relabel "Go to update check ›". "Update Failed" message (`UpdateCoordinator.cs:140`) also points to this |

## 4. Settings — Downloads tab

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Parallel Downloads (1–10) | Max simultaneous downloads (live) | ✅ | None |
| Default Quality | Pre-selects quality in setup dialogs | ⚠️ | Labels differ from dialogs ("1080p" vs "1080p (Full HD)") — use one list |
| Default Format (MP4/WebM/MP3) | Pre-selects format | ✅ | None |
| MP3 Quality | Audio bitrate for MP3 | ✅ | None |
| Download Subtitles | Default for the single-video dialog | ✅ | None |
| Subtitle Language | Language to fetch | ⚠️ | Hidden when the default toggle is off, but per-download toggle can still turn subtitles on — always show it |
| Subtitle Style (Embedded / Burned / .srt) | How subtitles are added | ⚠️ | Show only when subtitles are on; fix stale ".ass" code comment in `SubtitleStyle.cs` |
| AI Subtitle Generation (Experimental) | Whisper when a video has none | ✅ | None |
| AI Subtitle Language | Whisper language | ✅ | None |
| Inject Metadata Tags | Default for tags | ✅ | None |
| Auto-start Downloads | Start immediately vs. wait for Start | ✅ | None |
| Open Folder After Download | Opens Explorer on finish | ✅ | None |
| Notify When Done | In-app toast on finish | ⚠️ | Only an in-app toast — add a Windows notification so you see it when minimized |
| Default Download Location + Browse | Where files go | ✅ | None |
| "Current: …" under it (:408) | Shows effective folder | ❌ | When empty it shows `Videos\Downloads` but files go to `Videos` (`SettingsViewModel.cs:167` vs `DashboardViewModel.cs:282`). Also only refreshes after Browse, not typing |
| Cache Location + Browse + Reset | Cache DB folder (restart required) | ⚠️ | "Current:" doesn't refresh when typing; Whisper model folder ignores this setting |

## 5. Settings — Advanced tab

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Cookies File + Browse + Clear | cookies.txt for sign-in sites | ✅ | None |
| "How do I get a cookies.txt file?" link | Opens COOKIES_GUIDE | ✅ | None |
| Use Browser Cookies | Read cookies from a browser | ✅ | None |
| Browser picker | Which browser | ⚠️ | Default is `chrome`, which the UI itself labels "blocked on Windows" — default to Firefox |
| Cache Size | Shows DB size | ✅ | None |
| **Clear Cache** | Deletes cached video info | ❌ | Runs `DELETE` with no `VACUUM`, so the shown size never drops. Add `VACUUM` after delete |
| **Open in Explorer** (install folder) | Opens install dir | ✅ | None |
| **Uninstall…** | Runs uninstaller (hidden in dev builds) | ❌ | Closes Settings without undoing unsaved edits — see cross-cutting bug |
| **Reset All Settings to Default** | Confirms, resets, reopens | ✅ | None |
| Version text | Shows assembly version | ✅ | None |
| **Credit line + thiinkmediagraphics.com link** | Opens creator site | ✅ | Added this session |
| Update status line | "No updates checked" | ⚠️ | Always resets when the dialog reopens — remember the last check time |
| **Check for Updates** | Checks GitHub releases | ⚠️ | Works, but same unsaved-edits bug as Uninstall; redundant `IsEnabled` binding |

## 6. Settings — footer

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| **Cancel** (Esc) | Reverts unsaved edits | ✅ | None |
| **Save** (Enter) | Saves to disk | ✅ | None |

> **Cross-cutting bug (high):** *Check for Updates* and *Uninstall* close Settings without `RestoreSnapshot()` (`SettingsViewModel.cs:323, 534, 552, 577`) and reopen a new Settings that snapshots the edited values. Unsaved edits stay live, Cancel can no longer undo them, and they're written to disk on exit (`MainViewModel.cs:112`).

## 7. Single-video download dialog (`DownloadSingleSetupDialog.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Thumbnail / title / channel / duration | Preview of the video | ⚠️ | Duration shows raw `hh:mm:ss.fffffff` — format as `m:ss` |
| Quality | Pick quality | ⚠️ | "Audio Only (Best)" silently forces MP3 — show a hint or auto-switch Format |
| Format | Pick container; updates file extension | ⚠️ | MP3 + a video quality is silently treated as audio-only — disable video qualities when MP3 is chosen |
| Download Subtitles | Per-download toggle | ⚠️ | Hide/disable for audio-only (ignored) |
| Inject Metadata Tags | Per-download toggle | ⚠️ | Ignored for WebM — disable with tooltip |
| Save Location + **Browse** | Choose file path | ❌ | Browse is wired twice (Command + code-behind click), so the Save picker opens **twice**. Remove one |
| **Cancel** (Esc) | Close | ✅ | Uses code-behind instead of a command (inconsistent, harmless) |
| **Download** (Enter) | Queue it | ⚠️ | Enabled for a whitespace-only path, which the caller then treats as cancel — trim before checking |

## 8. Playlist / channel dialog (`DownloadMultipleSetupDialog.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Header + "N of M selected" | Summary | ✅ | None |
| **Select All / Select None** | Bulk tick | ✅ | None |
| Per-video checkbox | Pick videos | ✅ | None |
| Quality / Format | Batch choice | ⚠️ | Same silent MP3 rules as single dialog |
| Save Location + Browse | Folder | ✅ | None |
| **Cancel** / **Download Selected** | Close / queue | ✅ | None |
| *(missing)* Subtitles / Tags toggles | ViewModel has them, UI doesn't | ⚠️ | Add the two toggles so batches can change them |

## 9. Error dialog (`ErrorDialog.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| "Error Occurred" header | Title | ⚠️ | Also used for missing-dependency warnings — make title configurable |
| **Toggle Details** | Show stack/details | ⚠️ | For missing dependencies the useful paths/URLs are hidden by default — expand by default there |
| **Retry** / **Try Different Format** | Re-run the query | ❌ | Calls `ProcessQueryAsync()` directly, bypassing the busy guard; the outer call then resets busy and clears the box mid-retry. Await properly / queue after close |
| **Check Connection** / **Correct URL** | Show a toast only | ⚠️ | Focus the link box / actually test connectivity |
| **Change Path** | Opens Settings › Downloads | ✅ | None |
| **Check Video** | Opens the link in the browser | ✅ | None |
| **Submit Feedback** | Opens the bug/suggestion form | ✅ | Tutorial now uses the same form (✅ fixed this session) |
| **Download {dependency}** | Opens a download page | ⚠️ | Dialog closes after the first click, so with several missing only one link can be opened |
| **Copy** | Copies error details | ⚠️ | No "Copied!" confirmation |
| **Close** | Close | ✅ | None |

## 10. Message boxes (`MessageBoxDialog.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Icon | Always the info icon | ⚠️ | Use warning/question icons for Update Failed, Reset, Uninstall, Sign-in |
| Help link button | "Learn more" (e.g. cookies guide) | ✅ | None |
| Primary / Secondary buttons | Confirm / cancel | ✅ | Verify Esc closes single-button boxes |
| Sign-in prompt: *Use Firefox & Retry / Choose cookies.txt / Not Now* | Fixes sign-in walls | ✅ | None |
| Update Available: *Update Now / Later* | Starts update | ✅ | None |
| Reset All Settings: *Yes / No* | Confirm reset | ✅ | None |

## 11. Update progress dialog (`UpdateProgressDialog.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Progress / status text | Download % then "Installing…" | ✅ | None |
| **Cancel** | Stops the update download | ⚠️ | Only takes effect on the next progress report — a stalled download keeps running. Pass a real `CancellationToken` |

## 12. Tutorial dialog (`TutorialDialog.axaml`)

| Item | What it does | Works? | Suggested change |
|---|---|---|---|
| Layout / text | Guide to the app | ✅ | Fixed this session: fixed 680 px width, all text wraps, new Tips + About sections |
| "Check for updates now" text | Described a check that didn't happen | ✅ | Fixed: now points to Settings › Advanced › Check for Updates |
| "Subtitles and tags" for playlists | Claimed a toggle that doesn't exist | ✅ | Fixed: says single videos only |
| **GitHub Docs** | Opens the repo | ✅ | None |
| **Report a Bug / Suggest** | Opens feedback form | ✅ | Fixed: now the same form as README/site/error dialog |
| Creator credit + link | Credits Mustapha C.A Jr / Thiink Media Graphics | ✅ | Added this session |
| **Got It!** | Close | ✅ | None |
| Dead `WelcomeText` / `InstructionsText` (Google sign-in) | Unused leftovers | ✅ | Removed this session |

## 13. Other leftovers (not visible, but worth cleaning)

| Item | What it is | Suggested change |
|---|---|---|
| WebView packages & setup (`csproj:61-62`, `App.axaml.cs:174`, `Program.cs:27`) | Left from the removed Google sign-in | Remove — smaller install, faster startup |
| `Program.ProjectUrl` (`Program.cs:21`) | Points to a different GitHub org than every other link | Point to `JrLordMoose/EnhancedYoutubeDownloader` |
| `ShowDevelopmentBuildMessageAsync` / `ShowFFmpegMessageAsync` (`MainViewModel.cs:42-62`) | Stubs that build a message and never show it | Remove or finish |
| `DownloadViewModel.cs`, `IsProgressIndeterminate` | Unused | Remove |

---

## Priority list (suggested order to fix)

1. **Settings: Check for Updates / Uninstall keep unsaved edits** and break Cancel (data-integrity).
2. **Single dialog Browse opens the picker twice.**
3. **Start button stuck visible** after cancelling a queued item.
4. **Download button `IsEnabled` bound to a method** (`MainView.axaml:98`).
5. **Delete** → rename to "Remove from list", confirm or hide during active download.
6. **"Check for updates now"** should actually check.
7. **Wrong default download path** shown in Settings.
8. **Clear Cache** needs `VACUUM`.
9. **Error-dialog Retry race** with the busy flag.
10. **Playlist dialog** missing Subtitles/Tags toggles.
11. Remove WebView / Google-sign-in leftovers; fix `Program.ProjectUrl`.
12. Nice-to-haves: "Clear finished" button, Show-in-folder vs Play, Windows notifications, F1 / Ctrl+, shortcuts, proper icons in message boxes, Firefox as default browser.

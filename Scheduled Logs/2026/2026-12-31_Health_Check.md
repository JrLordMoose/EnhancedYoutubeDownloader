# 🗓️ Health Check: December 31, 2026

> **⚠️ Needs attention**
> The app builds and all 200 unit tests pass, and the v0.5.3 release has all 6 files. But this cloud run couldn't reach any video site, the web app or GitHub's write access, so downloads went unchecked, the newer yt-dlp (2026.12.12) went unverified and the one small fix it made (Reset All keeps the terms acceptance) couldn't be pushed.

| | |
|---|---|
| **Ran** | 2026-12-31 09:09–09:20 EST (~11 min) |
| **Ran in** | cloud (Linux, no cookies) |
| **App version tested** | v0.5.3 (commit `be76ea4`) |
| **yt-dlp** | bundled 2026.11.23, latest 2026.12.12: **update pending** (not verified, see section 2) |
| **Cookies file** | none (cloud, by design) |
| **Pushed to GitHub?** | No: GitHub refused every push from this session (403, "Claude doesn't have GitHub access"). This file was committed locally only and is delivered by email |
| **Release** | none |
| **Session log** | none (no code reached main) |

## 1. Build & tests
- .NET 9 SDK download host is blocked in this cloud environment; built with Ubuntu's .NET 10 SDK (targets net9.0, tests run with `DOTNET_ROLL_FORWARD=Major`) and `-p:DownloadFFmpeg=false -p:DownloadYtDlp=false -p:DownloadJsRuntime=false` (no pwsh on Linux).
- Build: 0 errors, 13 warnings. All are in the Linux/macOS (`net9.0`) build of Desktop only: CA1416 (Windows-only Registry / `Type.GetTypeFromProgID` / `UpdateService.LocalSourceVariable` reachable on all platforms) and CS0649 (`SystemNotificationService._initFailed` never assigned outside `#if WINDOWS`). The Windows build isn't affected.
- Unit tests: 200/200 passed (previous run: 95/95 on 2026-11-25).

## 2. Downloads (MP4 + MP3)
**0 passed · 17 failed · 3 site-limited: all CLOUD-LIMITED** (yt-dlp 2026.12.12, cookies: no)

This cloud environment's network policy refuses connections to every video site (proxy `403 Forbidden` on youtube.com, tiktok.com, x.com, facebook.com, dailymotion.com, soundcloud.com, twitch.tv, vimeo.com, instagram.com, reddit.com and the direct-mp4 host). No download reached a site, so these results say nothing about the app. Raw output: [2026-12-31_results.json](2026-12-31_results.json).

| Result | Platform | Formats | Cause |
|---|---|---|---|
| ☁️ CLOUD-LIMITED | YouTube (watch) | MP4, MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | YouTube Short | MP4, MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | TikTok | MP4, MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | X / Twitter | MP4, MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | Facebook | MP4, MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | Dailymotion | MP4, MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | SoundCloud | MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | Twitch clip | MP4, MP3 | network blocked by cloud proxy |
| ☁️ CLOUD-LIMITED | Direct .mp4 URL | MP4, MP3 | network blocked by cloud proxy |
| ⚠️ SITE-LIMITED | Instagram reel, Reddit, Vimeo | MP4 | report only (also blocked) |

**Bundled yt-dlp:** `src/Desktop/yt-dlp.exe` is 2026.11.23 (sha256 `622ed480…`); the latest release is 2026.12.12 (`yt-dlp.exe` sha256 `4ecf269c…`, checksum verified against `SHA2-256SUMS`). The rules only allow the update once the harness passes with it, so it wasn't applied.

### Web app (live server)
Not checked: the cloud proxy also refuses `enhanced-youtube-downloader-web.onrender.com` and every site's local check. The script reported all 16 sites as DOWN / "server unreachable", but that's this environment, not the server. Raw output: [2026-12-31_web-results.json](2026-12-31_web-results.json).

**Compared with last month:** can't compare. The 2026-11-25 baseline (17/17 passed, run on the PC with cookies) is still the last real download result.

## 3. Settings audit
29 properties checked. ComboBox index maps (Theme, Browser, Subtitle language, AI subtitle language, quality/format/audio/subtitle style) match the AXAML order; all 27 DynamicResource keys exist (7 in `App.axaml`, 20 in Material.Avalonia 3.9.2); Cancel's snapshot covers every property.

| Setting | In UI | Used | Cancel | Reset | Verdict |
|---|---|---|---|---|---|
| `IsAutoUpdateEnabled` (`SettingsService.cs:33`) | ❌ | ❌ nothing reads it | ✅ | ✅ | **Dead setting.** The Reset All message still promises to reset "automatic updates" (`SettingsViewModel.cs:494`). Wire it to the startup update check + add a toggle, or remove it and the text. Owner decision. |
| `AcceptedTermsVersion` / `AcceptedTermsAt` | internal | ✅ | ✅ | ❌ wiped | **Bug:** Reset All (`SettingsViewModel.cs:521`) cleared the terms acceptance; on Linux/macOS (no installer registry value) the terms dialog came back and the original acceptance time was lost. Fixed, see section 5. |
| `FirstDownloadCelebrated` | internal | ✅ | ⚠️ | ✅ | Minor: if a first download finishes while Settings is open, Cancel restores `false` and the celebration can play again. Rare, not fixed. |

## 4. Release channel
- Latest release `v0.5.3` (2026-12-15): EXE ✅, ZIP ✅ (exactly one), AppImage ✅, tar.gz ✅, macOS arm64 dmg ✅, macOS x64 dmg ✅. Downloads so far: EXE 31, ZIP 32, AppImage 3, tar.gz 2, dmg 3 + 2.
- Download links in `docs/index.html` and `docs/downloads.html` (5 unique): all return `302` from github.com to the right asset. The final CDN hop returned 401 from the cloud proxy; the assets exist (state `uploaded`, counted downloads), so the links are considered fine.
- `docs/blog.html` first post is `v0-5-3` ✅.
- Automatic-update (pseudo-update) test: not run (needs the PC).

## 5. Fixes made
- **Reset All keeps the terms acceptance.** `src/Desktop/ViewModels/Dialogs/SettingsViewModel.cs`: save `AcceptedTermsVersion` / `AcceptedTermsAt` before `Settings.Reset()` and put them back, like `AutoStartMigrationDone`. Verified: build 0 errors (same 13 Linux-only warnings), 200/200 tests. No unit test added (the test project doesn't reference Desktop). Not update code, so no pseudo-update test is needed.
- Committed locally as `d9256f36` on `fix/2026-12-31`, but **the push was refused** (GitHub 403), so no `pendingDeploy` was recorded and no approval was requested. The 9-line diff is in the email for the owner to apply on the PC.

## 6. Site-side limits (not app bugs)
None seen: every site was blocked by the cloud network before reaching it.

## 7. Action needed from you
1. **Restore Claude's GitHub write access** for JrLordMoose/EnhancedYoutubeDownloader (install/re-link the Claude GitHub App). Until then the cloud tasks can't push logs or fix branches.
2. **Allow the video sites in the cloud environment's network settings** (or run the check on the PC): `dotnet run -c Release --project tools/HealthCheck -- --out <folder>` and `python tools/HealthCheck/web_check.py --out <folder>`. Also allow `builds.dotnet.microsoft.com` so the .NET 9 SDK installs.
3. **Update the bundled yt-dlp** to 2026.12.12 on the PC after the harness passes with it (ships as a patch release).
4. Apply the Reset All terms fix (diff in the email), and decide whether `IsAutoUpdateEnabled` gets a toggle or gets removed.
5. Check the web app yourself (https://enhanced-youtube-downloader-web.onrender.com/), since it couldn't be reached from here.

## 8. Ideas for future development
- A proxy's `403 Forbidden` is classified as "Sign-in required" (`YtDlpErrorClassifier`), which would tell users behind a corporate proxy to add cookies. A "could not connect / proxy refused" category would be clearer.
- Clean up the 13 Linux/macOS-only warnings (guard Registry calls with `OperatingSystem.IsWindows()`, `#if WINDOWS` the `_initFailed` field) so the Unix build is warning-free.
- Teach `web_check.py` and the harness to tell "network blocked locally" from "server down / site failed", so a blocked runner reports SKIPPED instead of DOWN/FAIL.

**Feedback & subscribers (December 2026):** bug reports: none · suggestions: none · new subscribers: 3 · release emails sent: 5 (v0.4.17 ×2, v0.5.0, v0.5.2, v0.5.3) + 1 announcement · pending approvals: none.

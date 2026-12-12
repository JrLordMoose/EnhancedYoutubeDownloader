# Sessions Index

**Last Updated**: 2026-12-11 · **Total Logged Here**: 8

> Full session history (Sessions 1–37) lives in [`guides-and-instructions/chats/`](../../guides-and-instructions/chats/) and its [SESSION_INDEX.md](../../guides-and-instructions/chats/SESSION_INDEX.md). This index tracks sessions logged through the universal-session-learner workflow.

---

| Date | # | Title | Status | Summary | Link |
|---|---|---|---|---|---|
| 2026-12-11 | 45 | Web App Sign-in Failures, Site Sweep, Cookies Guide, Terms v1.4 | ✅ Complete | TikTok sensitive posts explained (Fly logs) with desktop-app button; server site sweep (Instagram 429, Bilibili/Rumble IP-blocked, Facebook MP4 fix); step-by-step cookies guide with screenshot on GitHub, landing page, web app, Notion; Terms/Privacy v1.4 (extension non-affiliation, web app never uses sign-in); decided against server account, cookie upload and ssstik routing. Addendum: Tor, risk pop-up, rotating accounts ruled out; paid cloud sign-in planned (not built); monthly live web app check added to the health check (16/16). Addendum 3: v0.5.1 published with first-download and update animations (desktop native, web). Addendum 4: loading cues (web live), v0.5.1 email scheduled 10:00 ET, v0.5.2 prepared locally. | [Session 45](December%202026/2026-12-11_Session_45.md) |
| 2026-12-10 | 44 | Mac & Linux Download Page, Web App Promotion, Mobile/Tablet Layout Fixes | ✅ Complete | New `docs/download.html` (Mac .dmg ×2, Linux AppImage/.tar.gz, OS detection); Mac/Linux CTAs in hero, download section and install step 1; compact stacked buttons; install steps stack on phones; menu fits 769–1440 px; Mac & Linux menu link phone-only; purple dismissible web app bar on every page; web app banner above the footer; hero web app callout + release chips; Download Options page (`downloads.html`, all platforms + web app, OS recommendation; `download.html` redirects); blog menu fixed and updated; overflow check at 320–1440 px; `site` static preview config; per-system guides (GitHub `guides/` + 4 Notion pages), "Learn more" guide pop-up, "Is it safe to download?" FAQ everywhere; trust badges (site, web app, README, Notion); guide back/help link bars; FAQ clipping fix; web app limits explained, guides/web.md, "How to use" pop-up. | [Session 44](December%202026/2026-12-10_Session_44.md) |
| 2026-12-08 | 43 | v0.5.0 Released (Windows, macOS, Linux), Web Version Live, Terms v1.3 | ✅ Complete | Web version (src/Web) + terms v1.2 + README coming-soon; email template web block; desktop builds for Linux (AppImage) and macOS (dmg, beta) with notify+download updates, tested in WSLg; docs/site/Notion for 3 platforms; terms v1.3 applied; web app LIVE on Fly.io (enhanced-youtube-downloader-web.fly.dev); Linux size (~160 MB) documented; web button "Save video"; workflow scope granted, CI fixed (FFmpeg unzip, Unix test) and green on Windows/macOS/Linux; **v0.5.0 released** (6 assets, Unix workflow fixed x3); Fly stays on Free plan; release email sent (3 subscribers). | [Session 43](December%202026/2026-12-08_Session_43.md) |
| 2026-12-01 | 42 | Smart App Control Fix, v0.4.17, Branded Release Emails, Unsubscribe + Audience Ledger | ✅ Complete | Troubleshooting docs/screenshots/app links; v0.4.17 released; numbered hero screenshot; release-email template + Gmail fixes (inline cid hero, background-color); 24h scheduler with screenshot/old-version checks; Unsubscribe form; Drive ledger + Activity Log; v0.4.17 email sent (compose dropped hero → send-via-connector rule, Imgur stripped); final connector test passed; README badges/table/troubleshooting + Notion troubleshooting in sync. | [Session 42](December%202026/2026-12-01_Session_42.md) |
| 2026-12-01 | 41 | Bulk Downloads, Uninstaller Fixes, Versioned Terms, Required Updates (v0.4.16, v0.4.17) | ✅ Complete | Bulk Download dialog; uninstaller rewrite (optional uninstall shortcut, removes every shortcut, no userprofile crash); Installed apps kept current; Terms of Use + Privacy (Update B) in installer and app with Installer Docs versions; required updates; release helper + agent; v0.4.16 released. Addendum: Smart App Control troubleshooting (docs, screenshots, Notion, app help links) + terms v1.1 in v0.4.17. | [Session 41](December%202026/2026-12-01_Session_41.md) |
| 2026-12-01 | 40 | Tutorial Redesign, Help Center Wiki, Notifications, Link Button, Duplicate Downloads (v0.4.12 – v0.4.15) | ✅ Complete | Tutorial + creator credit; menu audit doc; README/site screenshots; fixed update-check button, blank message boxes, Reset dialog (v0.4.12); Notion Help Center + Terms/Privacy; Windows notifications, AI subtitle progress/errors (v0.4.13); always-on native toasts, display name/icon, Windows status in Settings (v0.4.14); Link button, download-folder startup question (v0.4.15); Duplicate Downloads (pushed, ships in v0.4.16). | [Session 40](December%202026/2026-12-01_Session_40.md) |
| 2026-11-25 | 39 | QC Sweep, Sign-in Support, Settings Repair, Release v0.4.8 | ✅ Complete | cookies.txt sign-in + prompt; every setting wired; 4 QC subagents (design, settings, downloads, bug hunt) with fixes; H.264 MP4; pause/collision fixes; auto-update dialog; ThreatLens installed; 95 tests. | [Session 39](November%202026/2026-11-25_Session_39.md) |
| 2026-09-02 | 38 | Repair and Release YouTube Playlist Downloads | Complete | Fixed the empty playlist dialog and completed selection, settings, folder, cancel, and selected-only queue behavior; released v0.4.7. | [Session 38](September%202026/2026-09-02_Session_38.md) |
| 2026-08-22 | 37 | Critical 403 Fix — Bundled JS Runtime & Release v0.4.6 | ✅ Complete | Every download app-wide failed with HTTP 403 because yt-dlp now needs a JavaScript runtime to solve YouTube's EJS player challenges. Bundled QuickJS (2 MB, chosen over Deno's 97 MB), updated yt-dlp to 2026.08.19, wired up startup self-update, released v0.4.6. User-confirmed working. Also benchmarked download latency: first download ~12–16s, then ~6–8s. QuickJS is ~5.6s slower than Deno at the challenge solve (an initial wall-clock benchmark wrongly concluded they were equal), but the solve is cached per player version, so QuickJS stays. | [Session 37](../../guides-and-instructions/chats/Session_37_Critical_403_Fix_JS_Runtime_Release_v0.4.6.md) |

---

## Open Follow-Ups

Carried from the most recent session:

0. **Menu audit fixes** (Session 40): see `guides-and-instructions/claude-subagent-findings/MENU_AND_SUBMENU_AUDIT_2026-12.md` priority list.

1. ~~Workflow files~~: pushed in Session 43 after granting the `workflow` scope.
1a. Session 43: weekly web redeploy; real-Mac feedback; lawyer review + DMCA agent reminder.
1c. Session 45: next release carries terms v1.4 marker; decide paid cloud sign-in (feasibility test first); keep/swap sensitive TikTok link in web-sites.json; owner deletes test TikTok cookies.txt; lawyer review incl. Terms v1.4 §4.
1b. Session 44: owner to confirm the phone layout after reloading (Safari cache); optional tidy of appended overrides in `docs/css/style.css`.
2. ~~CLAUDE.md SettingsDialog:406 reference~~: fixed in Session 39.
3. ~~Stale v0.4.1 comment in docs/index.html~~: fixed in Session 39.
4. ~~Non-YouTube platforms unverified~~: Session 39 QA verified MP4+MP3 on 9 platforms (Instagram/Reddit/Vimeo need login).
5. Real pause/resume (.part continuation). ffprobe stays unbundled (Session 43 decision).
6. ThreatLens open items TL-20261125-01..04 (`Security Audits/CHECKLIST.md`).
7. Optional perf: yt-dlp as a Python library to cut ~1.9s PyInstaller startup.

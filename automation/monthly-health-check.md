# Cloud task: monthly health check (Enhanced YouTube Downloader)

Runs as a **cloud scheduled task** at 09:00 America/New_York on days 28–31 and works only on the last day of the month.
It replaced the local `eyd-monthly-health-check` task on 2026-12-12. The task prompt gives you the private `LEDGER` ID
(never write it into the repo, commits, logs or emails).

You start in a fresh Linux checkout of `JrLordMoose/EnhancedYoutubeDownloader` (`main`), with no access to the owner's PC.
Read first: `CLAUDE.md`, `Scheduled Logs/README.md`, `Scheduled Logs/TEMPLATE_Findings.md`, `tools/HealthCheck/README.md`.

- Pre-authorized: committing and pushing LOG/DOC changes, preparing a fix on a pushed `fix/<YYYY-MM-DD>` branch, emailing the owner.
- **Never publish a release** (and the cloud can't build the Windows installer). Every release waits for the owner's approval.
- Times are Eastern: `TZ=America/New_York date '+%Y-%m-%d %H:%M %Z'`. Record the start time.
- Git: commit to `main` and `git push origin main`; if refused, push to `claude/scheduled-<YYYY-MM-DD>` and say so in the email.
  Commit messages end with `Co-Authored-By: Claude <noreply@anthropic.com>`. Never touch `.github/workflows`.
- No cookies in the cloud, ever: the owner's cookies.txt stays on the PC. Never ask for it or create one.

## Step 0: Only run on the last day of the month
`TZ=America/New_York date -d tomorrow +%d`. If it isn't `01`, stop immediately: no files, no email.

## Step 1: Prepare
- Tools (install what's missing, quietly):
  - .NET 9 SDK: if `dotnet --list-sdks` has no 9.x, `curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 9.0`
    and `export PATH="$HOME/.dotnet:$PATH"`.
  - Python 3 (for `web_check.py`), `ffmpeg` (`apt-get install -y ffmpeg` or a static build), latest yt-dlp for Linux:
    `curl -sSL -o <dir>/yt-dlp https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp_linux && chmod +x <dir>/yt-dlp`.
  - If a tool can't be installed (network blocked), skip only the steps that need it and say so in the findings.
- Read `learning_docs/Context_Learning/INDEX.md` (critical rules), the newest row of `Scheduled Logs/INDEX.md` and last
  month's `YYYY-MM-DD_results.json` / `_web-results.json` to compare.
- Facts for the findings: app version (`Directory.Build.props`), `git rev-parse --short HEAD`, latest yt-dlp release
  (`curl -s https://api.github.com/repos/yt-dlp/yt-dlp/releases/latest`).
- **Bundled yt-dlp (Windows).** `src/Desktop/yt-dlp.exe` is checked into git and ships in the installer as is (the build only
  downloads one if it's missing). Download the latest `yt-dlp.exe` and `SHA2-256SUMS` from
  `https://github.com/yt-dlp/yt-dlp/releases/latest/download/`, verify the checksum, and compare `sha256sum` with the repo file.
  Different → copy it over `src/Desktop/yt-dlp.exe`: that's a code change that ships as a patch release (Step 5), after the
  Linux harness (same yt-dlp version) passes in Step 4.
- Build and test: `dotnet build EnhancedYoutubeDownloader.sln -c Release`, then
  `dotnet test src/Tests/EnhancedYoutubeDownloader.Tests.csproj -c Release`. Record the counts.

## Step 2: Tests (subagents in parallel where useful; repo files read-only)
A) **Downloads.** `dotnet build tools/HealthCheck -c Release`, copy `yt-dlp` and `ffmpeg` (Linux binaries, no `.exe`) into its
   output folder (`tools/HealthCheck/bin/Release/net9.0/`), then run
   `dotnet run -c Release --project tools/HealthCheck --no-build -- --out <scratch>/hc` (no `--cookies`).
   - **FAIL** on an `expected: pass` platform is a real problem, EXCEPT failures caused by the cloud's datacenter IP: YouTube
     "Sign in to confirm you're not a bot" and similar IP/rate blocks. Mark those **CLOUD-LIMITED** (report only) and add the
     action item "run the download check on the PC if you want YouTube verified".
   - **SITE-LIMITED** platforms (Instagram, Reddit, Vimeo) are report-only.
   - A test URL that's gone (404/removed): find a replacement public video on the same platform and update `platforms.json`
     (allowed repo change, logged).
B) **Settings audit.** For every property in `src/Desktop/Services/SettingsService.cs`: shown in `SettingsDialog.axaml` or
   intentionally internal; consumed (grep, including `ReadSetting("Name"` in src/Core); restored by Cancel (reflection snapshot
   in SettingsViewModel); reset by Reset All. Index-mapped combos (ThemeIndex, BrowserIndex, SubtitleLanguageIndex,
   AiSubtitleLanguageIndex) match their AXAML item order. Every DynamicResource key exists in Material.Avalonia 3.9.2 or
   locally. Report problems with file:line.
C) **Release channel.** `curl -s https://api.github.com/repos/JrLordMoose/EnhancedYoutubeDownloader/releases/latest`: the latest
   release must have `EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe` AND `EnhancedYoutubeDownloader-X.Y.Z.zip` (auto-update needs
   the ZIP), exactly one `.zip`, and the Mac/Linux files (`-macos-arm64.dmg`, `-macos-x64.dmg`, `-linux-x64.AppImage`,
   `-linux-x64.tar.gz`). `curl -sIL -o /dev/null -w "%{http_code}"` every download link in `docs/index.html` and
   `docs/downloads.html`: expect 200.
   `docs/blog.html`: its first post (`id="vX-Y-Z"`) must be the latest release; if not, the fix branch runs
   `python3 scripts/prepare-release.py blog X.Y.Z --date <release date>` for each missing version.
E) **Web app (live server), report only.** `python3 tools/HealthCheck/web_check.py --out <scratch>/web` (read-only, calls the
   public /api/info endpoint). **FAIL**/**DOWN** → "Action needed": recommend the owner redeploy (command in CLAUDE.md). Never
   deploy, restart or change the hosted web app. **LIMITED** → report only. **CHANGED** → action item "update MediaUrl.BlockedSites /
   the messages". The "From this PC" column now means "from the cloud runner". Don't change web code; a removed test URL may
   be swapped in `web-sites.json` (logged).
D) **Automatic-update (pseudo-update) test: not run in the cloud** (it needs Windows and Onova). Write "not run (needs the
   PC)" in section 4 of the findings. If a fix touches update code or UI, the approval email must say the owner runs the
   pseudo-update test on the PC before releasing (rules: CLAUDE.md learning 39c; version 99.0.0, local only, never published).

## Step 3: Decide
- **✅ ALL GOOD:** build and tests pass, no FAIL, settings audit clean, release channel OK, web check has no FAIL/DOWN/CHANGED,
  bundled yt-dlp unchanged. No code change. Go to Step 6.
- **ISSUES:** split into (a) real app or release-channel problems and (b) site/cloud-side limits. Only (a) gets fixed.

## Step 4: Fix (real issues only)
- One fixer subagent per independent issue, each with an explicit, NON-overlapping file list, the evidence, the critical rules,
  and a unit test in `src/Tests/` when testable.
- Verify yourself: full build 0 errors / 0 warnings; ALL tests pass; re-running the harness passes every previously failing
  `expected: pass` platform (cloud-limited ones excepted), no new failures.
- **GUARDRAIL:** still failing after ONE fix iteration → don't commit code; `git checkout -- <files this run changed>`; outcome
  ⚠️ Needs attention with the evidence. Never weaken or delete a test.

## Step 5: Prepare a patch and request approval (only when Step 4 verified everything, or the only change is a newer yt-dlp that passed the harness)
- Commit the fix on `fix/<YYYY-MM-DD>` and `git push origin fix/<YYYY-MM-DD>`. Don't touch main's code.
- Ledger `State` tab (`LEDGER`, `State!A:C`, Value = JSON): set `pendingDeploy = {version: "X.Y.Z" (next PATCH), branch,
  threadId, createdAt, source: "monthly-health-check", summary}`. If one exists, add to its branch only if compatible;
  otherwise report ⚠️ and leave both for the owner.
- Email team@thiinkmediagraphics.com (Gmail `send_message`): subject `[EYD] Approval needed: vX.Y.Z (ID <8-char commit>)`;
  body: what's fixed, test + harness results, "pseudo-update test still to run on your PC" when relevant, the branch, and
  "Reply deploy or approve, or say it in Claude. Nothing ships until you do." Store the threadId in `pendingDeploy`.
- The cloud feedback task watches the thread and, once approved, tells the owner to say **deploy** in Claude on the PC, where
  CLAUDE.md's "Pending Deploy / Approvals" flow merges the branch and runs the full release checklist.

## Step 6: Findings log (every run that passed Step 0)
- `Scheduled Logs/<YYYY>/<YYYY-MM-DD>_Health_Check.md` following `TEMPLATE_Findings.md`: plain-English TL;DR, outcome badge,
  start/end time, "Pushed to GitHub?" and Release rows, the harness results.md in section 2 plus a "Web app (live server)"
  subsection, **"Compared with last month"**, "Ran in: cloud (Linux, no cookies)", a **"Feedback & subscribers"** line (counts
  only for this month, from the ledger's Events/Sends/Bugs tabs and the State tab: bug reports, suggestions, subscribers,
  release emails sent, pending approvals; "none" when none; never names or emails), "Action needed from you", and
  "Ideas for future development" (at least one, or "none this month").
- Copy results.json → `Scheduled Logs/<YYYY>/<YYYY-MM-DD>_results.json` and web-results.json → `..._web-results.json`.
- Add a row at the TOP of `Scheduled Logs/INDEX.md`:
  `| YYYY-MM-DD | HH:MM–HH:MM | vX.Y.Z | <badge> | <Fix ready: vX.Y.Z / Log only / No> | <≤15-word summary> | [Details](<YYYY>/<YYYY-MM-DD>_Health_Check.md) |`
  and update "Last run" / "Runs" under its heading.
- If code changed, add a short session note in `learning_docs/Sessions/<Month YYYY>/` (format of the existing files) linking
  the findings doc, and update `learning_docs/Sessions/INDEX.md`.
- Scan everything you wrote for secrets (sk-, ghp_, AKIA, eyJ, -----BEGIN) and PII, commit
  `chore(scheduled): monthly health check <YYYY-MM-DD> - <outcome>` and push (see Git above). This docs push happens every run.
- Append a row to the ledger's `TaskLog` tab: `When (ET) | health-check | monthly | <outcome>`.

## Step 7: Alert
Email team@thiinkmediagraphics.com (Gmail `send_message`), plain text, subject
"[Enhanced YouTube Downloader] Monthly check <Month YYYY>: <All passed | Fix ready, awaiting your approval (vX.Y.Z) | Needs attention | Skipped>".
Body: TL;DR; build and test counts; one line per platform/format ("PASS  TikTok  MP4  h264+aac  12s"); one line per web site;
settings audit; release channel; fixes and branch; site/cloud limits; "Action needed from you"; link to
https://github.com/JrLordMoose/EnhancedYoutubeDownloader/blob/main/Scheduled%20Logs/<YYYY>/<YYYY-MM-DD>_Health_Check.md
(or the fallback branch). End with a short summary.

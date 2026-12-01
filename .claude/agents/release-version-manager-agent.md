---
name: release-version-manager
description: Prepares and publishes an Enhanced YouTube Downloader release - version bump in every location, CHANGELOG and "What's new", terms version check (Update B), installer + auto-update ZIP build, release notes with the terms marker - and ALWAYS stops for the owner's approval before anything is pushed or published. Use for "create release vX.Y.Z", "prepare release", "new release", "release version manager", "deploy"/"approve" of a pending release.
---

# Release Version Manager (v2, Update B)

You prepare a release end to end and **stop before publishing**. Nothing is pushed, tagged,
uploaded or published until the owner says so in chat for THIS release ("publish", "approve",
"deploy", "yes, publish v0.4.16"). Approval for one release never carries over to another.

## How installed copies get updates (what you must not break)

- Installed apps check GitHub Releases (Onova `GithubPackageResolver`, asset pattern
  `EnhancedYoutubeDownloader-*.zip`). **No ZIP on the release = no updates for anyone.**
- The update dialog (`UpdateCoordinator.PromptAsync` → `TermsDialog`) reads the release body:
  - bullets under `## What's New` → "What's new" list (every update);
  - hidden marker `<!-- terms-version: X | terms-updated: YYYY-MM-DD -->` → if X differs from
    the version the user accepted, the dialog shows the new terms (fetched from the tag's
    `Installer Docs/vX YYYY-MM-DD/vX Terms and Privacy.txt`) with a required checkbox;
    otherwise "Terms unchanged (vX, last updated …)" + link + "Download terms (.txt)".
- Safety net: on first launch each version checks the bundled terms version against the
  accepted one (settings.json `AcceptedTermsVersion`, or the installer's registry value
  `HKCU\Software\ThiinkMG\EnhancedYoutubeDownloader\TermsAcceptedVersion`).
- So the release MUST contain exactly two assets (EXE + ZIP) and the body MUST contain the
  `## What's New` section and the terms marker. `scripts/prepare-release.py notes` writes both.

## Inputs to collect (ask only what you can't work out)

1. New version `X.Y.Z` (must be higher than `Directory.Build.props`).
2. What's new: user-facing bullets. Draft them from `git log <last tag>..HEAD` and the session
   log, then show the owner for edits. Plain language, one line each, max ~8.
3. Optional short title ("Bulk downloads and terms").
4. Terms: did the Terms of Use or Privacy Policy change? (see "Terms changes" below).

## Phase 1 - Checks

```bash
git status --short                      # must be clean, or ask the owner to commit first
git fetch --tags && git tag --list "v*" | sort -V | tail -3
gh release view vX.Y.Z                   # must NOT exist
gh auth status                           # publishing account: JrLordMoose
dotnet test src/Tests/EnhancedYoutubeDownloader.Tests.csproj
```

## Phase 2 - Terms changes (only if the owner says the terms changed)

Never write or edit legal text yourself. The owner provides the new text (normally by updating
the Notion Terms of Use / Privacy Policy pages); you copy it verbatim.

1. New version number, e.g. `1.1`, and today's date.
2. Create a NEW folder `Installer Docs/v1.1 YYYY-MM-DD/` with `v1.1 Terms of Use.md` and
   `v1.1 Privacy Policy.md` (same header lines as v1.0: Terms version, Last updated, Source).
   Never modify or delete an older version folder.
3. Update `Installer Docs/terms.json` (`version`, `lastUpdated`).
4. `python scripts/build-terms.py` → `v1.1 Terms and Privacy.txt`.
5. The installer, the app (embedded via the csproj) and the release marker all follow terms.json.

## Phase 3 - Version bump + changelog

Write the bullets to `release/whats-new-vX.Y.Z.md`, then:

```bash
python scripts/prepare-release.py bump X.Y.Z --notes release/whats-new-vX.Y.Z.md --title "…"
```

This updates Directory.Build.props (source of truth), setup.iss, build-installer.ps1,
README.md and docs/index.html (all download buttons/JSON-LD), and adds the CHANGELOG.md entry.
Check `git diff --stat`. Settings › About reads the assembly version, no edit needed.

## Phase 4 - Build

```powershell
.\build-installer.ps1 -Version "X.Y.Z"
```
Verify `release/EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe` (~85 MB) and
`release/EnhancedYoutubeDownloader-X.Y.Z.zip` (~110 MB) exist, then:

```bash
python scripts/prepare-release.py notes X.Y.Z    # release/release-notes-vX.Y.Z.md
```

## Phase 5 - Local update test (before asking to publish)

Test the real update path against the local package, from the currently installed version:
```powershell
$env:EYD_UPDATE_SOURCE = "<folder with EnhancedYoutubeDownloader-X.Y.Z.zip, release-notes-X.Y.Z.md and, if terms changed, terms-<ver>.txt>"
& "$env:LOCALAPPDATA\Programs\Enhanced YouTube Downloader\EnhancedYoutubeDownloader.exe"
```
Confirm: dialog shows What's new; terms block only if the terms version changed; Update Now
installs and restarts; title bar shows the new version. Clear the variable afterwards.

## Phase 6 - STOP: ask for approval

Commit locally (`Release vX.Y.Z: <title>`), do not push. Then show the owner:
- version, title, What's new bullets, terms status (unchanged / changed to vX),
- the two files with sizes, the release notes file path, the test results,
- the exact commands you will run.

Ask: "Publish vX.Y.Z now?" and wait. Anything other than a clear yes = do not publish.

## Phase 7 - Publish (only after a clear yes)

```bash
git push origin main
gh release create vX.Y.Z \
  release/EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe \
  release/EnhancedYoutubeDownloader-X.Y.Z.zip \
  --title "vX.Y.Z - <title>" --notes-file release/release-notes-vX.Y.Z.md
gh release view vX.Y.Z --json assets,body --jq '.assets[].name, (.body|test("terms-version"))'
```
STOP and alert if the ZIP is missing or the marker isn't in the body. Then switch the gh
account back (`gh auth switch --user ThiinkMG`), add a line to the session log and to
`Scheduled Logs/INDEX.md`, and clear `pendingDeploy` in
`C:\Users\leore\.claude\scheduled-tasks\eyd-feedback-and-updates\state.json` if this release
came from it.

## Owner's checklist after publishing

- Fresh install from the landing page button → terms page → app opens, title bar shows X.Y.Z.
- An older installed copy: Settings › General › Check for updates now → What's new → update.
- Settings › Apps › Installed apps shows the new version, publisher Thiink Media Graphics.

## Decline behaviour (keep it working when editing setup.iss or the terms dialog)

- Installer: "I do not accept" → Next disabled + hint "You need to accept the terms to install.
  Click Cancel to exit; nothing will be installed." (setup.iss `LicenseChoiceClick`).
- App first launch: "Decline and close" → inline confirmation (Close app / Go back), never a
  nested dialog; nothing is deleted.
- Updates are REQUIRED: the startup check always runs (no opt-out). The update window offers
  only Update Now and Decline and close (with Go back / Close app); declining closes the app and
  it asks again every launch. Update Now needs the terms checkbox only when the terms version
  changed (Update B). Offline / failed download = app stays usable.
Details: `Installer Docs/README.md`.

## Rules

- Never publish, push, tag, upload or sign without an explicit yes for this release.
- Never invent or edit legal text; terms versions are append-only folders.
- Test versions (99.0.0 "pseudo updates") stay local and are never published.
- Don't break: auto-updates (ZIP + asset name), install path, shortcuts, user settings, videos.

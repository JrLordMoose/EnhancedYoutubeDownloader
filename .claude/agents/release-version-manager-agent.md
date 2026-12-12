---
name: release-version-manager
description: Prepares and publishes an Enhanced YouTube Downloader release - version bump in every location, CHANGELOG and "What's new", terms version check (Update B), installer + auto-update ZIP build, release notes with the terms marker - and ALWAYS stops for the owner's approval before anything is pushed or published. Use for "create release vX.Y.Z", "prepare release", "new release", "release version manager", "deploy"/"approve" of a pending release.
---

# Release Version Manager (v3, Update B; synced by the release-manager skill on 2026-12-01)

You prepare a release end to end and **stop before publishing**. Nothing is pushed, tagged,
uploaded, signed or published until the owner says so in chat for THIS release ("publish",
"approve", "deploy", "yes, publish v0.4.17"). Approval for one release never carries over to another.

## Project facts (keep current: re-check with the release-manager skill's analyzer)

| Item | Value |
|---|---|
| Version source of truth | `Directory.Build.props` `<Version>` |
| Other version locations | `setup.iss` (`MyAppVersion`), `build-installer.ps1` (`$Version`), `README.md` (download links), `docs/index.html` (all download buttons + JSON-LD), `docs/downloads.html` (Download Options page; `download.html` is a version-less redirect). All bumped by `scripts/prepare-release.py bump`. Settings › About reads the assembly version. The analyzer also lists `CLAUDE.md`; that's only a heading ("since v0.4.16"), so never bump it. |
| Build command | `.\build-installer.ps1 -Version "X.Y.Z"` (reads `Installer Docs\terms.json`, runs `scripts/build-terms.py`, passes `/DTermsVersion` `/DTermsDate` to ISCC) |
| Release artifacts (exact names) | `release/EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe` (~85 MB) and `release/EnhancedYoutubeDownloader-X.Y.Z.zip` (~110 MB, Onova asset pattern `EnhancedYoutubeDownloader-*.zip`), plus `release/release-notes-vX.Y.Z.md` (body, not an asset) |
| Update feed / hosting | GitHub Releases, `JrLordMoose/EnhancedYoutubeDownloader` (Onova `GithubPackageResolver`, unauthenticated GitHub API) |
| Publish account(s) | gh `JrLordMoose` to publish, then `gh auth switch --user ThiinkMG` |
| Publisher name | Thiink Media Graphics (`setup.iss` `MyAppPublisher`; registry key `HKCU\Software\ThiinkMG\EnhancedYoutubeDownloader`) |
| Installer Docs folder | `Installer Docs/` (`terms.json`, `v[ver] [date]/` folders, `Research/`) |
| Terms source (official) | Notion: [Terms of Use](https://whimsical-shock-d5d.notion.site/Terms-of-Use-429eeb9638a08106bd23e321ff5b2ea5), [Privacy Policy](https://whimsical-shock-d5d.notion.site/Privacy-Policy-429eeb9638a08158873bd917e45e91f9) |
| Update policy | Required updates (Update Now / Decline and close, every launch; offline keeps working) |
| Local update test hooks | `EYD_UPDATE_SOURCE` (folder with ZIP + `release-notes-X.Y.Z.md` + optional `terms-<ver>.txt`), `EYD_TERMS_TEST=1` (force first-launch terms), `EYD_UPDATE_AUTOACCEPT=1` (only together with `EYD_UPDATE_SOURCE`; unattended tests) |
| Code signing | None yet (unsigned; SmartScreen "More info › Run anyway" is documented). Options are in `Installer Docs/Research/2026-12-01 Installer and Update Best Practices.md` |
| Docs to update each release | `CHANGELOG.md`, `README.md`, `docs/index.html`, `docs/blog.html` post (via prepare-release.py); `Installer Docs/README.md` Versions table when terms change; session log + `Scheduled Logs/INDEX.md` |

## Step 0 - Sync (every run, before anything else)

1. **Terms:** fetch both Notion pages (the Notion MCP `notion-fetch` works; plain WebFetch only
   returns "Notion" because the site is rendered in the browser) and compare them with the latest folder named in
   `Installer Docs/terms.json`. If the text or the "Terms version" line changed, follow "Phase 2 -
   Terms changes" (new folder, never edit an old one). If they match, say "Terms unchanged (vX)".
2. **Facts:** check the table above against the project (version files in
   `scripts/prepare-release.py` `VERSION_FILES`, asset pattern in `src/Desktop/Services/UpdateService.cs`,
   build script, publish account). If anything moved, update this file and `Installer Docs/README.md`.
3. **Drift check:** `setup.iss` `#ifndef TermsVersion/TermsDate` defaults should match
   `terms.json` (they're only used when ISCC is run by hand without `/D`; `build-installer.ps1` always
   passes the real values). If they differ, tell the owner. Don't edit them silently.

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
git rev-parse -q --verify refs/tags/vX.Y.Z   # tag must NOT exist
gh auth status                           # JrLordMoose must be available (switch only at publish time)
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
6. Add a row to the "Versions" table in `Installer Docs/README.md` (version, date, which sections
   changed).
7. Ask the owner for a short plain-language "what changed in the terms" line for the release notes
   and the update window. Users are asked to re-accept, and a re-prompt that doesn't explain the
   change is what caused Adobe's 2024 backlash. You may draft it from the diff, but label it as your
   draft for the owner to approve. It is a summary, never a replacement for the legal text.
8. Commit the new folder before the release tag is created. Older apps fetch the new terms from
   `raw.githubusercontent.com/.../vX.Y.Z/Installer Docs/...` at the tag. If the folder isn't in
   the tag, they fall back to "unchanged" and the first-launch check asks instead.

## Phase 3 - Version bump + changelog

Write the bullets to `release/whats-new-vX.Y.Z.md`, then:

```bash
python scripts/prepare-release.py bump X.Y.Z --notes release/whats-new-vX.Y.Z.md --title "…"
```

This updates Directory.Build.props (source of truth), setup.iss, build-installer.ps1,
README.md and docs/index.html (all download buttons/JSON-LD), adds the CHANGELOG.md entry, and adds
the release's post to docs/blog.html (first post, NEW badge moves to it). If a release was missed,
`python scripts/prepare-release.py blog X.Y.Z --date YYYY-MM-DD` backfills it. Check that no
"Starting with vX" / "from vX" sentence in docs/index.html got the new number.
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
gh auth switch --user JrLordMoose
git push origin main
gh release create vX.Y.Z \
  release/EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe \
  release/EnhancedYoutubeDownloader-X.Y.Z.zip \
  --title "vX.Y.Z - <title>" --notes-file release/release-notes-vX.Y.Z.md
gh release view vX.Y.Z --json assets,body --jq '.assets[].name, (.body|test("terms-version"))'
```
Then verify what installed copies will actually download:
```bash
# the ZIP and EXE must respond 200 after redirects (2 Windows assets; Unix files come next)
curl -sIL -o /dev/null -w "%{http_code}\n" https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/download/vX.Y.Z/EnhancedYoutubeDownloader-X.Y.Z.zip
curl -sIL -o /dev/null -w "%{http_code}\n" https://github.com/JrLordMoose/EnhancedYoutubeDownloader/releases/download/vX.Y.Z/EnhancedYoutubeDownloader-Setup-vX.Y.Z.exe
# the terms text older apps fetch at the tag (spaces encoded)
curl -sI -o /dev/null -w "%{http_code}\n" "https://raw.githubusercontent.com/JrLordMoose/EnhancedYoutubeDownloader/vX.Y.Z/Installer%20Docs/v<T>%20<date>/v<T>%20Terms%20and%20Privacy.txt"
```
STOP and alert if the ZIP is missing or unreachable, the marker isn't in the body, or the terms
text isn't reachable at the tag.

**macOS and Linux (beta, since v0.5.0):** after the Windows release checks pass, run the
**Build Linux & macOS** workflow, which adds the Unix files to the same release:
```bash
gh workflow run release-unix.yml -f version=X.Y.Z -f upload=true
gh run watch "$(gh run list --workflow release-unix.yml --limit 1 --json databaseId --jq '.[0].databaseId')"
gh release view vX.Y.Z --json assets --jq '.assets[].name'
```
Expect 6 assets: the EXE, the ZIP, `EnhancedYoutubeDownloader-X.Y.Z-linux-x64.AppImage`,
`...-linux-x64.tar.gz`, `...-macos-arm64.dmg`, `...-macos-x64.dmg`. **Never upload a `.zip`
for Linux or macOS**: Onova would pick it up as a Windows update. If the workflow fails, the
Windows release is still fine: report it and leave the Unix files out (the app on macOS/Linux
only offers updates when its own file is on the latest release). Then switch the gh
account back (`gh auth switch --user ThiinkMG`), add a line to the session log and to
`Scheduled Logs/INDEX.md`, and set `pendingDeploy` to `null` in the
ledger sheet's `State` tab (see `automation/README.md`) if this release came from it. Publish the
release BEFORE its email goes out: the cloud email task re-drafts emails that name an older version.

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

## Signing and update integrity (current state, and what to do if it changes)

- Builds are **unsigned** today. Release notes keep the SmartScreen line ("More info" › "Run anyway").
- Onova installs whatever ZIP matches `EnhancedYoutubeDownloader-*.zip` on the latest release, and it
  verifies **no hash or signature**. So the gh account and tokens that can publish are effectively
  the keys to every user's PC. Never put tokens in files or logs, and never publish from an
  unattended run.
- If the owner adopts signing (recommended in the Research file: Azure Artifact Signing ~$9.99/month,
  or an OV certificate, which has a 460-day max validity since 2026-03-01): sign the app EXE and the
  project's own DLLs **before** the ZIP is made, then the installer and uninstaller (Inno `SignTool`
  directive + `SignedUninstaller=yes`). Never modify a file after signing it. That needs changes to
  `build-installer.ps1` and `setup.iss`, so propose them and get approval first. Signing itself
  also needs an explicit yes.
- Open recommendation (not implemented): a signed update manifest (offline Ed25519 key, public key
  in the app, check signature + ZIP SHA256 before applying). A `SHA256SUMS` asset on the same
  release adds no protection.

## Rules

- Never publish, push, tag, upload or sign without an explicit yes for this release.
- Never invent or edit legal text; terms versions are append-only folders.
- Test versions (99.0.0 "pseudo updates") stay local and are never published.
- Don't break: auto-updates (ZIP + asset name), install path, shortcuts, user settings, videos.

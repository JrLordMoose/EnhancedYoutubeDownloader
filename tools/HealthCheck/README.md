# HealthCheck: download smoke test

A small console app that runs the app's **real** `YtDlpDownloadService` against the platforms in
[`platforms.json`](platforms.json). It downloads **MP4** and **MP3** for each one and checks every
file with the bundled ffmpeg.

The monthly scheduled task uses it (see [`Scheduled Logs/README.md`](../../Scheduled%20Logs/README.md)).
You can also run it yourself after any change to the download pipeline.

## Run

```powershell
dotnet run -c Release --project tools/HealthCheck -- --out "$env:TEMP\eyd-hc"
```

| Option | Meaning |
|---|---|
| `--out <folder>` | Where `results.json` and `results.md` are written (media files are deleted afterwards) |
| `--cookies <path>` | Optional cookies.txt for sign-in walls (only the path is passed to yt-dlp; contents are never read) |
| `--only <id>` | Test one platform by its `id` in platforms.json |
| `--timeout-minutes <n>` | Per-download timeout (default 5) |

Exit code `0` means every `"expected": "pass"` platform passed, `1` means at least one regression, and `2` means a setup problem.

## Reading the results

| Outcome | Meaning |
|---|---|
| ✅ PASS | Downloaded, and ffmpeg confirmed video+audio (MP4) or MP3 audio |
| ❌ FAIL | A platform that should work failed: an **app or yt-dlp problem to fix** |
| ⚠️ SITE-LIMITED | Expected limit (login wall, DRM, geo block): **report only, don't "fix"** |

## Maintaining it

- A test URL was deleted? Swap in another public video from the same platform. Don't mark the platform failed.
- A platform starts requiring login? Change `expected` to `site-limited` and note why in the findings.
- It's not part of `EnhancedYoutubeDownloader.sln` on purpose, so it can't break the app build or CI.

## Web app check (live server)

`python tools/HealthCheck/web_check.py --out <folder>` asks the live web app
(https://enhanced-youtube-downloader-web.onrender.com) about every site in `web-sites.json` and writes
`web-results.json` / `web-results.md`. For a site that fails on the server, it also runs the
bundled `src/Desktop/yt-dlp.exe` from this PC (no cookies) to show whether the desktop route still works.

| expected | Meaning | A problem when |
|---|---|---|
| `pass` | Must open on the server | FAIL (or DOWN: server unreachable) |
| `site-limited` | May hit site limits (Instagram 429) | never; it's reported as LIMITED |
| `refused` | Turned away on purpose, desktop app only (Bilibili, Rumble) | CHANGED: it opens, or the desktop-app message is gone |
| `gated` | Needs a signed-in adult (a post marked sensitive or age-restricted) | CHANGED: it opens, or the clear message is gone |

It is read-only and stays under the server's 20 lookups/minute limit. It never sends cookies or
sign-ins. The monthly health check runs it as Step 2E (report only, no deploys).

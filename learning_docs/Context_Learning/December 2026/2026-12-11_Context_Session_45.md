# Learning Session: Web App Failures Are Server-Side Blocks, Not Bugs (Read the Fly Logs First)

**Date**: 2026-12-11
**Category**: api
**Severity**: High
**Auto-Triggered**: Yes – web app failure investigated and resolved

## 📝 Summary
A TikTok link failed on the web app with "wants a signed-in account". The real yt-dlp error (only in the Fly logs) was TikTok's sensitive-content gate: "This post may not be comfortable for some audiences. Log in for access." A site sweep from the server also found Instagram 429s, Bilibili 412 and Rumble 403 that all work from a home connection.

## 💡 Lesson
The web app shows a friendly message, never the raw error. The cause is in `fly logs`, and the same link must be tested **from the server** (`fly ssh console -C "yt-dlp ..."`), not just locally: datacenter IPs get blocks a home PC never sees.

## ✅ Correction (The Rule)
- Always read `fly logs -a enhanced-youtube-downloader-web --no-tail | grep "Info fetch failed"` before guessing.
- Always compare server vs local yt-dlp for the same URL; `--impersonate chrome` did not help any of these blocks.
- Never route blocked content through ssstik/TikWM-style services or TikTok's private app API, and never accept user cookies on the web app: it bypasses age gates and conflicts with Terms v1.4. Point to the desktop app (user's own sign-in) instead.
- TikTok "sensitive" posts: the web page ships the item with `isContentClassified: true` and empty video fields to signed-out visitors; the embed/player URLs return 403 even in a real browser; app-API endpoints return empty bodies without request signing.
- yt-dlp formats with `vcodec == null` (Facebook, Rumble) are video; only `"none"` means audio-only.

## 🔍 Context
- **File**: `src/Web/Services/YtDlpRunner.cs` (DescribeFailure, hasVideo, 429 retry), `src/Web/Services/MediaUrl.cs` (BlockedSites)
- **Error Message**: `ERROR: [TikTok] <id>: This post may not be comfortable for some audiences. Log in for access.`
- **Solution**: specific message + desktop-app button; Bilibili/Rumble refused up front; one retry on 429; hasVideo fix; optional `Downloader__CookiesBase64` exists but is intentionally unset.
- **Related Files**: `src/Web/wwwroot/{index.html,app.js,styles.css}`, `guides/web.md`, `TROUBLESHOOTING.md`, `COOKIES_GUIDE.md`

## 🔗 Related Learnings
- [Sign-in Walls, Settings Load Order](../November%202026/2026-11-25_Context_Session_39.md)

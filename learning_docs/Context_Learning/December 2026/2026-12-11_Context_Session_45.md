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

---

## Learning: Avalonia animations built in code need an explicit transform animator
**Date**: 2026-12-12 · **Category**: ui · **Severity**: High · **Auto-Triggered**: Yes (silent failure, found via a temp log)

- **Error**: `InvalidOperationException: No animator registered for the property RenderTransform`, swallowed by the overlay's catch, so nothing showed.
- **Rule**: Always call `Animation.SetAnimator(setter, new TransformAnimator())` on RenderTransform setters in code-built `Animation`s (`InterpolatingAnimator<ITransform>` using `TransformOperations.Interpolate`; `CustomAnimatorBase` is obsolete-as-error in 11.3). XAML styles don't need this.
- **Also**: CSharpier reformats files during `dotnet build`, so a multi-line string edit right after a build must match the reformatted text. Temporary debug lines get split too: remove them by range, not by a marker on one line.
- **Testing tip**: a freshly launched app window takes focus, which blocks background computer-use input. `EYD_CELEBRATE=update|first` replays the animations without clicking.
- **Files**: `src/Desktop/Controls/SvgAnimation.cs`, `src/Desktop/Views/MainView.axaml.cs`

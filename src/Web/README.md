# Enhanced YouTube Downloader — Web

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#web)** · [📱 Open the web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

The web version of the app, for people who only have a phone. Visitors paste a link,
pick MP4 or MP3, the server downloads it with yt-dlp + FFmpeg, and the visitor saves the
file. Files are deleted from the server after 30 minutes.

> Using the web app (not running it)? See the user guide: [guides/web.md](../../guides/web.md).

- **Stack:** ASP.NET Core 9 minimal API + a static mobile-first page (`wwwroot/`). Reuses
  `src/Core` (`YtDlpErrorClassifier`) and the same YoutubeDLSharp wrapper as the desktop app.
- **Scope (v1):** single videos/posts only. No playlists, channels, profiles or live streams.
- **Sites:** YouTube, TikTok, Instagram, X (Twitter), Facebook, Dailymotion, Twitch,
  SoundCloud, Streamable, Pinterest, Bluesky (Bilibili and Rumble block datacenter IPs) — each tested with public posts
  in December 2026. Reddit and Vimeo were left out (they now require a signed-in account).
  The list lives in `Services/MediaUrl.cs` and the tutorial table in `wwwroot/index.html`:
  keep both in step.

## Run locally

```powershell
dotnet run --project src/Web/EnhancedYoutubeDownloader.Web.csproj --launch-profile Web
```

Open http://localhost:5180. In Development it uses the yt-dlp, FFmpeg and QuickJS that the
desktop build puts in `src/Desktop/bin/Debug/net9.0/` (build the desktop app once first).
To try it on your phone on the same Wi-Fi, run with `--urls http://0.0.0.0:5180` and open
`http://<your PC's IP>:5180`.

## How it works

| Endpoint | What it does |
| --- | --- |
| `POST /api/info` `{ url }` | Validates the link, fetches title/thumbnail/qualities (cached 15 min) |
| `POST /api/jobs` `{ url, format: "mp4"\|"mp3", quality }` | Re-checks limits on the server, queues a download |
| `GET /api/jobs/{id}` | Status and progress (the page polls this) |
| `GET /api/jobs/{id}/file` | The finished file, as an attachment |
| `DELETE /api/jobs/{id}` | Cancel / delete |
| `GET /healthz` | Health check |

Jobs are kept in memory and run by a fixed pool of workers, so **run one instance**.

## Safety and limits

- **No arbitrary URLs (SSRF):** only the hosts in `MediaUrl.cs` are accepted, the URL is
  rebuilt (https, no user info, no port, tracking parameters dropped), YouTube links are
  reduced to `watch?v=ID`, and yt-dlp runs with `--use-extractors default,-generic` so a
  redirect to another site is refused.
- **Limits** (all in `appsettings.json` → `Downloader`, or env vars like
  `Downloader__MaxFileSizeMb=300`): 60 min / 500 MB per video, max 1080p, 2 downloads at a
  time, 20 queued, 2 active jobs and 10 jobs per hour per visitor, 20 lookups per minute,
  15-minute timeout, files deleted after 30 minutes.
- **Headers:** strict CSP, no framing, no referrer. Static files revalidate on every load.
- yt-dlp's raw errors are only logged; visitors see a plain-language message.

## Deploy (Render, free plan — live since 2026-12-20)

`render.yaml` in the repository root is a Render Blueprint: Docker image from `src/Web/Dockerfile`,
free plan (512 MB, 0.1 CPU, sleeps after 15 minutes without visitors, about a minute to wake),
one download at a time, 150-second lookups (YouTube's JavaScript check is slow on 0.1 CPU),
visitor IP from Cloudflare's `True-Client-IP`.

1. Sign in at render.com with GitHub, open
   `https://render.com/deploy?repo=https://github.com/JrLordMoose/EnhancedYoutubeDownloader`, Deploy Blueprint.
2. **Updates:** Render isn't connected to the repo for auto-deploys. After changing the web app or
   `render.yaml`, open Blueprints › the Blueprint › **Manual sync** (deploys the latest commit and applies
   `render.yaml`). Do it every week or two anyway to get a fresh yt-dlp.
3. Known limit: YouTube often answers Render's shared addresses with HTTP 429 ("limiting requests").

`fly.toml` is kept for Fly.io (needs a card since the free trial ended on 2026-12-20).

Any Docker host works the same way: `docker build -f src/Web/Dockerfile -t eyd-web .` from
the repo root, run with `-p 8080:8080`, and set `Downloader__TrustForwardedHeaders=true`
only if it sits behind a proxy you control.

**Keep yt-dlp fresh:** the image downloads the latest yt-dlp at build time. Redeploy every
week or two (or when downloads start failing) to pick up site fixes.

## Things to know before going public

- **Bot checks:** YouTube often asks data-center IPs to "confirm you're not a bot". If that
  happens a lot, set `Downloader__CookiesFile` to a cookies.txt from a **throwaway** account
  (mount it as a secret file on the host). Never use a personal account.
- **Bandwidth:** every download passes through the server twice (in and out). Watch the
  hosting bill; lower `MaxFileSizeMb` / `MaxVideoHeight` if needed.
- **Terms:** the page links the existing Terms of Use and Privacy Policy. They don't yet
  cover a hosted web service (files briefly stored on our server, IP-based rate limiting).
  Add a web section to the Notion pages before launch; per CLAUDE.md, terms are copied from
  Notion, never written here.

## Launch checklist

1. ✅ Deployed 2026-12-08: on Fly.io; moved to Render on 2026-12-20: **https://enhanced-youtube-downloader-web.onrender.com**. Steps 2–4 below are done.
2. GitHub README: a "Coming soon" note and table row are already at the top. Replace them
   with these, swapping in `WEB_URL`:

   ```markdown
   > [!NOTE]
   > **🆕 New: the web version is here.** Nothing to download or install: save YouTube & online videos from any browser on your desktop, tablet or phone: **[Open the web app →](WEB_URL)**
   > Paste a link, pick MP4 or MP3, save. Works with YouTube, TikTok, Instagram, X, Facebook and 8 more sites. Free, no install, no account.
   ```

   ```markdown
   | 🌐 | **Web version (new)** | No install: [use it in any browser](WEB_URL) on desktop, tablet or phone: YouTube & online videos as MP4 or MP3, nothing to install. |
   ```
3. Landing page (`docs/index.html`): add a "Use it in your browser" button (hero + nav) to `WEB_URL`.
4. Help Center (Notion): add a short "Web version" page linking `WEB_URL`.
5. Register a DMCA designated agent with the U.S. Copyright Office (copyright.gov/dmca-directory,
   small fee) so the takedown process in Terms §13 qualifies for safe harbor.
6. Announce to the release-email list (owner approves the draft before it is sent).

Terms v1.2 (2026-12-08) already covers the web version; the next desktop release asks users
to accept it.

---

**[← Back to Download Options](https://jrlordmoose.github.io/EnhancedYoutubeDownloader/downloads.html#web)** · [📱 Open the web app](https://enhanced-youtube-downloader-web.onrender.com/) · [📖 Help Center](https://whimsical-shock-d5d.notion.site/Enhanced-YouTube-Downloader-Help-Center-Wiki-429eeb9638a0810eb904c0bf06b032d2)

<sub>More: [🐞 Report a bug](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [💬 Share feedback or an idea](https://docs.google.com/forms/d/e/1FAIpQLSfgvSuqvusqpGBs6UUbUImzUB10YzROqomsvGFZhnp41VTeRg/viewform) · [📬 Get new-release emails](https://docs.google.com/forms/d/e/1FAIpQLSdkOHoyhYYekLvWVZDa5oYiTyP32EwcaqBqki8dIvO77KEKew/viewform) · [⭐ GitHub repository](https://github.com/JrLordMoose/EnhancedYoutubeDownloader)</sub>

# docs/images

Images for the landing page (`docs/index.html`), the README, the guides and the release emails.

## Main marketing screenshot: numbered versions

The main app screenshot (landing page hero, README top image, "Download queue" screenshot card,
JSON-LD/sitemap image and the release-email hero) uses one name with an increasing number:

```
ytd-main-app-screenshot(1).png
ytd-main-app-screenshot(2).png   <- a newer screenshot
ytd-main-app-screenshot(3).webp  <- any image type is fine
```

Rules:
- **Never overwrite or rename an older one.** Add the next number (highest existing + 1). Old numbers
  stay so links in emails that were already sent keep working.
- **The highest number is the current one.** Tools pick `ytd-main-app-screenshot(N).<ext>` with the
  largest N (any extension).
- Blur the version number in the title bar (screenshots outlive releases) and anything personal
  (usernames, faces, bookmarks, emails).
- In URLs, encode the brackets: `ytd-main-app-screenshot%28N%29.png`. In HTML `src` attributes and
  local paths, plain `(N)` works.

When a new number is added, update the places that show it: `docs/index.html` (hero image, screenshot
card, JSON-LD `image`/`screenshot`/`logo`), `docs/js/main.js` (preload), `docs/sitemap.xml` and
`README.md` (top image). The cloud release-email task (`automation/feedback-and-updates.md`) finds the newest file by
itself.

To find the current one:

```bash
ls docs/images | grep -E '^ytd-main-app-screenshot\([0-9]+\)\.' | sort -t'(' -k2 -n | tail -1
```

### Email copies

Release emails can't load images from a URL: the Gmail connector removes them. So the task attaches an
email-sized copy inline instead: `docs/images/email/ytd-main-app-screenshot(N)-email.jpg` (1088 px wide,
JPEG quality 85). The task makes it if it's missing. It has to live in the project folder, because the
connector can't attach files from anywhere else.

## Other images

- `app-*.png`: individual app windows and settings tabs (README and landing page).
- `smart-app-control-*.png`, `edge-downloads-not-commonly-downloaded.png`: troubleshooting steps.
- `og-image.png`: social share card (Open Graph / Twitter).
- Extra raw screenshots live in `guides-and-instructions/images/ytscreenshotNN.png`.

## Cookies guide screenshots

- `cookies-extension-export.png`: the *Get cookies.txt LOCALLY* window with **Export** highlighted (red box).
  Used in `COOKIES_GUIDE.md`, the landing page FAQ and the Notion Help Center.
- `cookies-extension-popup.png`: the same window without the highlight.
- The page address (a TikTok creator's handle) is blurred, and no cookie values are visible. Keep it that way
  in any replacement: never publish a screenshot that shows the **Value** column.

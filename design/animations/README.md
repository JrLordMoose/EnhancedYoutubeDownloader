# Animations (v0.5.1): drop folder and spec

Put the files from Claude Design **in this folder**, with exactly these names:

| File | Plays when | Where |
|---|---|---|
| `first-download-desktop.html` | The very first time someone presses **Download** in the desktop app | Desktop app (Windows, macOS, Linux) |
| `update-celebration-desktop.html` | First launch after an update finished installing | Desktop app |
| `first-download-web.html` | The first time someone taps **Download** in the web app (once per browser) | Web app (phones first) |
| `download-complete.html` *(optional)* | A short tick when any download finishes | Both |
| `*.png` *(optional)* | Final frame of each animation at 2x, same base name (`first-download-desktop.png`…) | Fallback for reduced motion |
| `*.mp4` / `*.gif` *(optional)* | Previews for the landing page and release email | Marketing only |

How they'll be used: the web app embeds the SVG + CSS directly. The desktop app (Avalonia) recreates
the same SVG shapes and keyframes natively, which is why the spec only allows transform and opacity
animations on named SVG groups.

## Sizing parameters

### Desktop app (Avalonia, Windows / macOS / Linux)
| Item | Value |
|---|---|
| Main window | 1200 x 800 default, **minimum 800 x 600** (resizable) |
| Dialog widths in the app | 450–820 px (update progress dialog: 460 x 240) |
| Animation canvas | **480 x 320** (3:2), shown as a centered overlay card. Scales down to about 400 x 267 at the minimum window size |
| Display scaling | 100–200% (Windows scaling, Retina), so vector only |
| Themes | Light (text #343838 on light grey) and Dark (text #E8E8E8 on near-black). Accent #F9A825 in both. Must read on both, or ship `-light`/`-dark` variants |
| Corner radius | 8–12 px cards (Material Design) |

### Web app (phones first)
| Item | Value |
|---|---|
| Content column | max-width **560 px**, 16 px side padding, centered |
| CSS breakpoints | `max-width: 480px` (phones) and `min-width: 520px` (wider layouts) |
| Test widths | 320 (small phone), 375 / 390 / 430 (iPhones), 768 (tablet), 1024+ (desktop browser). The column stays 560 px wide above 592 px |
| Animation canvas | **1:1 square, 280 x 280 CSS px** on phones, up to **360 x 360** at 520 px and wider. Must also fit 320 px wide screens (288 px usable) |
| Safe areas | Respect iPhone notch / home bar (`env(safe-area-inset-*)`): keep content 12 px inside the edges |
| Background | Dark only: page #0A0A0A, cards #1A1A1A / #242424, text #FFFFFF / #B8B8B8, error #FF6B60 |
| Accent | #F9A825, light accent #FFC947, card radius 14 px |
| Font | System UI stack (`-apple-system, Segoe UI, Roboto, sans-serif`). No web fonts |

## Rules for every animation
- Plays once: **2.5–3.5 s** (download-complete: about 1 s). An optional calm idle loop of 2 s or less after it is fine.
- **Skippable**: click, tap or Esc ends it immediately (the app adds the handler; the design should still look complete if cut short).
- `prefers-reduced-motion`: show the final frame only (no motion).
- **Only `transform` (translate, scale, rotate) and `opacity` are animated**, on SVG `<g>` groups with clear ids (e.g. `#arrow`, `#spark-1`). No filters, blur, masks animating, path morphing or JS-driven physics. Easing: standard cubic-beziers only.
- Single self-contained `.html` per animation: inline SVG + `<style>` with `@keyframes`. No external files, libraries, fonts or images; under **150 KB**.
- Transparent background (the app supplies the card); the safe area is the canvas minus 8%.
- No sound. Any text stays as live SVG `<text>` (short: 2–5 words) so it's easy to change or translate.
- No YouTube, TikTok or other company logos or trademarks. Use our own motifs: download arrow, play triangle, film strip, progress ring, sparkles, confetti in #F9A825.
- Include a keyframe timing table (start, end, easing per group) as an HTML comment at the top.

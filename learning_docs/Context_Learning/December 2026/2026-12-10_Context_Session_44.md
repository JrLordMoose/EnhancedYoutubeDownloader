# Learning Session: Responsive Checks Must Look Past overflow: clip

**Date**: 2026-12-10
**Category**: ui
**Severity**: High
**Auto-Triggered**: Yes – owner's iPhone screenshot showed cut-off cards after a desktop-only check

## 📝 Summary
A desktop-only width change shipped and the installation step cards were cut off on phones. `document.documentElement.scrollWidth === innerWidth` passed, because every `section` has `overflow-x: clip`, which hides overflow instead of making the page scroll sideways.

## 💡 Lesson
On this site, "no horizontal scroll" does not mean "nothing is cut off". Overflowing content is silently clipped by its section or card.

## ✅ Correction (The Rule)
- Always check landing-page changes at 320, 375, 390, 430, 600, 768, 820, 1024 and 1440 px, on every page in `docs/` (index, download, blog), not only the width the change targets.
- Use this check (Browser pane, javascript_tool) at each width; both lists must be empty:
```js
(()=>{const W=innerWidth;
const ov=[...document.querySelectorAll('body *')].filter(e=>{const r=e.getBoundingClientRect();return r.width>0&&r.right>W+1&&getComputedStyle(e).position!=='fixed'&&!e.closest('.nav-links')}).map(e=>e.className);
const cl=[];document.querySelectorAll('body *').forEach(e=>{const p=e.parentElement;if(!p||!e.offsetWidth)return;if(['visible','auto','scroll'].includes(getComputedStyle(p).overflowX))return;if(['absolute','fixed'].includes(getComputedStyle(e).position))return;const r=e.getBoundingClientRect(),pr=p.getBoundingClientRect();if(r.right>pr.right+2||r.left<pr.left-2)cl.push(e.className)});
return {ov,cl}})()
```
- Flex children that hold text or buttons need `min-width: 0`; grids use `minmax(min(320px, 100%), 1fr)`, never a bare `minmax(320px, 1fr)`.
- `.btn` is `white-space: nowrap`: any button that can get narrow needs wrapping enabled (keep the icon `flex-shrink: 0`).
- When adding a menu link, measure the last visible link's right edge at 769–1440 px (the phone menu only starts at 768 px).
- Phones cache `style.css`: ask the owner to reload before judging a fix from a phone screenshot.
- Never test the site from `file://` in the Browser pane: it opens as a `data:` URL, so `js/main.js` does not load and localStorage throws. Use the `site` launch config (`python -m http.server 5190 --directory docs`). Keep small must-work handlers (like the announcement bar's close button) inline next to their markup.

## 🔍 Context
- **File**: `docs/css/style.css`, `docs/index.html`, `docs/download.html`
- **Solution**: steps stack ≤600 px; download box padding reduced ≤480 px; stacked buttons wrap; menu links hidden by range (`.nav-optional`, `.nav-optional-sm`, `.nav-mobile-only`)

## 🔗 Related Learnings
- [Dialogs That Look Fine in Code but Render Wrong](2026-12-01_Context_Session_40.md) (same idea for the desktop app: screenshot every changed view)

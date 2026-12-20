# Learning Session: Free Hosts, YouTube 429s, Throwaway Cookies and Chained Git Commands

**Date**: 2026-12-20
**Category**: deploy, api (YouTube / yt-dlp), process
**Severity**: Medium
**Auto-Triggered**: Yes: hosting move, failed YouTube lookups, wrong cookie exports, a skipped commit

## 📝 Summary
Fly.io's trial ended, so the web app moved to Render's free plan. YouTube rate-limits Render's shared outbound IPs, and a throwaway sign-in only helped a little. Along the way: Render Blueprints from a public URL don't auto-deploy, cookie exports from a multi-account browser carry the main account, and a `&&` chain skipped an account switch.

## 💡 Lesson
1. **Free Docker hosts share outbound IPs**, and YouTube limits shared data-center IPs (HTTP 429). Other sites are fine. A dedicated IP (Fly, a VM) or a different egress (WARP, residential) is what changes it, not code.
2. **Cookies help a little, not with IP limits:** with a signed-in throwaway account 1 of 5 videos worked.
3. **Render Blueprint from a public repo URL has no webhook:** `autoDeploy` does nothing. Deploy and env changes need Blueprints › Manual sync.
4. **On 0.1 CPU, yt-dlp needs a longer timeout** (~65 s for a YouTube lookup): make timeouts configurable.
5. **Cookie exports and multiple Google accounts:** one sign-in covers every account in the window, and switching avatars doesn't change `SID`/`HSID`/`SSID`. Use a fresh Incognito window with only the throwaway signed in. Same `SID` = same account; a `SID` expiry ~400 days out means it was signed in today.
6. **`git add` errors when a path matches .gitignore**, even if the files are tracked and get staged. In `a && b && gh auth switch …; git push`, the switch is skipped and the push runs as the wrong account (403).

## ✅ Correction (The Rule)
- **Always** check a free host's outbound IP behaviour with YouTube before promising YouTube on the web app.
- **Always** tell the owner to run Render Manual sync after web pushes.
- **Never** enter cookies or logins into dashboards for the owner; ask for a throwaway account and check the export isn't the main one.
- **Always** chain the push as its own step: `gh auth switch -u JrLordMoose; git push; gh auth switch -u ThiinkMG`, after confirming the commit exists.
- **Always** add a one-off email as `pendingAnnouncement`, never `pendingDraft` (release-only).

## 🔍 Context
- **File**: `render.yaml`, `src/Web/Services/YtDlpRunner.cs`, `automation/feedback-and-updates.md` (Step 4.5)
- **Error Message**: `YouTube is limiting requests from our server right now…` / `trial has ended` / `The requested URL returned error: 403`

## 🔗 Related Learnings
- [Building eyd](2026-12-19_Context_Session_48.md): push 403 when gh is on ThiinkMG

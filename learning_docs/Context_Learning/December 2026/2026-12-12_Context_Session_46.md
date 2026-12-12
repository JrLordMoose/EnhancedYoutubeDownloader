# Learning Session: Cloud Scheduled Tasks (connectors, public repo, state)

**Date**: 2026-12-12
**Category**: process
**Severity**: High
**Auto-Triggered**: Yes (unexpected connector attach; a wrong assumption corrected)

## 📝 Summary
Moved the two local scheduled tasks to claude.ai cloud scheduled tasks. Three things weren't obvious.

## 💡 Lesson
A cloud task has no local files, no Windows, and by default every connector on the account. The task's instructions and state
must live somewhere the cloud can read without leaking anything into this public repo.

## ✅ Correction (The Rule)
- **Always** pass an explicit `mcp_connections` list when creating a cloud task (or update it right after): with none named, the
  server attaches every connected connector (Wix, Vercel, Zapier, Drive…).
- **Never** put sheet/doc IDs in the repo (it's PUBLIC and the sheets hold subscriber emails). Instructions → `automation/*.md`;
  IDs → the task prompt (and local memory).
- **Always** keep task state in the ledger's `State` tab (JSON values), not a local file; log runs in `TaskLog`.
- **Never** claim a build step does something without reading it: `src/Desktop/yt-dlp.exe` is tracked in git and
  `build-installer.ps1` only downloads it when missing, so a newer yt-dlp needs an explicit update + patch release.
- Test a new cloud task with "Run now" on a state where nothing is due (it treats manual runs as full runs).

## 🔍 Context
- **Files**: `automation/README.md`, `automation/feedback-and-updates.md`, `automation/monthly-health-check.md`, CLAUDE.md
- **Solution**: tasks trig_011Df9dKNabo3xgsjN3cpy7i / trig_018uMJ2uwDTAsGv5Crm7k4WF; connectors trimmed via update.

## 🔗 Related Learnings
- [Cross-Platform Builds](2026-12-08_Context_Session_43.md) (ToolPaths, now also used by tools/HealthCheck)

---

## Addendum: release helper and the blog
- **Always** check that every page showing releases is updated by `prepare-release.py bump`: the blog (`docs/blog.html`) wasn't,
  and v0.5.1/v0.5.2 never got posts. `bump` now adds the post; `prepare-release.py blog X.Y.Z --date …` backfills.
- **Never** write the version a feature *started* in while that version is current ("Starting with v0.5.0" during v0.5.0):
  `bump` replaces every current-version string, so the next bump rewrites history. Check `git diff` for such sentences after a bump.
- A regex with `re.S` turns `(.*)` into "everything to the end of file": match single-line parts with `[^\r\n]*`.

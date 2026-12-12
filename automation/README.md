# Automation (cloud scheduled tasks)

Since 2026-12-12 the project's scheduled jobs run as **cloud scheduled tasks** on claude.ai
(https://claude.ai/code/routines), so they work with the owner's PC off. They replaced the local Claude desktop tasks
`eyd-feedback-and-updates` and `eyd-monthly-health-check`.

| Task | When (America/New_York) | Instructions | Model |
|---|---|---|---|
| EYD feedback & release emails | daily 10:00 and 22:00 (full run 10:00 on the 1st and 15th) | `feedback-and-updates.md` | Sonnet 5.5 |
| EYD monthly health check | 09:00 on days 28–31, works only on the last day | `monthly-health-check.md` | Opus 5.5 |

- Each task's prompt on claude.ai holds only the private IDs (sheets, doc) and points at its file here. **To change what a task
  does, edit the file here and push to main**: the next run reads it. Change the schedule or model on the routines page.
- **State** (pending draft / deploy / screenshot question, last emailed version…) lives in the private ledger sheet, tab
  `State`; each run adds a line to tab `TaskLog`. Nothing about subscribers is ever stored in this public repo.
- Connectors used: Gmail, Google Sheets, Google Docs (claude.ai connectors of the owner's account).
- `release-email-template.html`: the branded release email. `ledger-spec.md`: the ledger rules (IDs removed).

**What still needs the PC**
- Publishing a release (Windows installer build). The tasks prepare fixes on a pushed `fix/YYYY-MM-DD` branch and ask for
  approval; after "deploy", Claude on the PC runs the release checklist in `CLAUDE.md`.
- The pseudo-update (auto-update) test and YouTube download checks with cookies (cookies never leave the PC).

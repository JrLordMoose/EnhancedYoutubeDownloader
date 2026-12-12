# EYD Audience & Feedback Ledger: spec for the cloud tasks

Sheet and doc IDs are NOT in this public repo; the cloud task prompts hold them.

**Sheet:** "EYD Audience & Feedback Ledger" (Google Sheets, ID in the task prompt as LEDGER),
Drive: Creative Applications › Enhanced YouTube Downloader. PRIVATE (emails). Status: **wired** (feedback-and-updates.md Step 1B, every run). Human-readable log: Google Doc
"EYD Activity Log" (ID in the task prompt as ACTIVITY_LOG) (one masked line per new event; nothing written when nothing is new).

## Sources (raw, never edited or cleared)
| Source | Form | Responses sheet | EventID |
|---|---|---|---|
| Subscribe | Enhanced Youtube Downloader Updates | SUBSCRIBE_SHEET | `SUB-<row>` |
| Unsubscribe | Unsubscribe from Enhanced YouTube Downloader updates | UNSUBSCRIBE_SHEET | `UNS-<row>` |
| Bug | Bug Report & Suggestion | BUG_SHEET | `BUG-<row>` |
| Mailto unsubscribe | Gmail "Unsubscribe EYD updates" | Gmail message id | `UNM-<messageId>` |

## Tabs
- **Events**: append-only, one row per processed source row. Never edit or delete. Fixes are new rows (`Outcome=correction`).
- **Contacts**: one row per lowercase email (`C-0001`…). Derived from Events; safe to rebuild from Events at any time.
- **Bugs**: triage state per bug/suggestion (`new → triaged → fixing → fixed`, or `wont-fix`, `needs-owner`, `spam`), `FixedInVersion`.
- **Sends**: one row per release email actually sent (`SentBy` = auto | owner), with ContactIDs.
- **Runs**: one row per task run, with counts and discrepancies.
- **Cursors**: `LastProcessedRow` per source.
- **State**: Key | Value (JSON) | Note. The task state (pendingDraft, pendingDeploy, pendingImageUpdate, lastNotifiedVersion, notifiedRows, lastBugRow, webAppUrl, unsubscribeFormUrl). Replaces the old local state.json.
- **TaskLog**: one line per cloud task run: When (ET) | Task | Mode | Result. Replaces the old local run-log.md.
- **Dashboard**: formulas only.

## Dates and times
Every form responses sheet's column A `Timestamp` is set by Google Forms when a submission succeeds, in **America/Detroit (Eastern)**. The ledger also uses Eastern. `SubmittedAt` = that Timestamp; `ProcessedAt` = when a run handled it. Order and status always follow `SubmittedAt`.

## Processing rules (every run, before drafting or sending)
1. For each source, read rows after `Cursors.LastProcessedRow` (find columns by header text, never by letter).
2. EventID already in Events → skip (`duplicate`). This makes re-runs and crashes safe.
3. Normalise the email: trim and lowercase. Empty or invalid → `Outcome=invalid`, no Contact change.
4. Subscribe needs affirmative consent, otherwise `invalid` (note "no consent").
5. Upsert Contact; increment the matching count; set `LastSeen`, `LastEventID`.
6. **Status = the latest subscribe/unsubscribe event by SubmittedAt** (not by processing order):
   - subscribe newer than last unsubscribe → `subscribed`; StatusSince = that time (a **resubscribe** when UnsubscribeCount > 0);
   - unsubscribe newer than last subscribe → `unsubscribed`;
   - unsubscribe for an unknown email → Event `no-match`, no Contact created, listed for the owner;
   - bug or suggestion only → `never-subscribed` (they're NOT added to release emails).
7. Write the Event (`applied`), then advance the Cursor. If the run fails midway, the next run redoes only what's missing (step 2).
8. Unsubscribe → send ONE confirmation email to that address (only email they ever get after unsubscribing). Resubscribe → no email, they simply get the next release email.

## First-run backfill
When a Contact is created from an old subscribe row, set `LastEmailedVersion` from the State tab `notifiedRows` (e.g. rows 2,3 got v0.4.17 on 2026-12-01, `SEND-0001`) and fill the matching ContactIDs into that Sends row. Otherwise they'd be emailed the same version again.

## Using the data
- **Release email recipients** = Contacts with `Status=subscribed` and `LastEmailedVersion ≠ <version>`. Re-check immediately before sending; drop anyone unsubscribed since the draft was made (re-create the draft without them).
- **After sending:** add a Sends row and set each recipient's `LastEmailedVersion` / `LastEmailedAt`. If the owner sent it manually, `SentBy=owner`.
- **Bug triage**: new Bugs rows from BUG events; the `fix/` branch and release fill `Branch / Commit` and `FixedInVersion`. Repeat reporters show up via `BugReportCount`.
- **Marketing** (owner reports only, aggregated, no emails): Dashboard counts, subscribe vs unsubscribe trend, resubscribe count, bugs per version, time from report to fix.
- **Loops and bottlenecks** (Runs): the same pending item in 6+ runs in a row; a draft older than 48h not sent; a bug `new` for 14+ days; Cursor not moving while the raw sheet grows → report to the owner.
- **Discrepancy checks** (README tab a–e) run every time; any failure is written in `Runs.Discrepancies` and stops sending for that run.

## Privacy
- Repo, logs, the State tab, commits, notifications: only ContactID / EventID / counts.
- Erasure request: Email and FirstName become "erased", Status=`erased`; IDs, dates and counts are kept so a later re-signup is a fresh Contact.
- Raw form sheets: the owner can delete a raw response for erasure. Its Event stays as `erased`. Cursors never go backwards.

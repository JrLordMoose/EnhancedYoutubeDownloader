# Learning Session: Gmail Connector Rewrites Email HTML, and Public Screenshots Leak Personal Data

**Date**: 2026-12-01
**Category**: api / process
**Severity**: High
**Auto-Triggered**: Yes (an unexpected API result: the release email lost its colours and hero image in Gmail)

## 📝 Summary
The branded release email looked broken in Gmail: white text on white, no button colour, no hero image. Reading back the stored draft (`get_draft` FULL_CONTENT) showed that the Gmail connector itself rewrites the HTML when it creates a draft or message. Gmail's compose window wasn't the cause.

## 💡 Lesson
- The connector **strips the CSS `background:` shorthand** but keeps `background-color:` and the `bgcolor` attribute.
- It **removes every `<img>` that isn't an inline `cid:` attachment** (its docs say "Other images in htmlBody are removed").
- **Inline attachments only work from files inside the project folder.** A file in `~/.claude/scheduled-tasks/...` is refused.
- **`update_draft` can't attach files.** To change an image, create a new draft and delete the old one.
- It also wraps every link in a `google.com/url?q=` redirect. That can't be avoided, and the links still work.

## ✅ Correction (The Rule)
- **Always** use `background-color:` plus `bgcolor="#hex"` on `td`/`table` in email HTML. **Never** use `background:`.
- **Always** send images as inline attachments (`src="cid:att0"`), from a copy inside the repo (`docs/images/email/…-email.jpg`, about 70 KB).
- **Always** verify with `get_draft` (FULL_CONTENT) after creating a draft: it should contain `cid:` and `background-color`, and no `background:`. Then send a `[Preview]` copy to team@. Judge the design from the received preview, not from the draft open in compose.
- **Never** publish user-test screenshots unredacted. Blur or crop usernames in file paths (`C:\Users\<name>`), faces in video calls, bookmark bars, other downloads and profile pictures before they go into the public repo.

## 🔍 Context
- **Files**: `~/.claude/scheduled-tasks/eyd-feedback-and-updates/release-email-template.html`, `SKILL.md` Step 4.2
- **Symptom**: the stored draft had no `background:` styles and no `<img>`, and its links had become `google.com/url?q=…`.
- **Solution**: template switched to `background-color` + `bgcolor`, the hero is an inline cid JPG, and the task checks the draft and sends a preview.
- **Related Files**: `docs/images/README.md`, `docs/images/email/`

## 🔗 Related Learnings
- [Installer and Update Testing Gotchas](2026-12-01_Context_Session_41.md)
- [Native Windows Notifications Change the Build Target](2026-12-01_Context_Session_40b.md): write edit scripts to files. That held again here, because inline Python heredocs in Git Bash mangle backslashes.

## ➕ Update (2026-12-02)
- **Hosted images are stripped too:** an Imgur `<img src="https://i.imgur.com/…">` was removed by the connector exactly like other URLs.
- **Never send a connector-made draft from Gmail's compose window.** It sends without the inline attachment, so recipients see a broken image. Send with `send_message(draftId)` (owner: "send the release email now").
- **Before any send, search Gmail Sent for that version's subject.** A copy sent from compose leaves the newer draft behind, which would cause a duplicate.

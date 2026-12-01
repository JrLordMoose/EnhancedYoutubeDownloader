# Learning Session: Installer and Update Testing Gotchas

**Date**: 2026-12-01
**Category**: build
**Severity**: High
**Auto-Triggered**: Yes – several false alarms and layout bugs while testing v0.4.16's installer, uninstaller and update window

## 📝 Summary
Testing the Inno Setup installer, the uninstaller and the in-app update window produced real bugs
(layout, broken Next button) and false alarms caused by the test setup itself.

## 💡 Lesson
- **Inno Setup layout**: controls created in `InitializeWizard` get positions from a window that isn't
  laid out yet (modern style resizes later). Position custom controls in `CurPageChanged` for that page.
- **Inno radio buttons**: assigning `OnClick` replaces Inno's own handler (which enables/disables
  Next). Save the old handler and call it from yours; use one handler per control (no `Sender =`
  comparison, no `Assigned()` on events in Pascal Script).
- **uninstall.exe** copies itself to %TEMP% and the original exits immediately; `WaitForExit()` returns
  before anything is removed. A `/SILENT` uninstall still shows `SuppressibleMsgBox` prompts (only
  `/SUPPRESSMSGBOXES` hides them), so it waits for a human answer.
- **Environment inheritance**: a test variable (`EYD_UPDATE_SOURCE`) set in a shell leaks into every
  process started from it, including an Explorer window, so apps the owner opened from that window also
  used the test update.
- **Dialogs in DialogHost**: anything that grows the dialog (inline confirmations) can push the buttons
  off-screen; cap the scrolling body from the window height in code-behind.

## ✅ Correction (The Rule)
- Wait for the uninstaller by polling for the install folder / registry key, never on the launched PID.
- Launch test copies only from a clean process; never open Explorer from a shell with test env vars.
- Screenshot every changed dialog in its tallest state (update + changed terms) at the app's default size.
- Release builds: run a Debug build first so CSharpier formats new files.

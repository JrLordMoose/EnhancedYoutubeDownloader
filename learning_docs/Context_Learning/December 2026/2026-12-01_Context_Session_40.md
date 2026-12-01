# Learning Session: Dialogs That Look Fine in Code but Render Wrong

**Date**: 2026-12-01
**Category**: ui
**Severity**: High
**Auto-Triggered**: Yes – user reported unreadable tutorial text; blank "No Updates Available" found while verifying a fix

## 📝 Summary
Three UI bugs shipped because the XAML looked correct but nobody looked at the rendered dialog at the
window's minimum size: the Tutorial ran off the right edge, every MessageBox showed blank or one-line
clipped text, and Settings "Check for updates now" only switched tabs.

## 💡 Lesson
Avalonia dialogs inside DialogHost size to their content. Star rows, ScrollViewers and unbounded
widths behave differently there than in a normal window, and the failure is silent (no exception, no
binding error), so only a screenshot catches it.

## ✅ Correction (The Rule)
- **Always give dialogs a fixed `Width`** (Settings 600, MessageBox 560, Tutorial 680). The main window
  can be 800 px wide; a `MaxWidth`-only dialog grows to its max and clips.
- **Never put a `ScrollViewer` in a DialogHost dialog's content row.** It collapsed to ~18 px and hid
  the message (v0.4.11 "fix" made it worse). Use a padded `Border`; message text is short.
- **Keep `<Run>`s on one line** inside a `TextBlock`. Line breaks between Runs render as extra spaces
  ("Created by  Mustapha").
- Headings next to an icon go in a `Grid ColumnDefinitions="Auto,*"`, not a horizontal `StackPanel`
  (a horizontal StackPanel gives infinite width, so the text can never wrap).
- A button labelled as an action must **do the action**. "Check for updates now" that only changes tab
  reads as broken. Reopen Settings on the tab the user came from (`returnTab`).
- Destructive confirmations: `IsDestructive` on `MessageBoxViewModel` turns the primary button red and
  removes `IsDefault`, so Enter can't confirm a reset by accident.
- **CRITICAL REMINDER**: before releasing UI changes, screenshot every dialog that changed (and one
  MessageBox) at 1200x800 and at 800 px wide, in dark and light theme.

## 🔍 Context
- **Files**: `src/Desktop/Views/Dialogs/TutorialDialog.axaml`, `MessageBoxDialog.axaml`,
  `SettingsDialog.axaml`, `ViewModels/Dialogs/SettingsViewModel.cs`, `MessageBoxViewModel.cs`
- **Symptom**: MessageBox body row only 18 px tall; pixel sampling showed two colours, no text.
- **Solution**: `Grid RowDefinitions="Auto,Auto,Auto"` + `Border Padding="24,20"` instead of ScrollViewer.
- **Screenshot method**: `PrintWindow` by process id (script in the session log) captures the app window
  even when other windows overlap it; computer-use masks non-allowlisted apps.

## 🔗 Related Learnings
- [Latent Runtime Crashes + Test-Update Safety](../November%202026/2026-11-25_Context_Session_39c.md) (render every variant before release)
- [Visible Dialog, Broken Data Handoff](../September%202026/2026-09-02_Context_Session_38.md)

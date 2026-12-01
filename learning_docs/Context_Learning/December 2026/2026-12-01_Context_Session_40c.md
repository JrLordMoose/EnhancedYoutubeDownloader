# Learning Session: How Windows Connects a Desktop App to Notifications

**Date**: 2026-12-01
**Category**: ui
**Severity**: High
**Auto-Triggered**: Yes – owner reported no Windows notification after turning them on (v0.4.13)

## 📝 Summary
v0.4.13 registered correctly with Windows but never sent a notification: it only sent one when the app
was in the background, and the owner's 19-second test download finished with the app in front. Windows
"Do not disturb" was also on, which hides banners.

## 💡 Lesson
- Desktop (unpackaged) apps have **no Windows permission prompt**. The app registers an AUMID
  (`HKCU\Software\Classes\AppUserModelId\<id>` with DisplayName/IconUri; the toast library also writes a
  Start-menu shortcut). Users turn notifications off per app in Settings › System › Notifications.
- An app **only appears in Windows' notification settings after its first toast is shown**
  (`HKCU\...\CurrentVersion\Notifications\Settings\<id>` is created then). No entry = nothing was sent.
- `ToastNotificationManager.CreateToastNotifier(aumid).Setting` reports Enabled / DisabledForApplication /
  DisabledForUser / DisabledByGroupPolicy. It returns nothing useful before the first toast.
- Do not disturb hides banners but the toast is still kept in the notification center (unless the app is
  a priority app).

## ✅ Correction (The Rule)
- **Always send the Windows notification** for a finished download (like Claude/other desktop apps);
  in-app snackbar only as a fallback when Windows notifications aren't available.
- The library (DesktopNotificationsNet8 / ToastNotificationManagerCompat) registers DisplayName = exe
  name and a generic icon. **Overwrite** them after init (`SystemNotificationService.BrandRegistration`).
- **Diagnose "no notification" from the registry first**: check both keys above; send a test toast from
  PowerShell with the app's AUMID to separate "Windows blocks it" from "the app never sent it".
- **CRITICAL REMINDER**: in a constructor, assign the services a property depends on *before* calling
  anything that reads that property (Settings crashed on open: `Settings` read before `_settings` set).
  Open every changed dialog in the dev build before releasing.

## 🔍 Context
- **Files**: `src/Desktop/Services/SystemNotificationService.cs`, `DashboardViewModel.cs`, `SettingsViewModel.cs`
- **AUMIDs**: installed `ThiinkMG.EnhancedYoutubeDownloader`; dev build `…Dev` (its Start-menu shortcut
  "Enhanced YouTube Downloader (Dev).lnk" can be deleted after testing).
- **Sources**: Microsoft Learn "Send a local toast notification from other types of unpackaged apps",
  NotificationSetting enum, Raymond Chen (Old New Thing, 2020-08-10), Microsoft support "Notifications
  and Do Not Disturb in Windows".

## 🔗 Related Learnings
- [Native Windows Notifications Change the Build Target](2026-12-01_Context_Session_40b.md)
- [Dialogs That Look Fine in Code but Render Wrong](2026-12-01_Context_Session_40.md)

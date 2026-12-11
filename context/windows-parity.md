# Mac changes to carry over to Windows later

User, 30 Nov 2026: "MAC only, but keep the track of changes now and in the future to make those to the windows
version later as well." Every Mac change gets one row here in the same pass. Port only when the user asks.

## Waiting for Windows

| Date | Change on Mac | Windows today (code check 30 Nov, not run) | Acceptance file |
|---|---|---|---|
| 6 Dec | Day off work counts (shared files, so Windows gets it on rebuild: `ActivityTracker`, `ScoreService`, `ReportData`): rest-day tracking, on-plan points, Reports totals | code already in the shared files (fbd8173); Windows exe not rebuilt, tests not run | none yet |
| 25 Nov | Colour theme setting: Mint / Muted blue | no such setting found | `2026-11-25-mac-themes-status-text.md` |
| 25 Nov | Only the status words are coloured ("N days late", drift card, due line, balance figures) | late caption and drift text are single strings; screens not compared | same |
| 29 Nov | Overdue task titles in regular text colour | titles red (`Views/TaskRowStyle.cs`) | `2026-11-29-mac-names-lock-quit-colours.md` |
| 29 Nov | Dark "late" colour rose #F58CA6 | not ported | same |
| 30 Nov | Today and Schedule fit one window: a foldable band and scroll box per plan; shared height, minimum 96; Today's duration/note/Details at the right; TickTick a folded band; Day off in the day heading; days drawn only when near view | not ported; Schedule box height not checked | `2026-11-30-mac-one-page.md` |

All these requests said "Mac" when made, so confirm each one when porting starts.

## Nothing to port

Mac-only faults, or the Mac catching up with Windows: app names, screen lock, quit/log-out, page bottom cut off,
date icon, pie colour, opacity, field captions (30 Nov), compact calendar (30 Nov), doubled diary rows (30 Nov),
diary rows out of order while scrolling (30 Nov; Avalonia list reuse, Windows diary not checked), Mac browsers DuckDuckGo/Arc/Vivaldi/Orion/Zen added at startup (3 Dec; Windows list unchanged), empty TextBox.Text never null (3 Dec), plan prompts' 60-min rule is in the shared files and already applies on Windows (3 Dec; WinUI already returns "").

- 2026-12-06 Reports tables (Day/Week/Month/Year): money columns widened (72->100, min 66->92), label 130->110, categories 56->52, so Mac fonts do not clip "-€28,660.55". Windows font is narrower: check before copying. File ReportsPage.Tables.cs.

- 2026-12-06 Menu-bar icon has no menu: one click opens the window. Pause/Resume tracking = click the status pill in the sidebar. Tray "Quit" removed. LaunchAgent has KeepAlive (relaunch after Cmd+Q/kill). Windows: tray menu and Quit unchanged. Files MainWindow.Tray.cs, MainWindow.cs, StartupService.cs.

- 2026-12-06 Mac: no Dock icon (LSUIElement in tools/build-app.sh Info.plist). Windows: n/a.

- 2026-12-06 Mac: Dock icon hidden also at runtime (NativeInput.HideDockIcon, activation policy Accessory): Info.plist LSUIElement alone is overridden by Avalonia. Windows: n/a.

- 2026-12-06 Mac tray: Avalonia macOS TrayIcon never raises Clicked; an empty NativeMenu with Opening handler is the one-click event (MainWindow.Tray.cs). Windows: Clicked works there.

- 2026-12-08 TO PORT: diary search stays on the shown day (All time widens); "While you were away" re-opens with the remaining entries and shows each away period; Edit/Split keeps page and diary scroll. Files ReportsPage.Diary.cs, PendingNotificationsDialog.cs, MainWindow.cs.

- 2026-12-08 Mac pop-up covered by main window on tray reopen (`ActivateFront`). Windows: n/a (dialogs are inside the window).

- 2026-12-08 Mac `--minimized` now really starts hidden. Windows: has its own start-minimised path; not checked.

- 2026-12-09 Mac Telegram chat titles: native Telegram's window title is the account ("Telegram @ name"), so the chat name is read from the chat header button (`NativeInput.Telegram.cs`). Windows: n/a (title holds the chat).

- 2026-12-11 Mac `NativeInput.Foreground`: window lookup tries focused, main, then first window; one 300 ms retry when none.
  Windows reads `GetForegroundWindow` and has no such gap; port only if bare app names show there too.

- 2026-12-11 Mac AnyDesk remote PC name: `AnyDeskNames.cs` + `NativeInput.AnyDesk.cs` read names from AnyDesk's Address Book window via Accessibility and remember them in `anydesk-names.json`. Windows: AnyDesk's session title there may already hold the name; check before porting.

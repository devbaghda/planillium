# Acceptance — Mac: app names, screen lock, quit/log-out, neutral overdue titles, rose "late" (2026-11-29)

**User's words:** "fix 1–3, neutral titles, A" — answering open item 0n: faults 1 (app names), 2 (screen lock),
3 (log-out/quit blocked); neutral overdue titles yes; dark late colour A rose #F58CA6. Mac app only.

- N1 A diary title from any Mac app reads as the same app as on Windows: VS Code (project as sub-item), Chrome
  (page as sub-item, app name not doubled, profile name ignored), Excel/Word (file as sub-item), Teams.
- N2 A title containing dashes does not change which app it belongs to.
- N3 A messenger's name appears once ("chat – Telegram"; no chat -> "Telegram"); WhatsApp is not read as Telegram.
- N4 Own window reads "Planillium"; a window with no title reads as the app name. Rows already recorded are untouched.
- L1 Locking the screen is noticed within seconds; the open session is closed at the next check, not after the idle limit.
- L2 While locked, rows are not credited to the app that was in front ("Screen locked"). Unlocked is never reported as locked.
- Q1 Quit asked by macOS (Cmd+Q, Dock Quit, log-out, shut-down) ends the app; the window is not holding it.
- Q2 The window's red close button still only hides the app; menu-bar Quit still quits.
- Q3 macOS shows the app as "Planillium", not "Avalonia Application".
- C1 Overdue task titles are regular text colour on Today and Schedule; only "N day(s) late" is coloured.
- C2 Dark mode, both colour themes: "late"/loss red is #F58CA6. Light mode unchanged.
- Standing: real data not touched; `regular/winui` unchanged; scratch data only.

## Results (2026-11-29, solo; scratch data only)

Precheck: Mac Debug build 0 errors, 109 warnings (same as before the change). Shared tests 348/350
(2 known hard-coded `C:\x\` failures; `ConfigDiaryHoursTests` failed once on a temp-file race, 3 reruns stable).

| Line | Verdict | How |
|---|---|---|
| N1-N3 | PASS | 24 sample titles through the title builder, 0 failed. Telegram's real title format and browser status suffixes not observed. |
| N4 | PASS | Own window seen as "Planillium" in the sidebar; empty title -> app name (sample run). Old rows not rewritten by design. |
| L1 | NOT TESTED | Needs a real screen lock (user). |
| L2 | PASS | Unlocked: not reported locked, no "Screen locked" row or log line. Locked half goes with L1. |
| Q1 | PASS (quit request) | macOS quit request: old build stays alive, new build ends. Real log-out / shut-down not testable here. |
| Q2 | PASS with condition | Menu-bar Quit quits. Red button hides only when no outside tool quits the app (see Q4). |
| Q3 | PASS | Shown as "Planillium" (Debug and bundled). |
| C1-C2 | PASS | Screenshots: dark Mint and Blue (Today, Schedule), light Mint Schedule and Blue Today. |
| Standing | PASS | `regular/winui` unchanged; installed app and its data not touched. |

- Q4 (new case) The red button still hides on this Mac. **FAIL with the current Mac setup:** the user's Hammerspoon
  rule quits any app whose last window closes, except its keep list; the new build now obeys, so closing the window
  ends it and tracking stops. Not a code defect. Needs "Planillium" on that keep list (user's decision). Checked with a
  build named after a listed app: close hides, quit request ends it.

After install (2026-11-29, user approved): Planillium added to the keep list, Hammerspoon reloaded, new build in
/Applications. Q4 **PASS** on the installed app: red button -> window hidden, process still running 8 s later; shown as
"Planillium"; old app quit cleanly by menu-bar Quit. L1 and Accessibility permission: user will check later.

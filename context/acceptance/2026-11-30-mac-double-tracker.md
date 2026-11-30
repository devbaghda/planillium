# Acceptance — Mac: idle time counted twice (2026-11-30)

**User's words:** "idle time is counted twice" (Diary screenshot: rows in pairs).

**Cause:** Avalonia raises `Opened` on every `Show()`; `MainWindow` started a new tracker on each reopen from the menu
bar and never stopped the old one. Log: two idle events 15 s apart on 30 Nov, one per tracker.

- A1 Closing and reopening the window leaves exactly one tracker.
- A2 A paused tracker stays paused when the window is reopened (code: tracking starts only on the first open).
- Standing: real data not written; `regular/winui` unchanged.

## Verdict
- A1 PASS: empty scratch root, close + reopen from the menu bar 3 times: "tracking started" 4 before, 1 after.
- A2 code inspection only. Debug build 0 errors (109 warnings). Release rebuilt in `dist/`, not installed.
- Installed 15:10; log shows one "tracking started". 9 duplicate rows of 30 Nov deleted on the user's confirmation.

# Acceptance — Mac: window title missing right after an app switch (2026-12-11)

**User's words:** "a lot of records where the window title was not read. check if we can fix it."

**Finding (read-only, diary 25 Nov - 11 Dec):** (1) ~500 min with empty window, 25 Nov - 3 Dec: Accessibility
permission missing; ended after stable signing (6 Dec); not recoverable. (2) 20-90 min/day stored as bare app name,
mostly 1-minute rows right after an app switch (focused window not ready yet).

- A1 If the app has no focused window, the title comes from its main window, else its first window.
- A2 If no window is found, one re-read after 300 ms; never a loop.
- A3 Apps with truly no window (Finder, Dock, loginwindow) still give the bare app name, no crash.
- A4 Own app, locked screen, Telegram chat name paths unchanged.
- Standing: real data not touched; `regular/winui` unchanged; strict-enough Debug build 0 errors.

## Verdict
- Build: Debug 0 errors. A1-A3 UNTESTABLE here: need the Accessibility grant on the signed app; a scratch run
  cannot get it without replacing the live install. Code inspection only (A4: lines untouched).
- Check after install: diary rows with a bare app name after a switch should drop; compare with the 20-90 min/day above.

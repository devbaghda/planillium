# Acceptance — Mac: missing field captions; page bottom (2026-11-30)

**User's words:** screenshot of "Replan overdue tasks" showing only dates — "error in today page" · "the bottom of the app
still not visible". Mac only.

- C1 Replan: every date has its task name and days overdue above it; names clear of the scrollbar; last row reachable.
- C2 Same captions on every date picker, drop-down and suggestion box that has one on Windows.
- B1 The installed app contains the 2026-11-29 scroll fix; pages scroll to their end.

## Verdict (2026-11-30, scratch root, Debug build, light theme)
- C1 PASS: 16 made-up overdue tasks, first and last rows seen.
- C2 PARTLY: Add diary entry seen (Category, Tag); live "Welcome back" popup shows both. Reschedule, Add task, Edit entry,
  learned-rule dialogs: code + build only.
- B1 PASS on scratch: Today scrolled to its last line; installed binary equals the new build. Live scroll not driven.
- Build 0 errors. Shared tests not re-run (only Mac UI files changed). Real data not touched by testing.

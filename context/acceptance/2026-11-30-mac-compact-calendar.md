# Acceptance — Mac: compact date-picker calendar (2026-11-30)

**User's words:** screenshot of the calendar opened in "Replan overdue tasks" — "calendar dates are too big . make it
more accurate". Mac only.

- A1 Every date picker opens a compact calendar: day cells at most 34 x 32, day numbers at dialog text size (13),
  the whole popup at most about 260 x 290.
- A2 Month title, arrows, weekday names and numbers fit and line up in seven columns; nothing clipped; month and year
  views fit the same popup. The popup's left edge lines up with the date box.
- A3 Days of other months are visibly dimmer; today and the chosen day are recognisable. Light and dark.
- A4 Still works: picking a day fills the box, arrows change month, the title opens months then years.
- Standing: real data not touched; `regular/winui` unchanged.

## Verdict (2026-11-30, throwaway window loading the app's two calendar files, light and dark, stock blue accent)
- A1 PASS: cells 32 x 30 (34 x 32 with gaps), numbers 13, popup 246 x 275 (was 296 x 332, numbers 20).
- A2 PASS: month view seen aligned, month picker seen; popup left edge equals the date box's. Years view: size only.
- A3 PASS with a limit: other months dim; chosen day outlined; today is bold only (as before).
- A4 PARTLY: dates and views set by code, not by mouse; real clicks not driven.
- Debug build 0 errors (109 warnings, count before the change not measured); scratch app starts. Not seen inside the
  app's own dialogs or with the Mint / Muted blue accent. Shared tests not re-run (Mac UI only).

## Follow-up 13:34 (user: "make the font in the 2 be the same as in 1"; all popup calendars)
- A5 Day numbers, weekday names, month title, month and year cells use the date box's size and font. Replaces A1's "13".
- Verdict PASS (throwaway window, light and dark): date box 14 Inter; every text in month, months and years views
  14 Inter; popup still 246 x 275. All four date pickers share the one app-wide style. Release app rebuilt in `dist/`,
  not installed; not seen inside the app's own dialogs.

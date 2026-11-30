# Acceptance — Mac: page bottom, date button, pie colour, window opacity (2026-11-29)

**User's words:** "the bottom border of the app is not reachable · check the screenshot - what is this? (date picker
button: a dot over '29') · in reports page for today I cannot see the rows · in reports page the color of the pie is
too pale - I like the coloring we had in windows version · opacity not working, it just fades the tone". Mac only.

- S1 Today, Schedule, Reports, Plans scroll to their very end: last item fully visible with the bottom gap under it.
- S2 Reports, today: the diary rows and the "Showing N of M" line are reachable, with few rows and with many.
- D1 The date button shows a recognisable calendar icon (every date picker), and still opens the calendar.
- P1 Pie, its legend squares and share bars use the Windows blue (light #005FB8, dark #60CDFF), same fading steps.
- O1 Opacity below 100 makes the whole window see-through (what is behind shows); 100 is solid; survives restart.
- Standing: real data not touched; `regular/winui` unchanged; scratch data only.

## Verdict (2026-11-30, scratch root, Debug build, light and dark)
- S1 PASS: Today, Schedule, Reports, Plans scrolled to the end on overflowing data; last item and bottom gap visible
  (scroll offset = content + gap - view on each). Sidebar also reaches "Settings" by scrolling.
- S2 PASS: today with 3 and 4 rows, rows and "Showing N of N" visible; 40 rows rendered before the fix.
- D1 PASS: calendar icon in light and dark; click opens the calendar. Dialog date pickers share the style (code only).
- P1 PASS: blue pie, squares and bars in light; light-blue pie seen in dark.
- O1 PASS: slider live 100 -> 55 -> 100 (window alpha read from macOS), 55 kept after restart. Popups stay solid.
- Existing tests 347/350: 2 known `C:\x\` failures; 1 `PaidWork_Equals...(Week)` fails in the full run and passes
  alone (shared test state; `regular/winui` unchanged).
- Not tested: the installed app in /Applications (still the previous build).

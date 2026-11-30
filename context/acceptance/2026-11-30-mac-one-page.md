# Acceptance — Mac: Today and Schedule on one page (2026-11-30, open item 0q)

**User's words:** "I want [Today] to be organized like the Schedule page, but both of the pages better be fitting in one
page height if possible. Show me on a visual how it would look before touching the app". After the mockup
(`context/mockups/2026-11-30-one-page.html`): "i like medium versions" · "A, no Reschedule, build it".
Decisions: Today boxes show today's list (A); no "Reschedule…" on Today. Mac only. Plans page unchanged.

## Cases
- A1 Today and Schedule: each active plan is a band: a 1-line header (fold mark, name, Day X of Y) and its own box
  with its own scroll bar. Today's header also shows "N overdue · M of K done today" (overdue only if N > 0).
- A2 At window 1100 x 800 with 3 plans and long lists, each page fits: the page itself does not scroll.
- A3 Boxes share the free height. A short list takes only what it needs; the others get the rest.
- A4 No box is lower than 96 while its list needs more. If the bands cannot fit, the whole page scrolls to its end.
- A5 Clicking a header (or Enter / Space on it) folds and unfolds; the open boxes take the freed height. The fold
  state survives ticking a task and visiting another page.
- A6 Today box content: overdue group, today group, tomorrow offer, day-off and not-started messages, as before.
- A7 Today rows: duration, note link and Details sit at the right edge; a task with no saved note takes two lines
  at most when its texts are short. Get-ahead rows keep duration, Start now, Details. No Reschedule on Today.
- A8 Schedule: all days as before, rows with Move to today / Reschedule…, note link and Details at the right;
  Day off in the day card's heading line. Each box opens with today at its top when the page is opened.
- A9 Ticking a task, saving a note, or Day off keeps each box's scroll position (no jump to the top or to today).
- A10 Note: "+ Note" opens the editor in the row; Save shows the text and "Edit note"; Cancel restores; an open
  draft survives ticking another task. The box grows or scrolls so the editor can be reached.
- A11 TickTick is one band under the plans on Today, folded at start; its header says the state (task count,
  not connected, loading, failed). Unfolded, it shares height like a plan box.
- A12 No plans / load error / overdue banner / save error bar still show.
- A13 Light and dark: nothing clipped or overlapping, also at the smallest window (900 x 600).
- Standing: `BuildPlanView` and `GetAheadEligibility` unchanged; `regular/winui` unchanged; real data not touched;
  Reports and Plans pages unchanged.

## Verdict (30 Nov)
How: headless Avalonia render of a copy of the code, made-up data, scratch folder; screenshots looked at.
136 checks passed, 0 failed on the final code. Strict build 0 errors. The packaged app started on scratch data
(alive after 10 s, no errors) and was closed. The real macOS window was not driven by hand.
Installed 17:01: installed copy equals the package, signature ok, window on screen after 12 s; content not looked at.

| Case | Verdict | Note |
|---|---|---|
| A1 | PASS | |
| A2 | PASS | 1100 x 800, 3 plans |
| A3 | PASS | |
| A4 | PASS | 900 x 600: boxes stay at 96 or more, page scrolls to the end |
| A5 | PASS | |
| A6 | PASS | |
| A7 | PASS | rows without Details move "+ Note" into that column, as in the mockup |
| A8 | PASS | |
| A9 | PASS | Move to today keeps the clicked day still, so the scroll number changes by design |
| A10 | PASS | after the fix below |
| A11 | PASS / UNTESTABLE | folded, header, not connected: PASS. Loading, task count, failed: no credentials |
| A12 | PASS | |
| A13 | PASS | light and dark, 1100 x 800 and 900 x 600 |
| Standing | PASS | `BuildPlanView`, `GetAheadEligibility` and `regular/winui` identical to HEAD. Reports changed here only by A16 |

## Cases added while testing (all PASS after the fix)
- A14 Scrolling up a Schedule box never jumps. Found: 14 px jumps at narrow width. Fix: lazy days anchor the scroll.
- A15 A saved note and the note editor start under the task title. Found: both sat indented.
- A16 Reports diary rows stay in time order, with no repeats, while scrolling; ticks follow their entry. Found: rows
  out of order and repeated. Same code is in the last commit, so the installed app likely has it (not seen there).
- Timing: a Schedule redraw with long plans takes 254-431 ms (headless).

Why did testing miss A16 before? Earlier checks scrolled to the end for reachability and never compared row order.

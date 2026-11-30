# Lessons -- regular side (rules only; merged by the generalist after each QA verdict)

## Input boxes and focus
- Leaving an input is many paths: for every input list each way out (Tab, Enter, Esc, click another field, blank area, heading, a box's own caption) and make each follow the user's rule.
- A button that is not a tab stop refuses programmatic focus; parking focus needs a harmless focusable element.
- A handler that corrects text must not reset state it just set; set hints after the correction and clear them by value change, not by any TextChanged.
- Set every piece of a control's state before raising its change events (a readout read a stale sign and stuck on "= --/h").
- A default value in an input ("0") can pass validation that only checks "empty"; start optional amounts empty and refuse 0 where 0 is meaningless.
- A box that shows a stored value must never sit blank on leaving: revert or keep the text with a visible message.
- After any click, check where focus ended up, not only what the click was on (containers may hand focus to the first focusable box). Guard this page-wide, not per section, and include password boxes (G12 D1: a blank click in AI put the cursor in the key box).
- Every way of parking focus (Esc, blank click, Enter) must record the box that was left, so Tab/Shift+Tab continue from it; one path that skips this falls back to the park button's own tab order (G12 round 2 D1).

## User rules (Settings -> Income, 2026-10-25)
- Esc in a saved box (salary, payable tag) reverts to the saved amount, saves nothing, cursor ends nowhere (B1h, 2026-10-27).
- Esc / click outside clears the add line; Tab out of its amount box keeps the text.
- Enter in the add line = Add, then the cursor leaves; Enter or leaving a money box saves and focus ends nowhere, never the salary box.
- A typed minus stays visible with its message until valid; nothing invalid is saved; a payable tag is never saved at 0 or empty.

## QA and testing
- QA must run the standing input-box checks (app-qa-checks section 5); a line passing on one path is not a pass on all paths.
- Focus tests need real mouse clicks and keystrokes, window-relative coordinates, and a "type 9, nothing changes" check. Record which element got focus, not only that the box lost it.
- Pre-seed today's kickoff and review as done in the scratch state before launch, or timed prompts steal focus.
- Read the status line by its own ID, separately from inline red messages.
- Run QA scripts with `PYTHONIOENCODING=utf-8`: amounts contain a thin space (U+2009) that crashes cp1252 console output.
- A scratch MENTOR_ROOT does not isolate Windows Credential Manager secrets (AI key, TickTick); check the Settings AI/TickTick rows before assuming a test instance is clean.
- Reuse the B1d harness (`qa/b1d_h.py`) by setting its module globals instead of writing a new one.
- MoneyBox is a WinUI control; the source-link test project cannot unit-test it (extracting its logic is an open offer, not a decision).
- A new empty MENTOR_ROOT opens three dialogs at first launch (name welcome, Welcome back, Good morning); dismiss them by name before the first real click.
- Seed scratch data in two steps: first launch creates the schema, kill the app, seed `time_diary` with sqlite3, relaunch; a seeded diary gap triggers a "Welcome back" dialog to skip before driving the UI.
- A QA worktree may start on another branch's commit: `git checkout --detach winui-rebuild` before building, or old code runs.
- The shell wrapper refuses compound commands containing git inside a worktree; run git commands on their own.
- The Diary list is virtualized: maximize, ScrollIntoView on "Select all", then mouse-wheel before counting row checkboxes (only on-screen rows exist in UIA).
- A scratch driver script must kill the app it started in a `finally`; an exception otherwise leaves it running.
- Before fixing a reported UI symptom, reproduce it on the current build in scratch; it may already be gone (G3 vanishing ticks were pre-G3 code).

## Data changes (safe door)
- Any side effect of a bulk change outside the database (e.g. learned keywords in config.json) is recorded with the change, so Undo can reverse exactly that and nothing older.
- Settings boxes that save on LostFocus must be reloaded after an Undo rewrites the same config, or the next Save writes the undone values back.
- Record only what a change newly did: check the prior state first; a helper that returns true when nothing changed over-reports.

## Memory (WinUI)
- Measure memory with cached UIA element references (select/toggle/invoke); full tree walks create automation peers and inflate the figure.
- WinUI native memory behind dropped trees is freed late (GC sees only small wrappers): force a GC before calling growth a leak, and queue a low-priority collect after dropping a big tree.
- A C# IElementFactory held by a native ItemsRepeater is a GC root; if its delegate's closure captures the repeater it leaks forever: hold the builder weakly, the page strongly.
- Clearing a cached page's tree on leave loses its scroll position; save the offset and restore it after layout.
- Watch private bytes as well as working set: Windows trims the working set of an idle app.

## Models
- Model: sonnet for build, checks, corrections and QA, opus only for rare planning (user rule 2026-10-30, global). Focus / key-event work gets a tighter spec and a smaller step, not a bigger model. (History: B1b sonnet needed 5 QA rounds; B1c and B1d opus passed in 1; user still ruled sonnet.)

## Context
- Read `../CONTEXT.md` in full yourself; the project CLAUDE.md no longer auto-loads it.

## QA technique (group QA 2026-10-29)
- Find dialog buttons by automation id, never by the name "Close": that hits the main window's Close and hides the app to the tray.
- Scroll the Diary into view before clicking its filters; use Invoke on "Show N more" links (zero-size rectangle).
- Scratch secrets live only in memory: re-enter the fake key after every relaunch.
- A green unit test of a JSON helper does not prove the in-app path: run a real stub reply through the dialog and read mentor-winui.log (CompactReply serializer failed only in-app).
- Check on-screen rows against the Total row, not only the Total against a reference figure (cent rounding).
- Flaky: ActivityTrackerPendingGapTests.AlreadyAccountedForGapIsNotAskedAboutAgain failed once in a full run, passed alone and on reruns; rerun before treating as red.
- Before every real click, check the foreground window belongs to the app's process; stop if not (6 clicks once landed in the user's mail client).
- Kill a helper by the PID saved at launch, never by name match (the killing command matched itself and ended QA's shell).
- Once a dialog is open, find controls by walking all elements, not the usual name lookup.
- Prove sideways scrolling by scrolling and re-reading the header, not from a screenshot at rest.
- Take progress-line times from the clock, not guesses.
- After any Tab/Shift+Tab test, put focus back in the page before the next step: focus left in the nav list turns typed letters into navigation ("t" opened Today).
- Pick "blank" click points by checking the element under the point, not by an offset from a box (an offset landed on a NumberBox).
- Check every park result against the Esc path; a reference that happens to match (salary Shift+Tab -> nav item) can hide a fallback bug.
- Compact NumberBox spin buttons sit in an unnamed popup; click them by position (top half = up).
- A stale scratch instance holds its MENTOR_INSTANCE_SUFFIX lock and makes a new instance with the same suffix exit at once; use a unique suffix per run.
- Every Settings text/number box needs Esc and blank-area-click exits that release focus (AI cap/Model/Key boxes still failed after G11); cap salary amounts with a visible "too large" message.

## QA technique (G13 2026-10-30)
- A key is stored only by Save; blank click or Esc empties an unsaved key box; Model/cap Enter save only their own box.
- Git Bash: use `cmdkey //list`; compare sorted names, not a hash (order changes per call).
- Dismiss startup dialogs again right before the first real click; confirm the cursor is in the box before typing.
- A PasswordBox cannot be read through UIA: prove it empty by behaviour (Save stores a typed key; a Save leaving "No key" means empty).
- A QA harness that brings the app to the front can steal the desktop user's keystrokes: keep scripts short, revert any box holding text the script did not type.
- NumberBox arrow click: click the box, move the mouse off and back onto the arrow, wait ~0.7 s, click 12 px above (up) or below (down).
- Take each Tab/Shift+Tab expectation from a plain Tab out of the box in the same run, then compare blank-click and Esc paths to it.
- A QA worktree with a changed file that cannot switch commits: add a fresh worktree, do not discard.

## QA technique (G14 2026-10-30)
- A worktree-isolated QA cannot Write/Edit the shared checkout: keep per-run scripts in the scratchpad and import regular/qa helpers via sys.path.
- The Win32 startup message box ignores posted clicks: close it with UIA Invoke on its OK button.
- The live app writes data/ every minute (log :49, WAL :51): a before/after timestamp check of data/ must allow for that rhythm.
- A "blank" click on page text (title, info line) is not a blank click: check the element under the point first (G14 caveat: such a click loses the Tab position).
- Do not poll a background build's output file in a loop; wait for its completion notice.
- Reproduce each ruled item on the current build before changing code; an item may already be built (G14 item 3 was done in G12).

## Mac app (2026-11-29)
- This Mac's Hammerspoon quits an app (matched by name) when its last window closes, unless keep-listed: if close-to-hide fails, read `~/.hammerspoon/init.lua` and the system log (`RECEIVED:(aevt,quit)` names the sender) before blaming code.
- Removing a blanket guard (refusing every quit) exposes what it was masking: re-test close, menu Quit and a system quit request separately.
- Take a Mac app's name from `NSRunningApplication` (localised name, bundle id), never the .NET process name (cut to 15 characters); some titles already carry the app name with a long dash (Firefox).

- Avalonia leaves `ScrollViewer.Padding` out of the scroll range: put the gap on a wrapper inside it.
- Avalonia `Window.Opacity` fades the content only: set the NSWindow alpha, and verify it from the system's window list.
- Testing a port: scroll every page to its end on overflowing data, and try every visual setting and picker button (missed 2026-11-25).
- A compat stand-in must not fake a property: WinUI `Header` mapped to a placeholder vanished once the control had a value. Leave it out so the build flags every use, and check each dialog filled with data (2026-11-30).
- Avalonia: a style cannot override a value written directly in a control's template (calendar sizes, grey sheet): set it in a TemplateApplied handler, and measure the visual tree to confirm.
- Mac: every rebuild is signed ad hoc, so installing it drops the Accessibility permission: install first, then have the user grant it. Check for an open dialog (window list) before restarting the live app.

- 2026-11-30: Avalonia `Window.Opened` fires on every `Show()` (WinUI-ported "once at start" code must guard it). Test window features after close + reopen, not just a fresh start.

- 2026-11-30: Avalonia ItemsRepeater reuses a plain template's element for other items: rows show out of order or twice. Rebuild content on DataContext change, and test lists by comparing row order while scrolling.
- Lazy items of guessed height need scroll anchoring (`RegisterAnchorCandidate`), or scrolling up jumps; test upward scroll at the narrowest width.
- Avalonia centres a stretched control capped by MaxWidth: set HorizontalAlignment Left or drop the cap.

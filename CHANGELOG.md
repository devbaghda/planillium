# Changelog

Newest first. This tracks the WinUI app (`regular/winui/Planillium.App`) — the one app
going forward; the original Python/Tkinter version is retired.

## Unreleased

- **Mac: AnyDesk sessions show the remote PC's name.** The Diary used to say only "AnyDesk"; it now shows the name from AnyDesk's Address Book (the ID when no name is known). Planillium remembers the names, so it also works while the Address Book is closed.
- **Mac: Telegram chats are recognised by name.** The Diary used to show only your account for every chat; it now shows the open chat.
- **Mac: starts hidden at login again.** Only the menu-bar icon appears; the first-ever run still opens the window.
- **Mac: a pop-up opened from the menu-bar icon stays in front.** The main window used to cover it at once, until you clicked the window.
- **Mac: diary search stays on the day shown.** It used to search the whole history by itself; tick "All time" for that.
- **Mac: several missed check-ins can be answered in a row.** "While you were away" comes back with the remaining entries after each one, and shows each away period's times.
- **Mac: saving an edited or split diary row keeps your place** in the list and on the page.
- **Work on a day off or weekend is tracked and counted.** A recurring rest day (such as Sunday) used to record nothing. It now records confident work only, like a manual day off. On-plan minutes on a day off earn points and count in the Reports totals. Off-plan time on a day off is still ignored.
- **Plans: 60 minutes a day per plan.** The plan prompts (new plan, reformat, Replace remaining) now ask for no task over 60 minutes and no more than 60 minutes of tasks on one day. Longer work is split into parts such as "Name (1/3)".
- **Mac: Today and Schedule fit one window.** Each plan is a foldable band with its own scrolling box; the boxes share the window height, and the page scrolls only when they cannot fit. On Today, duration, note and Details sit at the right of each task, and TickTick is one band, folded at first. On Schedule, Day off sits in the day's heading line.
- **Mac: Reports diary rows stay in order while scrolling.** They could appear out of order or repeated.
- **Mac: diary rows no longer double.** Reopening the window from the menu bar started a second tracker, so idle and other time was recorded twice (and a paused tracker restarted).
- **Mac: smaller, cleaner date calendar.** About two-thirds the previous size, all its text the same size as the date box, other months dimmed, no grey blocks, and it opens lined up with the date box.
- **Mac: "Replan all overdue" shows which task each date belongs to.** Task names were missing there; the captions above date pickers and drop-down lists (Reschedule, Add task, diary dialogs, learned rules) are back too.
- **Mac: every page scrolls to its very end.** The last rows (for example today's diary on Reports) are no longer cut off.
- **Mac: the date button shows a calendar icon** instead of a dot over a number.
- **Mac: the Reports pie uses the stronger Windows blue.**
- **Mac: window opacity now makes the window see-through** instead of only washing out its colours.

- **Mac: apps are recognised as on Windows.** Window titles now carry the app's proper name once, so titles with dashes no longer change which app they belong to and your learned rules match. Rows already recorded are unchanged.

- **Mac: screen lock is noticed.** Within seconds of locking, the running session is closed and the time shows as "Screen locked" instead of the app that was in front.

- **Mac: log-out and shut-down are no longer blocked**, and macOS shows the app as "Planillium". Closing the window still only hides it.

- **Mac: calmer overdue tasks.** Titles are normal text colour; only "N days late" is coloured. In dark mode that colour is now a rose.

- **Mac version (new, `regular/avalonia/Planillium.Mac/`).** Planillium now runs on macOS (Apple Silicon) as `Planillium.app`, built with Avalonia and sharing the Windows app's business logic (one copy of every rule). Menu-bar icon (closing the window hides it; Quit stops tracking), macOS notifications, secrets in the Keychain, optional start at login. Windows app unchanged. Build: `tools/build-app.sh`.

- **Mac: Mint and Muted blue colour themes, each in light and dark.** New "Colour theme" choice in Settings > General (independent of Follow macOS / Light / Dark; saved in `data/mac_colour_theme.txt`). Checkboxes, radios, sliders and accent buttons follow the theme accent.
- **Mac: status text colouring.** In "98d late from plan" only "98d late" is red (green for ahead); "from plan" is regular text. Same on the Plans due line ("now 98d later"), the Today overdue caption, and the sidebar balances (red negative, green positive, amber zero); the Reports Total score is coloured like the rows above it.

- **Mac look matches Windows.** Dialogs (Welcome back etc.) and text boxes no longer show Fluent's near-black; buttons are white in light mode; text-box headers are plain grey text, not blue; Light/Dark choice now saves the option you clicked.

- **Manual day off tracks like non-working hours.** On a day you mark as "Day off" the app now records only work your learned rules recognise as on-plan (or paid-tagged), never idle time, and asks no "where were you" question. Marking or un-marking a day off takes effect within about 2 minutes instead of at midnight.

- **Apply rules to history.** Settings > Learned rules has an "Apply to history" button: it shows how many past diary rows the current rules would change, then sets them (rows you marked by hand, idle and day-off rows are left alone). Backed up first and undoable from Change history.

- Backups: besides the newest 5, the first backup of each of the last 14 days is kept, so a burst of backups can no longer push out every older one.

- Tests can no longer touch your real data folder (the test run now always uses its own temporary folder).

- Removed the Activity keywords lists: learned rules are the only way a window is classified (no rule = neutral). Nothing teaches keywords any more.
- Rule words in Russian and Armenian also match when the end of the root changes ("рынок" fires on "рынка").

- Learned rules: a rule word also fires on its word forms ("акт" covers акты, актов).

- Learned rules: a rule can have no words and then covers every window of its app (e.g. AnyDesk is always paid work). It acts at once; a rule with a matching word wins over it.

- **Learned rules, simpler.** A rule's words now match as "any of them" (so "договор, договора" is one rule), words are typed separated by commas, Settings shows one card per app with its rules inside, and you can add a rule by hand ("Add rule"). Filler words, app/brand names, numbers and file extensions are never proposed and are refused when typed. Existing rules keep their words (now "any" instead of "all"); every change is undoable from Change history.

- After hours, a saved rule that carries a paid tag (e.g. Studioshoo) now records the work even when its category is neutral; before, only on-plan rules were recorded.

- **Saved rules act at once.** A learned rule you save now marks activities straight away, in and out of working hours (after hours still only on-plan work, with its tag); the old "10 examples" wait is gone. In Settings the Learned rules list now sits above the Activity keywords boxes, which only apply when no rule matches.

- **Follow-up (2026-11-05).** Reports tables now fit the card (proportional columns; sideways scroll only below a minimum width); Diary rows fill the card with minutes flush right and a wider description; light theme: solid white cards, stronger borders, grey-blue page ground; the Diary page column takes the free width; the sidebar income box now reads FINAL BALANCE (was LOST/EXTRA INCOME).

- **Rules window, Diary and Reports polish (2026-11-05).** (1) Learned rules: each has an Edit button (words — any number —, category, tag; undoable from Change history) and the list scrolls in a fixed window; proposed rules can now use up to 5 words. (2) The Diary's App filter and App column show the app opened just before a dialog window instead of the dialog's title. (3) The idle dialog remembers the category you gave each answer and pre-selects it next time; the idle chips and the Edit/Split suggestions follow the last 60 days (same-category first). (4) Diary rows no longer leave an empty strip at the right. (5) Reports tables: fixed column widths, numbers right-aligned.

**Features**
- **Reports money columns, Diary toolbar, apps pie (2026-11-05).** (1) The Day/Week/Month/Year tables now end with Paid hours, Unearned income, Paid-work income and Balance (replacing "Income lost/gained" and "Of which paid work"); Balance = Unearned + Paid-work to the cent and the first column is narrower so nothing scrolls sideways. (2) The Diary's filter and mark rows no longer scroll sideways: filters share one row, "Clear filters" is visible again, and one "Set category" menu (incl. Paid) and one "Set tag" menu replace the nine mark buttons. (3) The "All apps" pie is a donut with the total in the middle and a share bar in each legend row.
- **Paid work after hours, and adding entries by hand (G9c).** (1) A learned rule can now also carry a tag (for example Studioshoo): when you mark ticked rows with a paid tag, Planillium offers "app + words -> tag" in the same rule dialog, and Settings > Activity keywords shows the tag. After working hours, a confident rule that marks activity on-plan and carries a tag records it with that tag, so it counts in "Of which paid work", in income and in points; a confident rule that marks it neutral still records nothing. (2) The Diary has an "Add entry" button: date, start, end, category, optional tag and note, any time of day. Any overlap with an existing entry is refused and the message names the clashing entry; entries that only touch are fine. Each addition saves a backup first and can be undone from the message bar or Settings > Change history. (3) Fixed: when two backups were made in the same second, the newest could be deleted first when old backups were pruned.
- **Learned rules (G9b).** When you tick rows in the Diary and mark them, Planillium can offer a rule: an app plus words from its window title, with the number of examples and a range. You confirm it (and can edit the words). A rule acts by itself only after at least 10 examples with a safe margin (85% or better); until then it only suggests in the Diary, with an Accept button (backup and Undo as for any bulk change). The most specific matching rule wins; with no rule the keyword lists work as before. After working hours nothing is recorded, except activity a confident rule marks as on-plan work. Settings > Activity keywords lists the rules (searchable; Delete asks first and can be undone from Change history). The Diary has a new "Rule status" filter. Learning uses your whole history; the counts are kept after 90-day-old rows are pruned.
- **User rulings (G14).** (1) Test copies only: a run whose MENTOR_ROOT names a folder that does not exist refuses to start with a message naming the folder; it no longer falls back to the real data folder. (2) Reports (all periods): table headers of two or more words are written on two lines ("Income / lost/gained", "Of which / paid work"), so every header is readable in full at the default window size. (3) Settings -> Income: "Amount is too large" now shows under the box while you type an amount above €100 000 (also in the "New payable tag" line); nothing is saved until you leave the box, which then shows the saved amount again. The "Amount is too large ... the saved amount was kept" line disappears once the cursor goes into another box. Enter in the AI cap or Model box already saves and leaves the box (unchanged).
- **Settings Esc, salary ceiling, Reports cents (G12).** (1) Esc in any Settings box (AI cap, Model, API key, your name, hours, reminders, scoring, keywords) puts the saved value back, removes the message about what you typed and takes the cursor out of the box; clicking an empty part of the page also leaves the box and saves as before. The AI cap and the model now also save when you leave their box or press Enter; a blank click never leaves the cursor in another box (it went to the API key box). After leaving a box by Esc or a blank click, Tab and Shift+Tab carry on from that box; Esc in the "New payable tag" line no longer moves the cursor to the section list. (2) Previous salary and payable-tag amounts above €100 000 a month are refused with "Amount is too large"; nothing is saved (999 999 999 € was saved silently before). (3) Reports: a week's paid-work and income figures are the same to the cent in Week, Month and Year (the Month and Year rows could be a cent off).
- **Fixes from the end-of-group check (G11).** (1) Ask Claude in Replace remaining and Add plan now turns Claude's compact reply into the plan preview; before, every reply ended in "Something went wrong talking to the AI service". (2) Reports (Week, Month, Year): each money cell is shown to the cent and the Total row is the sum of the rows as shown, so the rows always add up to the Total (it could be a cent off before). (3) A payable tag that is also one of the diary tags (or differs only in capital letters) is listed once in the Diary tag filter, with one Mark button. (4) Diary App filter: rows titled "- Telegram" or "– Telegram" (Telegram with no chat name) are counted under Telegram, not "Other". (5) Settings → AI cap: "-5" now says the cap must be more than 0 (it said "must be a number"); once you change the text after a refused Save, the old message disappears; the spend line uses the same euro format as the rest of the app (€0,00) and updates as soon as an AI call is answered. (6) Test copies only: a scratch run (MENTOR_ROOT set, Debug build) never touches Windows Credential Manager, even with a mistyped folder, and can be given a fake AI key in the environment variable PLANILLIUM_SCRATCH_AI_KEY (kept in memory only).
- **Monthly AI cost cap (G9a).** Settings -> AI has a "Monthly AI cap (EUR)" box (default 5) and a line "Spent this month (an estimate)". When the month's spend reaches the cap, Ask Claude, Add plan, Replace remaining and Test connection refuse before sending anything, with a message that says the cap was reached, how much was spent and that it can be raised in Settings -> AI; nothing is lost and the rest of the app works. A new calendar month starts at zero. The spend is an estimate (the AI service reports usage, not money): tokens times a fixed price, slightly on the high side. An empty, negative, zero or non-numeric cap is refused with a message and nothing is saved.
- **Telegram chats with a dash in the name (G9a).** A Telegram chat called e.g. "Team - Sales" is now one chat in the Diary's App/Page columns, filters and search (it used to be cut at the dash and the row filed under the wrong app). Chat names are shown as before.
- **Today dot in the sidebar (G6).** The "Today" item in the left sidebar shows a dot only while the Today page's overdue banner would show (same overdue count), on every page. It disappears at once when the last overdue task is dealt with and appears when a task becomes overdue (plan change, midnight rollover), no restart needed.
- **Diary App filter: "Other"; Ask Claude faster; start-with-Windows guard (G10).** (1) In the Diary's App filter, entries that are only a window title with no dash (e.g. "74% complete", "Add a device") are grouped into one entry "Other" (listed last); choosing it shows exactly those rows; real program names, Telegram and the "-" entry stay as before. The rows themselves still show their full text. (2) Ask Claude now asks for, and receives, a compact one-line reply (no written briefing, short keys, no indentation) and the app expands it to the same plan as before, so the reply box, preview and apply are unchanged; roughly 40% fewer characters for the plan itself, plus no prose briefing. A reply not in the compact form is refused with a message and nothing is changed. Copy-the-prompt-yourself, loading a .json file, the 4-minute limit and Cancel are unchanged. (3) A test copy of the app (scratch data folder) no longer reads, writes or deletes the real "start with Windows" setting; a normal run is unchanged.
- **Bulk marking, round 3 (G3).** When a category mark on ticked rows teaches activity keywords, idle rows are skipped, so "idle" is never learned as a keyword. The mark itself still applies to idle rows, and Undo has nothing to forget for them.
- **Bulk marking, round 2 (G3).** Undo of a category mark now also forgets the activity keywords that mark newly taught (only those; keywords you had before stay, and one you changed since is left alone); the message says so. A category mark teaches keywords only when you ticked the rows; marking all filter matches teaches none. Undo from Settings > Change history says how many keywords it will forget. Settings > Change history now notes that each backup is a full copy of your data, including the full window titles of your diary.
- **Diary bulk marking with confirm, backup and Undo (G3).** The Mark buttons (category and tag) now act on every row matching the current filters and search, not only the rows loaded on screen; with rows ticked they act on the ticked rows only. Each button shows how many rows that is, e.g. "Mark off-plan (2 401)". Before anything is written, a dialog lists rows with no value (will be filled), rows with another value (will be overwritten), rows already that value (unchanged) and the total that will change, with "Mark N rows" / Cancel; Cancel writes nothing. A dated backup of the database is saved first (data/backups, the last 5 kept). Afterwards a message "Marked N rows as X" offers Undo; Settings has a new "Change history" section with the last 20 bulk changes (kept 30 days), each with Undo. Undo puts back each row's exact old value; rows edited, split, re-marked or deleted since are skipped and counted. Ticks now stay after marking and when you leave and reopen the Diary. Settings' "Clear" actions also delete the backups (and the diary ones the change history).
- **Memory use cut (G5).** With a long history (tested with 9 300 diary rows on a scratch copy), the app now uses about 60-90 MB instead of growing to 200-350 MB; Reports opens at about 63 MB instead of 115-134 MB, and "Show all" in the diary is instant at about 70 MB (it used to climb past 800 MB and hang). Nothing on screen changed: same rows, totals, filters and "Showing N of M"; Reports keeps your scroll position when you come back to it.
- **Ask Claude: 4-minute wait and a Cancel button (G4b).** Replace remaining and Add plan now wait up to 4 minutes for Claude's reply (was 2); the reply is shown the moment it arrives. The waiting line says "it gives up after 4 minutes" and the timeout message names the same limit - both come from one setting in the code. The button beside the live counter is now simply "Cancel": it stops the wait at once, uses no reply, applies nothing and returns the dialog to ready (the counter keeps "Stopped after m:ss").
- **Ask Claude: waiting counter and live progress (G4).** While Claude is answering in Replace remaining or Add plan, the dialog shows "Waiting m:ss", counting up live, and, once Claude starts writing, "Claude is writing the reply: N tasks so far". When the reply arrives, fails or you press Cancel request, the counter stops and stays as one line ("Waited 1:42 — Claude answered.", "Stopped after 0:40 — request cancelled."). The reply itself, the preview and what Claude is asked are unchanged. Measured: almost all of the wait is Claude writing the long reply (a 31-task rewrite is about 25 000 characters); the app's own part is about 0.2 s.
- **Diary browsing (G2).** Every diary filter (Category, App, Page, Tag) now starts with a "-" entry that shows the rows with no value for that field (never categorized, no tag, no page, no app). The search box has a field chooser beside it: All fields (default, as before), App, Page, Description, Category or Tag. Under the list, "Show 50 more" is joined by 100 / 500 / 1000 and "Show all", with a "Showing N of M" count. Search and All-time results are no longer cut off at 300 rows.
- **Reports: money figures are now table columns (B1i).** The Score card and the "Income lost or gained / Of which paid work" card row above the table are gone on all four periods. The summary table has two new last columns, "Income lost/gained" and "Of which paid work" (EUR; the income column is red/green as before, the paid-work column is light green): one value per row (Day and Week per day, Month per week, Year per month), and the Total row shows the period figure the cards used to show. How income, earnings and score are calculated is unchanged.
- **Reports: duplicate money cards removed (B1e).** In every period (Today, This week, This month, This year) the large "Unearned income" and "Earnings from paid work" cards are gone; the Score card is followed directly by the "Income lost or gained" / "Of which paid work" row and then the table. The figures themselves are unchanged. The hourly-value line and the per-tag earnings breakdown that sat on those cards are no longer shown on the page.
- **Settings -> Income: Esc in a saved money box (B1h).** In the previous-salary box and every payable-tag box, Esc now throws away what was typed (a new amount, an emptied box, letters, spaces or a minus), shows the saved amount again and takes the cursor out of the box. Nothing is saved. The "New payable tag" line keeps its own Esc (clears the line).
- **Settings -> Income: input fixes (B1d).** The "New payable tag" line no longer adds a tag with an empty, zero or non-numeric amount: nothing is added and a red message says why, under the line; its amount box now starts empty instead of "0". Tab out of the amount box keeps what you typed. After clicking Add the cursor leaves the line. A click anywhere never puts the cursor in the salary box. Removing a minus from "-500 123" now shows the correct "= €/h" figure instead of "= —/h". A refusal or a typed minus clears an old "Saved.". Leaving the salary or a payable-tag box empty (or a tag at 0) puts the saved amount back and says so, so the box never disagrees with what is stored.
- **Settings -> Income: Enter and the cursor (B1c).** Enter in a money box saves it and takes the cursor out of the box; Enter in the "New payable tag" name or amount box adds the tag exactly like the Add button. Leaving a box never sends the cursor to the salary box, and Tab after Enter carries on from the box you left. A typed minus now stays in the box ("-500"): a red "Amounts can't be negative." message with an error icon stays under the box until the minus is gone, and nothing is saved (or added) meanwhile.
- **Money boxes in Settings -> Income save when you leave them or press Enter**, not on every keystroke. Clicking a heading no longer leaves typing focus in a money box. Typing a minus sign shows "Amounts can't be negative." instead of silently dropping it (superseded by B1c above: the minus now stays in the box).
- **Reports show the money in EUR per period.** A strip above the income card shows the lost/gained-income figure and, beside it, the part of it earned from paid work, for Today / This week / This month / This year.
- **Money boxes in Settings → Income** group thousands as you type (2 925, 14 000) and have no up/down arrows. A comma is the decimal; a dot followed by exactly three digits counts as thousands (14.000 = 14 000). Previous salary now sits in the same layout as a payable tag, with its "= €x,xx/h" readout. Esc or a click elsewhere leaves the "New payable tag" line.
- **Off-plan insight wording:** "Try blocking distracting apps and activities during working hours."
- **Ask Claude (AI layer).** Settings → AI takes an Anthropic API key (stored encrypted by Windows, never in config.json, the database, the repo or the installer). With a key, Replace remaining and Add plan get an "Ask Claude" button that sends the prompt and fills in the reply — no copy/paste; the preview/Import step still decides. No key, or a failed call, leaves the manual screens exactly as before. Replace remaining also lists tasks in full in the prompt and has an optional "Words that must be gone" check in the preview.
- **Replace remaining tasks.** On a plan's card, "Replace remaining…" keeps every task you've ticked done and swaps the rest for a new list from Claude (copy the prompt, paste the reply, preview, confirm). The plan's finish date, Day X of Y and the sidebar "late from plan" figure all follow the new length.
- **Payable tags.** Time tagged Studioshoo (or any payable tag you add in Settings → Income) counts as paid work at its monthly rate ÷ 168 h. It reduces the unearned-income figure and has its own Earnings block in Reports.
- **Time by app is now a pie.** One slice per app (the eight biggest, the rest folded into "Other");
  click a slice or its name to turn it into a pie of what's inside — the pages of that app, or the
  apps inside "Other" — with a Back link.
- **Diary filters are multi-select.** Category, App, Page and Tag are now tick-lists, so you can
  show e.g. Chrome and Telegram together. The button names what's ticked.
- **Insights show EUR next to hours**, and the off-plan ratio is now measured against on-plan +
  neutral time (it used to be on-plan only).
- **Plan tasks earn money back.** On days you're counted as losing income, finishing plan tasks
  credits that day's rate in proportion (3 of 4 done → 75%). Applies to the sidebar figure and
  every Reports period, history included.
- **Lost-earnings counter.** Set a potential monthly income in Settings and Planillium tracks what
  off-plan time is actually costing you: a running LOST INCOME figure in the sidebar, and an
  UNEARNED/EXTRA INCOME card on Reports scoped to whichever period you've selected (today/this
  week/this month/this year), including a per-off-plan-hour rate so the cost reads the same at any
  zoom level. Each row in Top Distractions now also shows its own EUR cost next to its hours,
  using that same per-hour rate.

**Fixes**
- **Test copies can no longer reach your real AI key or TickTick account (G7).** A copy of the app started on a scratch data folder (Debug build with MENTOR_ROOT, as used for testing) no longer reads, overwrites or deletes the real AI key or TickTick secret and tokens stored in Windows; anything saved there is kept in memory until the copy closes. Its AI calls go only to a local test server (PLANILLIUM_AI_BASE_URL) or are refused with a message, and TickTick connect/sync is refused with a message. The normal app is unchanged.
- **Plans page cards no longer crowd the plan name.** The plan text now has the full card width; "Briefing", "Excluded days…" and "Teach on-plan apps…" moved under a "More" menu beside "+ Add task", "Replace remaining…" and "Archive".
- **Euro figures were several times too high.** An hour of work is now valued at your monthly income
  ÷ 168 h (≈ €16 at €2,700) instead of spreading every calendar day over the off-plan hours.
  Top Distractions and the income card use it.
- **Top Distractions columns line up.** Hours and EUR now sit in fixed, right-aligned columns.
- **The "you were away" dialog shows the date** as well as the times (both dates if it crossed midnight).
- **Working in Planillium could be logged as an absence.** Saving Settings or re-categorising a diary
  row restarted the activity tracker from the last saved diary row, so the next check saw a fake
  gap and asked "where were you?". It now resumes from the last real check.
- **Diary times ran hours ahead of the real clock after a timezone change while the app stayed
  open.** Planillium read the timezone once at launch, so after travelling (or a daylight-saving
  switch) every new diary row kept the old zone's time until the app was restarted. It now notices
  the change within a minute and moves any in-progress session, idle timer and alert timers with
  the clock, so nothing is mistaken for a long sleep or written backwards.
- **Reports' Insights panel always said "this week" in its sentences, even when the header above
  it said This Month or This Year.** The numbers themselves were always correct for whatever
  period you had selected — only the wording lagged, so a real year's worth of off-plan time could
  read as a week's. The sentences now say today/this week/this month/this year to match whatever
  you've selected.
- **The diary list needed sideways scrolling to reach Edit/Split whenever you searched or turned
  on "All time"** — filtering to a specific day usually fit fine, which is why this was easy to
  miss. Diary columns are tightened so the row fits either way; long values still show their full
  text on hover, the same as before.
- **Changing your working hours in Settings could silently get discarded if anything else on the
  page had a problem.** Settings saved the whole page as one all-or-nothing block, so an invalid
  value in a completely unrelated field (a reminder timer, an idle threshold) quietly threw away
  a correct, already-typed working-hours change with no message explaining why the day still
  started at the old time. Working hours (and the evening-review time) now save the instant
  they're valid, independently of everything else on the page — if something else does need
  fixing, you're told exactly what and your working-hours change is kept either way.
- Splitting a time-of-absence entry into several activities: the popup's fields ran outside its
  own visible edges, and the "recently used" suggestions could only be picked through a dropdown
  rather than a single click. Both fixed — the dialog is now sized to fit its own content, and
  your most common descriptions show as one-tap buttons above the fields (same as the
  single-entry edit dialog already offered, extended here to whichever row you're currently
  filling in).
- Same popup, follow-up: it still made you scroll sideways to see the rest of a row even though
  the dialog had already been widened to fit. The popup is wider again and the row no longer
  scrolls at all — everything is visible at once.
- **A day's score could get permanently stuck at whatever it happened to be the moment you first
  edited a diary entry that morning** — instead of the real total it earned by the time you
  actually reviewed the day. Editing a diary entry's category (or splitting one, or bulk-marking
  several) recomputes that day's score as a side effect, same as it always has for a past day —
  but for *today*, that early recompute then blocked the evening review from ever crediting the
  rest of the day's work, silently. The evening review now always gives today's score the final
  word, overwriting whatever an earlier edit left behind, the same way it's always been able to
  correct a past day. Found while checking the sidebar balance for correctness — one real day's
  score (2026-08-07) had frozen at 0 by 08:40am despite real on-plan time tracked afterward; that
  stale ledger entry was cleared (with your confirmation) so tonight's review scores it properly.
  The day before (2026-08-06) had the same problem already locked in as a past day — the real
  formula gave 31 for that day's final data, not the 0 sitting in the ledger; corrected (with your
  confirmation) directly, since a past day never gets automatically re-touched.
- Four dialogs (evening review, buy/spend, split-diary, idle-return's split mode) could, in
  principle, submit through a disabled "confirm" button by pressing Enter — a WinUI quirk where
  the default button can still fire on Enter even while it's shown disabled. Each now also
  double-checks its own conditions right before writing anything, so an early/invalid submission
  can't sneak through regardless of how it was triggered.
- **The test suite was silently running against the real database instead of an isolated copy
  whenever run with `dotnet test -c Release`.** Test isolation (TestRootFixture's MENTOR_ROOT
  override) only compiled in under a `#if DEBUG` check, on the assumption tests always build
  Debug — a Release run recompiles the same source file with DEBUG undefined, so the override
  silently never existed and every test wrote real rows into `data/progress.db`. Left 112 orphaned
  rows behind under fake test plan ids (78 in task_overrides, 14 in task_completions, 20 in
  plan_days_off) — deleted, after backup and your confirmation naming the exact tables and counts;
  none were ever read by the real app since no real plan uses those ids. `score_ledger` isn't
  plan-scoped, so a test crediting/recalculating "today" could in principle have overwritten a
  real day's ledger row too — not retroactively auditable, since a test-derived score and a real
  one look identical after the fact. Fixed: the override now also requires a `PLANILLIUM_TESTS`
  constant the test project defines unconditionally (both configurations), so isolation no longer
  depends on which configuration `dotnet test` happens to build.
  **Found a second batch the same bug left behind**: the diary itself — 42 fake `time_diary` rows
  (literal `TestWindow`/`test-window-<guid>` windows, `idle-split-`/`idle-single-<guid>`
  descriptions, and one row with an outright invalid category, `some_future_category`) across
  2026-08-07 and 2026-08-13, visible directly in the Diary list. Backed up and deleted after
  confirmation naming the exact table and count; the one genuine row sharing a date with them
  (a real detected "unaccounted time" gap) was left alone.
- **The diary list's horizontal scrollbar was permanently visible, on any window, regardless of
  content.** Its width constant (`DiaryListWidth`) was set for the App/Page column split
  (2026-07-23) and never revisited when the Tag column was added later (2026-08-07) — so the row's
  real natural width had quietly outgrown the page's own max content width, which is what actually
  forced the scrollbar to always engage rather than only on a narrow window as intended. Recomputed
  `DiaryListWidth` to match, narrowed the Page and Details columns (both already truncate long text
  with "…" and a tooltip — narrowing just makes that the common case instead of the rare one), and
  switched the scroller back from permanently-shown to auto-hide-when-not-needed.

**New**
- Schedule's per-plan task lists can now be collapsed — click a plan's header (or press Enter/
  Space on it) to hide its day cards and click again to bring them back, so a plan you're not
  focused on right now doesn't take up scroll space.
- The "Add Plan" dialog now shows a live preview right above the fields — just the sentence(s) from
  the actual prompt that use each field, e.g. "I need to become functional in [Skill you want to
  learn] as fast as possible." — with each blank shown in muted italics until you type into it, then
  filled in, bold. Previously the only guidance was a placeholder hint that vanished once you
  started typing, so there was no way to see how your answer would actually read inside the prompt
  until after generating it. Switching mode (Learn a skill / Achieve a goal / Format my own plan)
  updates the preview to that mode's own wording. The dialog is also wider now (it was quietly
  capped narrower than it asked to be, clipping the preview's text off the edge instead of wrapping
  it).
- You can now keep three active plans at once instead of two. Everywhere that number showed up
  (the "Add Plan" limit dialog, the Start/Restore button tooltips, the manual, the README) reads
  it from one place, so nothing else needed to change to raise it.
- The Reports score card now also shows how many days you've manually marked off (Schedule's "Day
  off" button) — following the Day/Week/Month/Year selector exactly like everything else on the
  card, not a fixed number. Deliberately excludes a plan's recurring weekly rest days (e.g. a plan
  with Saturdays/Sundays off) — only dates explicitly marked off count, matching "added by me
  manually." A date marked off on more than one plan still counts once.
- Diary entries can now carry a second, optional tag — Routine, Documents, Studioshoo, Selfdev, or
  Procrastination — alongside the existing on-plan/off-plan/neutral/paid/idle category. It has no
  effect on score or streaks; it's purely a finer breakdown for your own reading, e.g. telling apart
  *why* something was off-plan. Set it in Edit or Split (each split piece can carry its own), shows
  in its own column on the diary row (moved out of the duration/description column, where it was
  easy to miss), and there's a new Tag filter alongside Category/App/Page in the diary's filter row.
  Select several rows and a second toolbar row — "Mark Routine," "Mark Documents," … "Clear tag" —
  bulk-tags (or un-tags) all of them at once, the same way the existing Mark on-plan/off-plan/
  neutral buttons already bulk-recategorize; the two rows are independent, each only ever touches
  its own axis.
- The "welcome back" idle-return prompt now has its own Category and Tag fields, in both the
  single-answer form and each row of "split it" — previously the category was silently guessed from
  whatever you typed with no way to see or correct the guess, and tag wasn't offered here at all.
  A chip still fills in the description with one click, but no longer submits immediately — it
  leaves you a moment to check or change the category/tag before confirming with "Log it."
- Your working hours are now also the diary's tracking window. Activity is recorded between
  "Work start" and "Work end" and nowhere else. Previously the diary ran on a fixed 06:00–20:00
  built into the app, unrelated to your working hours and impossible to change — so moving your
  working day to 08:00 left every morning from 06:00 still being logged, and counted against you
  as unaccounted time. One pair of hours now controls both.
- The summary table on Reports now has a column for every category your time is sorted into —
  on-plan, off-plan, neutral, paid and idle — on all four period views, and each row ends with its
  own total across all five. It also ends with a Total row summing every column, so the table
  reads both ways without adding anything up by hand.
  **Read the Total column with fresh eyes: it now means all the time tracked, not on-plan plus
  off-plan.** It will be a much larger number than before — neutral time (everything that is
  neither productive nor a distraction, sleep included) is usually the biggest share of a day, and
  it was simply not shown anywhere in this table until now. The on-plan and off-plan columns are
  unchanged, as is your score.
- Today, Schedule and Plans now hold a fixed content width, the same way Reports already did.
  Previously each centered its content with a plain max-width, which doesn't actually fix the
  width — it only caps it, so the column's real width tracked whatever happened to be on screen
  and visibly shifted left/right as content changed. All four pages (plus Settings, on its own
  different layout) now hold still.
- Rescheduling a not-yet-due task to a different day now closes the day it leaves behind — every
  later task shifts back one to fill it, the same compaction "Move to today" already did — instead
  of leaving that day sitting empty in the Schedule view. Rescheduling still pushes whatever's
  already on the target day forward so the two never double up; an overdue task's own (already
  past) day is never compacted, since pulling a future task backward across today would quietly
  make it overdue too.
- Fixed a bug where the evening review could ask "where have you been?" for a stretch you were
  actually at your computer for the whole time, if you'd been continuously active in one app
  right up to review time. Answering it (or letting it default to "unaccounted time") then got
  duplicated a few minutes later when that ongoing activity finally got written to the diary
  normally — the same stretch recorded twice. A second cause of the same symptom: opening the
  "Evening review" preview button on Today more than once in an evening could re-ask about, and
  re-log, a gap the first click had already covered. Both are fixed at the source, in the same
  check that decides whether there's anything to ask about.
- The Month and Year summary tables now also show Tasks and Score per row, which only the Day and
  Week views had. The Total row sums both as well, so the table's score total is the same figure as
  the score card above it — the two are now computed from one shared pass over the period rather
  than two that happened to agree.
- Times on Reports read as decimal hours: "5,5 h" instead of "5h 30m", everywhere on the page
  except the diary at the bottom, which keeps hours and minutes because a diary entry is a clock
  event rather than a quantity you add up. Each figure rounds to one decimal on its own, so a
  column of rows can differ from its total by 0,1 — the total is the exact one.
- On a narrow window the summary table now scrolls sideways inside its card. Before this it simply
  lost its right-hand columns — with the table at ten columns, the Score column was invisible at
  the smallest window size the app allows, with nothing to indicate it existed.
- Neutral, paid and idle time was also missing from the Month and Year views for a second reason:
  those two only ever read on-plan and off-plan out of the stored daily summaries, even though all
  five have been recorded there since that table existed. Older months now show their full
  breakdown too, not just the two categories.
- The exported HTML and CSV reports gained the same columns, in the same order as the screen.
- Every scoring rule is now editable, in a new SCORING section in Settings: points per task
  completed, per extra task the same day, per task missed, per hour on-plan and off-plan, the
  streak and weekly-comeback bonuses, the worst a single day can score, how many days an overdue
  task keeps costing you, the flat fee for replanning all overdue work, where a "great day"
  starts, and the comeback window. Five of these were previously fixed in the app with no way to
  change them; the rest were editable only by hand-editing `config.json`. All keep their existing
  values, so nothing scores differently until you change something.
- When you use the "Add Plan" wizard's Claude prompt, it now also asks Claude to list the
  specific apps/tools/websites each day's task actually needs (e.g. "VS Code", "Anki", "Chrome -
  Coursera") — right after you import the plan, those get taught to the same on-plan activity
  list Settings' ACTIVITY KEYWORDS section edits by hand, so time you spend in them starts
  counting as on-plan automatically instead of you having to add each one yourself later. A short
  confirmation shows what was learned (with a reminder you can edit or remove any of it in
  Settings), and a task's own "Details" popup now shows its tools list too.
- A plan you already had active before this feature existed can get the same treatment: add a
  "tools" list to its tasks (by hand-editing the plan file, or asking Claude to add one) and a
  new "Teach on-plan apps…" button appears on that plan's card on the Plans page — click it
  anytime to run the same teaching step a fresh import would have done automatically.
- Editing or splitting a diary entry now suggests your most commonly used past descriptions as
  you type, instead of requiring you to type the same recurring ones (like "lunch" or "dog walk")
  in by hand every time.

**Changed**
- Settings is now seven sections (General, Hours & reminders, Scoring, Activity keywords,
  Idle-answer library, TickTick, Data) picked from a menu down the right-hand side, instead of one
  long scroll. Each menu entry shows a summary of what's inside it — your hours, how many keywords
  are in each list, whether TickTick is connected — so the menu doubles as an overview and you go
  straight to whatever you're changing. The page keeps the same shape whichever section you're on:
  switching swaps the contents without anything else moving or resizing, and Settings reopens on
  the section you used last. Whether tracking is running, and the result of your last save, stay
  visible on every section.
- Everything on the Reports page above the diary now lines up on one vertical axis. The summary
  table's figures used to start ~54px to the left of the bars in the two sections below it, and
  the indented rows you get by expanding an app under "Time by app" were off by a further 18px —
  so the page had three different left edges for what is the same kind of column. They now share
  one, and switching between Week and Month no longer shifts the figures sideways either (those
  two tables had different label widths).
- Two settings were renamed to fit: "Warn if tasks open, before day ends (hrs)" is now "Warn
  before day ends (hrs)", and the idle-answer columns are headed "On-plan"/"Off-plan"/"Neutral"
  rather than "Counts as on-plan" and so on. Same settings, same values — only the labels are
  shorter, so they can't get cut off on a narrow window.
- On Reports, everything above the diary now follows the Day/Week/Month/Year selector. The score
  card was always showing today no matter what you'd picked, and the insights underneath were
  always calculated from this week. The card now reads "SCORE EARNED — THIS MONTH" (and so on)
  with that period's tasks and hours, and the insights describe the same period as the rest of
  the page. The diary section below is unchanged — it still works one day at a time.
- "Day X of Y" on Today, Plans and Schedule now counts how far you've actually got rather than
  how many days have passed. It stops at the earliest day still holding unfinished work — miss
  day 10's task and tomorrow still reads "Day 10" — and only moves once nothing is left behind
  it. Reschedule a task you've decided to skip and the counter carries on as normal. A 28-day
  plan you're running late on now reads "Day 27 of 28" instead of an impossible "Day 30 of 28";
  how late you are is still reported by the overdue list and the "Xd late from plan" figure.

**Fixes**
- Leaving the app open on the Reports page overnight left the diary section pinned to yesterday's
  date while the rest of the page had moved on to today. It now rolls onto the new day by itself
  — unless you'd deliberately navigated to a past day, which still stays put.
- Diary rows for idle time (or anything else with no detected app page) now show what you typed
  when answering "what were you doing" in the Page column instead of a bare "—", instead of
  burying your answer in quotes next to the duration. Also removed the parentheses that used to
  wrap every entry's duration ("(12m)" → "12m"). Entries that already have a real detected page
  (like a Chrome tab's site) are unaffected — a manually added note there still shows alongside
  the duration as before.
- The Diary's Category, App, and Page filters (plus the search box) now narrow each other
  instead of acting independently — e.g. picking a Category of "Off-plan" now shrinks the App
  dropdown down to only the apps that actually have off-plan entries, instead of still listing
  every app that appeared that day regardless of category. The list of matching entries itself
  was already correct; only the dropdowns' own option lists were failing to narrow.
- The "Split diary entry" dialog's "+ Add activity" button did nothing when clicked — it had
  looked clickable but was never actually wired up to add a row, so a split was stuck at exactly
  the two starting rows no matter how many times you pressed it. It now adds a new row each time,
  the same way the equivalent button in the "welcome back" idle-return dialog already did.
- Teaching an on-plan/off-plan keyword automatically (marking a diary entry, or importing a
  plan's tools list) now refuses a bare browser name by itself (just "Chrome", "Edge", etc.) —
  a browser hosts both on-plan and off-plan content depending on the tab, so teaching the whole
  browser as one category would have silently misclassified everything in it going forward. Use
  a specific site instead (e.g. "Chrome - LinkedIn" vs. "Chrome - Synology"); typing directly into
  Settings' ACTIVITY KEYWORDS boxes is unaffected, since that's a deliberate manual edit rather
  than an automatic guess.
- The Reports page's content area was capped narrower than the window actually had room for, so
  the Diary section's "Split" button needed horizontal scrolling to reach even on a wide window
  with empty space on both sides. Widened the content column to fit the Diary section without
  scrolling, without changing how any other Reports section is laid out.
- The Diary's "Show more" link used to reveal every remaining hidden row in one click — on a
  busy day or a wide search that could mean hundreds of rows appearing at once. It now reveals
  50 at a time, re-showing the link (with an updated count) if more are still hidden.
- Fixed a same-day regression in the fix above: while viewing "today" or "All time" with no
  search text, the Diary quietly redraws itself every 30 seconds to pick up newly-tracked
  activity — that redraw was forgetting how far you'd clicked "Show more" and silently snapping
  back to the first 40 rows. It now remembers where you left it and only resets to the default
  when you actually change what you're looking at (a different day, search, or filter).
- The "While you were away" recap you get when reopening the app (instead of clicking the
  notification itself) told you to "click to log where you were" or "click to see today's plan"
  — but there was nothing to actually click; it was just a read-out of what the notification had
  said, with a single "Close" button. Missing a check-in notification and then opening the app
  normally used to be a dead end. Recap items that came from a real prompt (welcome-back check-in,
  morning kickoff, evening review) now carry a real button that opens that same prompt, exactly
  as if you'd clicked the original notification.
- The Diary's per-entry "Edit" and "Split" buttons were unreachable — not just hard to find,
  genuinely impossible to reach no matter how you scrolled, because a rounded-corner container
  a few layers up was silently clipping them out of existence instead of just visually hiding
  them off to the side. Fixed the underlying layout so that container is actually wide enough
  for what's inside it, and made the scrollbar next to the diary list stay visible instead of
  only appearing on hover, so it's obvious there's more to scroll to.
- The Diary could appear to start the day whenever you first touched the PC that morning
  instead of at the configured 06:00 start — if you woke the PC from sleep and the "welcome
  back, where were you?" check-in was missed or dismissed, that whole stretch used to vanish
  permanently instead of showing up as unaccounted time. It's now logged the moment the gap is
  detected, the same as it always used to be — answering the check-in (if you do) just fills in
  the real description instead of leaving it blank, rather than the two ever creating duplicate
  entries.
- Fixed the app being completely unable to start (crashing instantly, every time, including at
  Windows startup) — caused by a 2026-07-24 security hardening change that, on this machine,
  broke the app's ability to load its own bundled display components at all. The change had
  looked safe and passed every automated check at the time, but nothing had actually restarted
  the app since, so the problem stayed invisible for three days until the next real restart
  exposed it. Reverted the change; the underlying concern it was meant to address didn't apply
  to this app in the first place, so nothing is lost by removing it.
- The Today and Schedule pages no longer get stuck showing yesterday if you leave the app open
  overnight without switching pages — they used to only pick up the new day when you navigated
  away and back, since nothing was watching for midnight to actually pass while they stayed on
  screen. The Plans and Reports pages had the identical problem and are now covered too. If a
  task note happens to be open and unsaved right when the day rolls over, the automatic refresh
  now waits rather than silently discarding it, and Schedule no longer snaps back to today's row
  out from under you if you were deliberately looking at a different day.
- Screen readers can now tell which task a "Details" link belongs to, and which plan each of the
  Plans page's per-card buttons (Add task/Excluded days/Briefing/Archive) act on — previously
  every one of these sounded identical when read aloud.
- The automatic once-a-day cleanup of old activity history now compacts the database file after
  deleting old rows, matching the manual "Clear" buttons — previously "deleted" window-title
  content could still linger, recoverable, in the raw database file. It now also cleans up the
  database's write-ahead-log file so nothing lingers there either.
- Task notes now survive being interrupted mid-edit no matter what causes the page to redraw
  (checking off a different task, the automatic midnight refresh, anything else) — previously
  only the midnight case was protected, so ticking off one task's checkbox could silently
  discard whatever you were still typing into a different task's note. The Reports page's diary
  multi-select got the same protection against the midnight refresh specifically.
- The overnight page refresh (Today/Schedule/Plans/Reports) now shows a brief, subtle flash so
  it's clear the view just updated rather than looking like nothing happened.
- Closed a remaining gap in the `.docx` plan-import safety check: it now measures the actual
  unpacked content as it reads it, instead of trusting a size the file itself claims.
- The daily database cleanup no longer runs on the same thread that draws the screen — it could
  have caused a brief freeze once a day on an install with a lot of history.
- The Reports page's two remaining timers (search-box typing delay, live refresh while open) were
  switched to the same more reliable timer type already used to fix a similar bug elsewhere in
  the app.

**Fixes (2026-07-24 audit round)**
- The Diary page's row of filter dropdowns could run wider than the screen at the app's
  smallest usable window size, pushing "Clear filters" and the "All time" checkbox off the
  visible edge with nothing to scroll to reach them.
- "Export all my data" now shows "Exporting…" and disables itself while it runs, instead of
  giving no feedback at all (which invited a double-click into two overlapping exports).
- A failed "Buy entertainment time" or "Log spend" no longer silently pretends to succeed —
  you'll now see a notification if the points ledger didn't actually save.
- The one-time first-run privacy notice now mentions "Pause tracking" from the tray as the
  lighter option, alongside quitting the app entirely.
- The installer no longer offers an "install for all users" choice — it always installs to
  your own private folder, closing both a save-failure risk and a privacy exposure (other
  Windows accounts on a shared PC could otherwise read the activity diary).
- The open-source license/attribution file now actually ships inside the installed app,
  not just in the source repo.

**Removed**
- The Reports page's "Exclusion Impact" panel. It showed different-looking lateness numbers than
  the sidebar's "days late from plan" figure for the same plan, which read as a bug (it wasn't —
  the two measured different things), and wasn't earning its keep. Removed rather than relabeled.

**Fixes**
- The tray icon's red "unread" dot now actually shows you what it was about. Clicking the
  tray icon used to just open the app with no way to tell what triggered the dot — now it
  shows a short "While you were away" recap of the notification(s) that fired.
- The red dot could get permanently stuck on after being read — and, separately, this same bug
  was almost certainly behind an earlier "the app seemed to close when I clicked the tray icon"
  report. Root cause: the tray icon was reusing the same two icon images over and over, but the
  tray-icon library disposes an icon once you move on to a different one, so the second time an
  already-used image came back around it was already gone. Fixed by building a fresh icon image
  each time instead of reusing one.
- The "while you were away" recap could silently fail to appear if it happened to be triggered
  right at startup (a notification that fired while the app was closed, seen the moment it's
  reopened) — fixed a startup-timing gap where it could try to show before the window was fully
  ready.
- Old diary detail (window titles, per-entry activity) was only ever rolled up and discarded when
  the app happened to be freshly launched on a new day — if the app was left running for several
  days straight, retention cleanup could fall behind. It's now checked once a day while the app is
  running, not just at startup.

**New**
- The Diary list on the Reports page now splits what used to be one combined "App - Page" column
  into two: App (e.g. "Chrome," "Telegram") and Page (e.g. "GitHub," a contact's name) — and both
  are independently filterable, on top of the existing category filter, combinable however you
  like. A new "All time" checkbox lets any of these filters search across your full retention
  window instead of just the day you're looking at. A running subtotal (entry count + total time)
  now shows above the list, reflecting whatever's currently filtered/searched. A "Clear filters"
  button resets everything (category/app/page/all-time) at once.
- The tray icon's right-click menu now has a "Pause tracking" option for a short deliberate break
  without closing the app — it flips to "Resume tracking" while paused. A fresh launch always
  starts tracking again regardless of how you left it.

## v1.2.0 — 2026-07-22

**New**
- You can now have more than 2 plan ideas without losing any of them. Hit
  the 2-active-plan limit and "Add Plan" now offers to save the new one as
  a queued idea instead of just blocking you — see it anytime on the Plans
  page under "Queued ideas," start it immediately once a slot is free, or
  delete it if it's no longer worth pursuing. Finishing and archiving a
  plan now also offers to start one of your queued ideas right away.

**Fixes**
- Reports page loaded noticeably slower the more activity history and app
  variety you'd built up — the "Time by App" and diary lists were building
  their full, hidden content every time the page opened, not just the part
  you could actually see. They now build the rest only when you click
  "Show more."
- Fixed the end-of-day reminders (the "tasks still open" nudge, and possibly
  the evening review and morning kickoff prompts too) silently never firing
  under a specific timing mechanism that could quietly stop working despite
  showing no error — replaced with a more reliable one.
- The Settings page's reminder-timing field was impossible to actually reach
  — it was being pushed off the edge of the page with no visible sign
  anything was missing.
- The sidebar's point total is now labeled "Balance" so it doesn't look like
  it should always match the Reports page's daily score (they measure two
  different things: your running total vs. a live preview of today alone).

## v1.1.0 — 2026-07-21

**New**
- A new end-of-day reminder warns you once, a configurable number of hours before the
  day's review time (2 hours by default, adjustable in Settings), if today's or overdue
  tasks are still open
- Diary entries for a window with a genuinely blank title bar (most commonly the
  desktop itself, briefly focused between switching apps) now show the program's
  name instead of a blank/"-" entry with no information at all
- Fixed File Explorer diary rows always showing bare "File Explorer" with the
  folder/tab name silently dropped, even though it was already being recorded —
  the Reports page's label formatter just didn't know File Explorer was one of
  the apps with a meaningful sub-detail to show (it already handled this for
  Word, Excel, browsers, etc., File Explorer was missing from that list)
- The tray icon now shows a small red dot whenever a notification has fired
  since you last had the app window open — it clears the moment you bring the
  app to the front, the same way most tray-icon badges work

**Diagnostics**
- Added logging around the evening-review prompt and the shared dialog queue
  (`DialogGate`) after a report that the end-of-day review didn't appear at
  all one evening with nothing in the log to explain why — this doesn't fix
  anything by itself, but the next occurrence should leave a clear trail of
  whether the prompt was even attempted and, if so, what blocked it

**Fixes**
- Fixed the recurring bug where a day's activity tracking would silently start
  from whenever the PC was next used instead of the configured day-start time,
  with no idle/gap entry accounting for the missing stretch — a poll that
  resumed after a long gap (e.g. after Windows paused the app's background
  timer overnight) and also had a pending "session was locked" notification
  ran the lock-handling check first, which stamped the gap's start as "right
  now" instead of "whenever the gap actually began" and, as a side effect,
  suppressed the separate check that would have gotten it right. Reordering
  the two checks so the correct one runs first fixes it without changing
  behavior on a normal day

**Reliability & polish**
- Error messages shown in the app (failed saves, exports, or page loads) now
  lead with what to do about it instead of just the raw technical detail —
  the technical detail is still shown alongside it, just not as the whole
  message
- The list of exported files ("Clear activity history" and "Clear all my
  data" both offer to remove `report.html`/`report.csv`/`full-export.json`)
  is now defined once instead of twice, so a future export type can't be
  added to one delete action and forgotten in the other
- Fixed a message that could read as self-contradicting: "Clear activity
  history"/"Clear all my data" no longer say "Couldn't clear..." in the same
  breath as confirming your data actually was cleared and only a leftover
  exported file survived
- Added a "Disconnect TickTick" button in Settings, and folded the same
  cleanup into "Clear all my data" — previously the only way to fully
  remove a saved TickTick connection (client ID, secret, and tokens) was to
  open Windows Credential Manager by hand
- Added a "Your name" field to Settings — previously only settable once, at
  first run
- TickTick sync/connection failures now read in the same voice as every
  other error message in the app
- Reports and exports that need last week's or a whole year's worth of
  streak/task data now reuse work instead of re-querying the database for
  every single day
- For plans with days off (e.g. no weekends), figuring out which calendar
  date a plan-day lands on is now near-instant instead of getting slightly
  slower the longer the plan has been running — it used to check the
  calendar one day at a time from the plan's start date
- "Disconnect TickTick" now shows an error if it doesn't fully succeed,
  instead of silently doing nothing
- The "keep detailed diary" retention setting now has an upper limit, so it
  can't be accidentally set high enough to defeat its own purpose
- "Clear all my data"'s confirmation text now mentions that your name and
  other settings aren't touched by it
- Setting your name in Settings now confirms it saved
- Fixed a rare case where a plan's start date, or the work-hours/day-review
  times, could be misread on a PC set to certain non-English regional
  formats

**Scoring & day-offs**
- A day where every one of your active plans is off (a recurring rest day
  or a day you've marked off) no longer earns or loses any points for
  on-plan/off-plan time, missed tasks, or your streak — it's genuinely a
  day off. If you bring in and finish a task on that day anyway, you still
  get full credit for it
- The same day-off days are now also left out of the weekly/monthly/yearly
  totals, Top Distractions, and Time by App on the Reports page — the
  activity is still tracked and visible in the diary itself, it just
  doesn't skew your totals
- Editing a diary entry's time or category (including bulk-changing
  several at once) now updates that day's score right away, instead of
  leaving a stale number from before the edit
- The "you're off-plan" reminder no longer interrupts you on a day you've
  marked off — tracking still runs normally, you just won't be nagged
- Fixed a bug where a task moved onto a day you'd marked off (e.g. via
  "Move to today") could silently not count toward that day's score at all
- Fixed a bug where editing an old diary entry (recategorizing it, splitting
  it, or bulk-changing several from Reports) could silently erase a streak
  bonus that day had genuinely earned — the recalculation now correctly
  looks at what your streak actually was on that day, not today's
- The evening review's preview of how many points you'll lose for overdue
  tasks now always matches what actually gets recorded, including on a day
  where one of your plans is off but another still has work due

**Privacy & data**
- Added a "Clear all my data" button in Settings that wipes everything the
  app has stored about you in one action — task completions, reschedules
  and day-offs, notes, score history, reflections, TickTick sync links, the
  activity diary, and the debug log. Previously only the activity diary and
  your evening reflections could be cleared; everything else had no delete
  option in the app at all
- Connecting TickTick now tells you up front what gets shared (your task
  titles, projects, and due dates going to and from TickTick's servers)
  instead of only showing the technical setup fields
- The manual's privacy section now actually describes what's tracked
  (window titles, idle-time answers, evening reflections) and how long it's
  kept, instead of two vague sentences
- "Clear all my data" now also removes any report or backup file
  (report.html, report.csv, full-export.json) you'd previously exported to
  your data folder, not just the database — and if one of those files can't
  be removed (e.g. it's open in another program), you're told so instead of
  seeing "cleared" when a copy of your data is still sitting on disk
- The manual now explains the difference between a recurring rest day
  (tracking pauses entirely) and a single day manually marked off (tracking
  keeps running as normal — only the off-plan reminder is silenced)

**Settings**
- Work hours, reminder timing, idle threshold, retention days, and the
  keyword lists now save automatically as you change them, the same way
  Theme and Opacity already did — no more separate "Save settings" click
  that was easy to forget before navigating away

**Accessibility**
- The per-task note box and the diary search box are now properly labeled
  for screen readers — they used to announce as unlabeled edit fields
- The evening review's "what moved the needle today" box is now labeled for
  screen readers too

**Reports**
- The tray icon's status color and the Reports page's colors for the same
  activity type could disagree (most noticeably "Paid" time); both now
  always show the same color for the same thing
- A day off now shows a "Day off" label in the Reports day/week table
  instead of a bare 0m/0m that looked identical to tracking having failed

**Scheduling & scoring**
- Rescheduling an overdue or due task now lets you pick today as the new
  date — it previously only let you pick tomorrow or later, even for a task
  that was already overdue
- Fixed a bug where rescheduling a task, or marking/unmarking a day off,
  could shift another day's task right on top of a day you'd already marked
  off, while a perfectly ordinary working day nearby was left looking empty
  instead
- Undoing "day off" on a day now correctly pulls the task that had rolled
  onto the next day back onto the day you just un-marked, instead of leaving
  it stranded
- Fixed a bug where stepping away from the computer could get double-counted:
  the last few minutes before you were marked idle used to be logged as both
  still on-plan/off-plan *and* as idle, so the same stretch of time (up to
  10 minutes, however long "idle" is set to in Settings) could count toward
  your score twice. On-plan/off-plan time now stops exactly when you
  actually stepped away, not when the app happened to notice
- A plan whose name contains an underscore now imports correctly instead of
  crashing the first time you mark a day off or add a task to it
- Editing a task's personal note now only shows it as saved once the save
  has actually gone through — a failed save no longer looks identical to a
  successful one
- Closing the day ("Evening review") is now one all-or-nothing save, and
  shows a notification if it fails, instead of silently risking a
  half-recorded day with no warning
- Splitting an idle-time gap into several answers, and bulk-marking several
  diary entries at once, are now each one all-or-nothing save too
- Rescheduling a task, adding a task, replanning overdue tasks, and editing
  a diary entry now show the same "couldn't save" warning as everything
  else if the save itself fails, instead of looking identical to clicking
  Cancel
- Splitting a diary entry now shows the same "couldn't save" warning too, if
  the save itself fails — it used to be the one action left that still
  looked identical to clicking Cancel
- Rescheduling a single task now tells you up front that it'll shift
  whatever's already on the target day (and everything after it) forward by
  one, the same disclosure "Replan all overdue" already showed
- Deleting a diary entry now names exactly what's being removed and notes
  that day's score will be recalculated, instead of a bare yes/no prompt
- Archiving, restoring, or adding a plan now updates the sidebar summary
  immediately, and shows a clear error if the file operation itself fails
- Splitting a diary entry into several activities no longer risks losing the
  original if the save is interrupted partway through — it's now one
  all-or-nothing save instead of delete-then-insert-one-at-a-time
- Rescheduling a task, marking a day off, and "replan all overdue" are now
  each one all-or-nothing save too, so an interrupted save can't leave the
  schedule half-shifted
- Fixed a bug where the morning "Good morning" prompt could occasionally
  show twice in a row back to back
- A task checkbox that fails to save now snaps back to its real state
  immediately, instead of sitting there showing the wrong thing until you
  navigate away and back
- "Day off," "Move to today," and "Start now" now show the same "couldn't
  save" warning as a failed task checkbox if the save fails, instead of
  looking identical to a successful click
- The "couldn't save that change" warning on Today and Schedule now clears
  itself once things are working again, instead of staying up indefinitely
  after a single failed save
- Fixed a bug where completing a task today, then pulling a future task to
  today ("get a head start on tomorrow"), silently unmarked today's already-
  completed task and pushed it to tomorrow instead
- "Get a head start on tomorrow?" now offers as soon as any task today is
  done, not only once every task today is cleared
- Pulling a future task to today no longer leaves a dead, empty day behind
  it — if that was the day's only task, everything after it shifts back
  one day to close the gap, so finishing early actually shortens the plan
- Added a multi-task bonus: each task completed beyond the first one on the
  same day now earns extra points on top of the flat per-task credit,
  shown as its own line in the evening review breakdown
- "Reschedule…" (pick any day; whatever's already on that day, and
  everything after it, shifts forward by one) is now available on every
  open task on the Schedule page — previously only overdue tasks had it;
  today's and future tasks were stuck with no way to pick a specific day
- "Replan all overdue" no longer auto-spreads every overdue task across
  the coming days for you — it now shows one date-picker per overdue
  task in a single dialog, so you choose exactly which day each one lands
  on before anything is saved
- The Plans page now shows each plan's originally-due date alongside how
  many days it's since drifted later (from reschedules or excluded days)
  or earlier (from finishing tasks ahead of schedule) — the original date
  never moves once a plan is created, so this is a running "am I still on
  track" readout, not a re-estimate
- The same drift readout now also appears as a status line per active plan
  in the left sidebar, without opening the Plans page: green "On track" or
  "Nd ahead of plan" when you're keeping pace or running ahead, red "Nd
  late from plan" when reschedules/excluded days have pushed it behind;
  a long plan name shows its full text on hover, and the Plans page now
  colors "on track" green too, matching the sidebar
- The sidebar's plan status now actually updates after marking a day off,
  moving a task to today, rescheduling, or changing a plan's excluded
  weekdays — it used to only refresh after a few other actions, so it
  could keep showing an out-of-date status after these
- The sidebar now also shows each active plan's currently-expected finish
  date under its drift status, so you can see it at a glance without
  opening the Plans page

**Reports**
- The Day/Week/Month/Year selector now reads correctly to screen readers as
  one set of options ("2 of 4, Week selected") instead of four separate,
  unrelated switches
- The diary's edit/split buttons, and Schedule's move/reschedule/day-off
  links, now announce which specific task or entry they act on to a screen
  reader instead of an identical generic name on every row
- The time diary now updates itself while you're looking at today — new
  entries appear within about 30 seconds as they're tracked, instead of
  only showing up after you leave the page and come back
- Fixed the diary list's column width visibly resizing depending on that
  day's content — the content column is now sized deterministically from
  the page's own scroll viewport rather than its content, so it holds
  steady across empty and busy days alike; long descriptions truncate with
  the full text available on hover
- Added a date picker to the diary header to jump straight to a specific
  day instead of stepping through one at a time
- Reports now cover the actual calendar period rather than a rolling
  window: the weekly view is this Monday through Sunday, the monthly view
  is this calendar month, and the yearly view is this year — so a report
  opened on Monday shows Monday's data alone instead of dragging in the
  tail of the previous week
- "Time by app" now shows your three biggest time sinks by default, with a
  "Show more" link that expands the full list on demand
- "Time by app" bars now show a fourth color for time you've manually
  marked as paid work, instead of the bar quietly falling short of its
  own total-minutes label
- The diary search box now waits for a brief pause in typing before
  searching, instead of re-querying on every keystroke
- Diary search now actually reaches every day still on file — it was
  silently excluding the single oldest day within the retention window
- Selecting "Year" on a brand-new install now shows "No activity logged
  yet" instead of a bare, unexplained empty table
- Weekly on-plan/off-plan totals no longer risk quietly coming out wrong on
  a non-English Windows install
- "Time by app" and the time diary now agree on what each color means —
  Paid and Neutral used to be swapped between the two views on the same
  page
- "Time by app" bars now include idle time in their own color, instead of
  a row's bar visibly falling short of its own minutes label
- Loading your TickTick tasks while quickly switching pages (or hitting
  Reconnect) no longer risks showing duplicate or outdated task rows
- The disabled "Restore" button on an archived plan now explains why it's
  disabled, matching "Archive"'s existing tooltip
- Renamed the "SCHEDULE DRIFT" card to "EXCLUSION IMPACT" — it measures
  something different from the Plans page/sidebar's "drift" status (how
  much excluded days have pushed the calendar back, not how the plan's
  finish date compares to its original one), and sharing the word read
  like the two were contradicting each other

**Activity tracking**
- The morning "Good morning" card can now be dismissed with a "Later"
  button — previously it was the only recurring prompt with no way out
  besides "Start the day"
- Fixed a bug where the evening review's automatic pop-up (and its tray
  notification) could silently fail to appear for the rest of the day if
  you'd opened "Evening review" earlier just to check your progress — that
  daytime glance was incorrectly treated the same as the real end-of-day
  offer, so the actual automatic reminder never came
- Your recurring days off are no longer tracked. On any weekday you've
  excluded from your plan, the diary stays blank and no focus nudges fire —
  the tracker simply rests with you
- You're now asked "where have you been?" whenever you return from being
  away, at any hour — previously the question only appeared between 6am and
  8pm, so evening returns went unrecorded
- If you finish and step away before your end-of-day, the evening review
  now reconciles that unaccounted stretch — asking where you were — before
  closing the day, so early finishes don't vanish into an unlabelled gap
- The morning "start your day" prompt, the "where have you been?" prompt,
  and now the evening review too all arrive as a tray notification
  whenever the app window isn't actually on screen (hidden to the tray, or
  minimized), instead of silently opening inside a window nobody's looking
  at; clicking the notification brings the app forward and opens the same
  interactive dialog as before
- Microsoft Teams is now recognized as a messaging app while you're
  actually using it, not just after the fact in your weekly report
- The "where have you been?" prompt now shows the actual clock time you were
  away (e.g. "10:04–10:46"), not just the number of minutes, so you don't
  have to do the math yourself to place it in your day

**Startup**
- Fixed the window opening partially off-screen (or oversized) when a
  previous session's saved size/position no longer fit the current
  monitor — size and position are now both clamped to the current
  display's work area on launch
- If the app can't find its data folder at startup, it now shows a plain
  error message and exits cleanly instead of leaving an invisible, stuck
  process running with no window and no way to reach it

**Reliability & fixes**
- The morning "start your day" prompt no longer marks itself as shown the
  instant a notification is *sent* — it's only recorded once you've
  actually opened the real prompt, so a missed notification doesn't
  silently skip the whole day's kickoff
- Fixed a rare timing issue where the background tracker and the evening
  review could read the same in-progress information at the same instant,
  occasionally showing a stale "Day off" status or an unnecessary "where
  were you" prompt for time already accounted for
- Exported CSV reports now escape any tracked text that starts with a
  formula character, closing the same spreadsheet-safety gap the HTML
  export already had
- "Clear activity history" now offers to delete those saved report/export
  files in the same action, instead of only warning you they still exist
- "Show more apps" now reads correctly whether there's one hidden app or
  several
- Skipped "where have you been?" answers no longer occasionally show up
  as a suggested quick-reply chip
- Saving which weekdays a plan excludes now tells you if it fails to
  save, instead of closing as if it worked
- The evening review could occasionally pop up a duplicate of itself if
  left open for more than a minute — fixed
- Fixed a mismatched card background on the Reports page's reflection box
  when your in-app theme differs from your Windows theme
- Exported CSV reports now also escape a couple of less-common
  spreadsheet-formula characters the earlier fix missed
- Long "now doing" text in the sidebar now ends with "…" when it's cut
  off, instead of stopping mid-word with no sign it was shortened
- The TickTick "Connect" dialog no longer shows your already-saved client
  secret back to you (and WinUI's own "reveal password" button no longer
  exposes it) — leave the field blank to keep the existing one, or type a
  new value to replace it
- Patched a known vulnerability in the bundled SQLite database engine
  (CVE-2025-6965); nothing in this app ever triggered it, but the fix
  costs nothing to take
- A failed TickTick connection no longer writes TickTick's raw response
  text into the local debug log — only the two standard error fields are
  recorded now
- The debug log file is now capped at 5 MB instead of growing forever, and
  Settings now mentions it explains what it does (and doesn't) contain
- Fixed several places where typed times (e.g. saving your work hours, or
  editing a diary entry's start/end time) could be read incorrectly on a
  non-English Windows install
- Fixed a bug in all three "Add Plan" wizard prompt templates where the
  generated JSON's phase names silently went missing on import — the
  templates asked Claude to label each phase with the wrong field name, so
  the phase name never made it into the app

## v1.0.0 — 2026-07-07

First installable release. The WinUI app now covers everything the Python app did
plus a round of fixes and additions from real daily use:

**Reports**
- Distraction and time-by-app lists now group by application/site instead of one
  row per window title (e.g. every YouTube tab collapses into one "Chrome -
  YouTube" line), formatted as "App - detail" throughout (`Telegram - chat name`,
  `Chrome - YouTube`)
- Day / Week / Month / Year period buttons are back, with matching section titles
- CSV export alongside the HTML weekly report (UTF-8 with BOM, so Cyrillic names
  open correctly in Excel)
- Today's time-diary entries are editable and deletable (start/end/duration/
  category/description) and now list newest-first
- Removed the plan-category tag pill from task rows (was reading as a button)

**Scheduling**
- Schedule rows use real checkboxes, so a task marked done by mistake can be
  unchecked from the schedule view, not just Today
- Overdue tasks can be individually rescheduled to a specific future date via a
  calendar picker, independent of the existing "replan all overdue" bulk action

**Appearance & startup**
- Light / dark / follow-Windows theme choice, light by default
- Window opacity slider (40-100%)
- Rounded-square chip styling throughout, replacing full-oval pills
- Registered for Start with Windows (opt-in, via Settings)
- App icon now actually embeds in the built exe (Explorer/taskbar/shortcuts were
  falling back to a generic icon before this)

**Packaging**
- First versioned, installable release (Inno Setup) — see `release/README.md`

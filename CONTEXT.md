# Planillium — Project Context

> Read in full at session start. What is true here; `CLAUDE.md` is how to work, `DECISIONS.md` holds the business
> rules and lessons. Kept within the Stop hook's character budget; detail goes to `context/` (never compacted).
> Last updated 11 Dec 2026.

## 1. What this is
Desktop mentor/accountability app: tracks up to 3 active plans, monitors activity, logs the day, weekly reports.
User lives in Milan, moving to Utrecht/Eindhoven; goal a Dutch Digital Transformation Manager role. Detail `context/domain.md`.

## 2. Current state
- **Shipped, in daily use.** WinUI app `regular/winui/Planillium.App` is THE Windows app; last live rebuild noted
  20 Nov (4144476). Later Windows notes (0j, 0k, 0l) are in open items.
- **Mac app** (`regular/avalonia/Planillium.Mac/`, shares `Services/`+`Models/` by link) installed in /Applications,
  real data in `~/Library/Application Support/Planillium`. Reinstalled 11 Dec (0u, window-title fallback; rollback zip `dist/*pretitlefix.zip`).
- Obsidian KB export done 6 Dec (`_intake/Planillium.md` in the vault); updates go to `KB-UPDATES.md`.
- All Mac work is committed and pushed (last 349e0ba, 11 Dec). Commit only when the user says "commit".
- History: `context/todos.md` (dated entries).

## 3. Where everything lives
`context/domain.md` "App architecture". Shared at root: `data/`, `config.json`, `plans/`, `release/`, `media/`,
`context/`; builds in `regular/`; retired agentic twin in `archive/agentic-2026-11-04/`.

## 4. Section index
- `DECISIONS.md` — numbered business rules (hours, plan days, overdue, shifting, scoring, day off, Day X of Y, income,
  19 learned rules) + Standing lessons (real-data safety, WinUI traps, timers/state). Rule 9a: sidebar balance swings.
- `context/domain.md` — display name/renames · app architecture · tech stack · Plan JSON · database schema · config.json.
- `context/how-we-work.md` — branches/repo history · Windows build & live-app testing · UI Automation · DB writes ·
  docs registers · regression lesson · audit report format.
- `context/open-items.md` — full detail per open item (grep item number or date).
- `context/todos.md` — resolved work, session log; "Moved verbatim from CONTEXT.md (2026-11-30)" = old header, state, rules.
- `context/acceptance/` — acceptance cases and verdicts, one file per change.
- `context/windows-parity.md` — Mac changes still to port to Windows. `context/mockups/` — design drafts.

## 5. Rules that are not negotiable
- `progress.db` is live data: writes need confirmation naming table and change. Repo is public.
- Check every sibling. One pair of working hours governs nag and diary. Plans hold at most 60 min per day per plan (rule 7, amended 3 Dec);
  Reschedule/Day-off and Move-to-today shift differently on purpose. "Day X of Y" is display only.
- Settings sections save independently. `dotnet test -c Release` must never reach the real DB (`PLANILLIUM_TESTS`).

## 7. Still open
- **0v (11 Dec) Mac AnyDesk remote PC name:** built, scratch-checked against live AnyDesk (names read, logic pass); installed 11 Dec (rollback zip `dist/*preanydesk.zip`), committed. Check after a real session that the Diary row shows "<name> - AnyDesk".
- **0u (11 Dec) Mac window titles:** fallback (focused, main, first window; one retry) installed and committed 0429367. Behaviour UNTESTABLE without the Accessibility grant: after a day of use, check bare-app-name rows (before: 20-90 min/day).
- **0t (8 Dec) Mac four reports + start-hidden:** fixed, checked in scratch, installed 8 Dec; committed 6ca00c8. Same day: user keeps live day score counting open tasks as missed.
- **0s (6 Dec) Work on day off / weekend counts:** built in shared code (rule 10 amended): rest days track confident work, on-plan
  minutes score and count in Reports. Committed fbd8173, Mac installed.
  **Owed (Claude does it when the user asks for the Windows build):** strict build + `dotnet test --no-build` (day-off score test changed),
  rebuild live exe, check a rest day records work only and Reports show its on-plan minutes. Detail: open items 0s. User recalculates 6 Dec score by editing its entry.
- **0r (3 Dec) Plans rewrite, 60 min/day per plan:** backup `data/backups/pre-planrewrite-2026-12-03/` (verified). Prompts
  (3 templates + Replace remaining) now say max 60 min/task and per day: built. Script
  `context/tools/rewrite_plans.py` dry run PASS (Nl ends 28 May 2027, Claude 5 Jan, AI 19 Feb); APPLIED 3 Dec (plans, queued plan, 4 tasks done +49, Reddit removed, 4 test rows deleted; balance -836). User checked in app: plans right. Then step 7: scan `~/CLAUDE`
  projects, mark covered tasks done, award points (needs per-task list + confirmation). Detail: open items 0r.
- **0q (30 Nov) Mac Today + Schedule on one page:** installed, committed. User, 30 Nov: "all good
  now with the app"; will report new faults. TickTick account states untested. Detail: open items 0q.
- **0p (30 Nov) Mac doubled rows:** done: fix installed and approved; 26 and 30 Nov cleaned. Committed 30 Nov.
- **0o (30 Nov) Mac:** calendar installed; Accessibility: see 0p. View covered by 0q's "all good". Stable signing done 6 Dec (`tools/build-app.sh` signs with the Apple Development identity); next install re-grants Accessibility once, then it sticks. Rollback zips in `dist/`.
- **0n (29 Nov) Mac vs Windows:** faults 4-7 and white-on-red danger buttons in dark, open, not requested.
- **0m (26 Nov) Mac blocks log-out:** fix installed; closes after one real log-out.
- **0l (12 Nov) test run hit real data:** restored/reconstructed; owed: user has not clicked Learned rules > Apply to
  history. Unrecoverable gaps listed in detail.
- **0k (12 Nov) learned rules v3:** noted as uncommitted at the time; 0l says committed 19b2ac6. Dead code:
  TeachKeywords, undo-forget.
- **0j / 0i (5-6 Nov) tables and light theme:** not yet seen: rule Edit dialog, Month/Year tables, extreme widths.
- **0i (4 Nov) vision plan 0c:** awaiting user answers on order; self-editing code not recommended.
- **0h, 0g (4 Nov):** built; owed: user view on 0g limits; Edit entry does not check overlaps.
- **0f, 0e, 0d:** built; open: what counts as an "app", Tab position lost on click, salary box cuts at 9 digits.
- **0c (21 Oct) autonomous Planillium:** idea; undecided: spending cap, push rule, backup/preview/undo.
- **0b (13 Oct):** agentic Ask 8000-token cap (A1; twin archived). **0a (9 Oct):** live checks owed.
- **0 (1 Oct):** eight-item batch; payable-tags was uncommitted at the time.
- **1** FlashContentRefresh COMException on wake · **2** archived plan reappeared · **3** diary gap 08-13 ·
  **4** two dialogs not UIA-verified · **5** midnight rollover never seen · **6** Scoring inputs never edited live ·
  **7** pilot ended, history only. Watch items.
- **Memory (21 Dec, from MASTERMIND):** Mac app held ~800 MB after ~5 days, ~100 MB after restart. Unverified
  guess: leak or never-released screens/data. Check the code for the cause.
- **Process:** lessons loop `regular/LESSONS-INBOX.md` -> `regular/LESSONS.md`.

## 8. Next steps
Section 7 owns the order; no other backlog.

## 9. Environment notes
TickTick redirect URI `http://localhost:8765/callback` goes in "OAuth redirect URL". Build/verify: `CLAUDE.md`.

KB duty: after any change to config, infrastructure, accounts, features, data or rules, append an entry to KB-UPDATES.md in the same pass.

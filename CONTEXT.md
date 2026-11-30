# Planillium — Project Context

> Handoff document. Read in full at session start. Records what was decided, what it cost to work
> out, and what must not be redone. `CLAUDE.md` is *how to work here*; this file is *what is true
> here*. The **settled business rules and standing lessons** live next door in `DECISIONS.md` — a
> lookup register, not a read-through, unaffected by the split below.
>
> **Compaction threshold: 400 lines** — `wc -l`, not PowerShell's `Measure-Object -Line` (it skips
> blank lines and under-reported this file by ~60). **Migrated 2026-09-14** to the split scheme (see
> `~/.claude/CLAUDE.md` → Keeping knowledge current): the schema/format reference and the full
> session-log history moved verbatim to `context/*.md` (never compacted, no size ceiling); this
> file stays thin — current state, rules, a short decisions-highlights list, open items with dates,
> and a Section Index. `DECISIONS.md` was **not** absorbed into `context/` — it's a mature,
> independent register, pre-dating this scheme (split out 2026-08-04 for the identical reason),
> and moving it would mean auditing every cross-reference for no benefit. Last updated 29 Nov 2026.

---

## 1. What this is

A desktop personal mentor and accountability companion that tracks the user's progress across up
to 3 active life/career plans simultaneously. It monitors his activity, keeps him on-plan, logs
his full day (06:00–20:00), and generates weekly reports.

**The user:** Location Milan, Italy (moving to Utrecht/Eindhoven, NL). Goal: land a Dutch Digital
Transformation Manager role → HSM visa → EU citizenship. Key tools: Power BI, Power Platform,
SharePoint, MBA from Bologna. Active plans: Netherlands Relocation, The Complete 10-Level Claude
Code Mastery Guide (both under `plans/active/`).

Display name, internal rename history and the three legacy-compat exceptions:
`context/domain.md` — "Display name and internal rename history".

## 2. Current state

Phase: **shipped, in daily live use** (v1.2.0+, public GitHub repo). **The WinUI app
(`regular/winui/Planillium.App`) is THE app** — full architecture, directory map and tech stack:
`context/domain.md` — "App architecture" and "Tech stack". Automated test suite: 169/169 as of
2026-10-01 (agentic side 243), stable at any time of day — `ActivityTrackerPendingGapTests`' former
time-of-day-dependent flake (previously time-of-day-dependent within ~3h of midnight) is fixed,
not just unlucky-not-to-hit; see `context/todos.md` Session log 09-22.

**Latest (2026-11-05, pushed 0eb183d, live Release rebuilt):** Reports tables carry Paid hours / Unearned income / Paid-work income / Balance (first column 130 px so no sideways scroll); Diary bulk marks are two menus (Set category incl. Paid, Set tag), Paid/Idle teach no rules; apps pie is a donut with legend share bars. Suite 286/286. Detail: `context/todos.md` 2026-11-05.

**Latest (2026-11-20, pushed 4144476, live Release rebuilt and running):** a manual day off now tracks like non-working hours (only confident on-plan / pay-tagged work recorded; no idle rows, no gap question, no alert; evening review asks nothing); replaces the 2026-07-17 "keep tracking normally" rule (DECISIONS rule 10). Day-off check re-read every 2 min, not once a day. Suite 350/350. Poll-level behaviour NOT seen live (code inspection only). Acceptance: `context/acceptance/2026-11-20-day-off-tracks-like-after-hours.md`. Stray GitHub branches gone: only `master` on origin (checked 2026-11-29).

**Latest (2026-11-25, committed 474462f and pushed to origin/master): Mac version.** New Avalonia project `regular/avalonia/Planillium.Mac/` (Windows project untouched; shared `Services/`+`Models/` compiled by link; 7 Mac replacements in `Platform/`). Runs on a DATA COPY at `~/CLAUDE/Planillium-mac-data/` via `MENTOR_ROOT`; without it the app needs `~/Library/Application Support/Planillium` (created 2026-11-25 as a copy of that folder; `/Applications/Planillium.app` installed, opens with that data, uses the real Keychain). MENTOR_ROOT runs never touch the real Keychain/AI/TickTick. Build the app: `tools/build-app.sh` -> `dist/Planillium.app`. Verified: pages, task completion on copy, tracking, hide/Quit, Keychain mechanism, secret scan clean, 348/350 shared tests (2 fail on hard-coded `C:\x\` paths). Later same day: black dialogs/text boxes + light-theme buttons/text-box headers fixed, theme-radio save bug fixed, Evening review seen, Reports week checked vs SQL. Still code-inspection only: typed Settings fields, in-app API-key save, start-at-login. Decision done: data copied + app installed (user, 2026-11-25). Acceptance + results: `context/acceptance/2026-11-25-mac-version.md`. 2026-11-26 (committed 6e989bf, pushed; installed in /Applications): user chose Mint + Muted blue (light and dark); applied in `Platform/ThemeSync.cs` (two palettes, Settings > Colour theme, file `data/mac_colour_theme.txt`) plus the status-text rule (only figure+status word coloured; `Ui.StatusRuns`). Seen in all 4 combos on a scratch copy. Fonts Space Grotesk / Plus Jakarta Sans NOT bundled (undecided). Acceptance: `context/acceptance/2026-11-25-mac-themes-status-text.md`. 2026-11-29: app names, screen lock, quit/log-out, neutral overdue titles, dark rose "late" -- committed 3f20d41, pushed, installed in /Applications and running (open checks: item 0n; acceptance `context/acceptance/2026-11-29-mac-names-lock-quit-colours.md`).

**2026-11-05 (later, built, not yet pushed/rebuilt live):** saved learned rules act at once (no 10/22-example bar), also after hours for on-plan work; (superseded 2026-11-12: Activity keywords removed, see 0k). Suite 287/287. Acceptance: `context/acceptance/2026-11-05-rules-act-at-once.md`.

Data formats and reference: `context/domain.md` — "Plan JSON format", "Database schema", "config.json
key fields".

## 3. Where everything lives

Directory map: `context/domain.md` — "App architecture". Quick orientation: `CONTEXT.md` (this
file) · `CLAUDE.md` how to work here · `DECISIONS.md` business rules + standing lessons ·
`context/` domain reference + session/todo history, never compacted · `config.json` shared
settings (no secrets) · `plans/{active,queued,archive}/` · `data/progress.db` the live SQLite DB ·
`release/` Inno Setup pipeline · `regular/winui/Planillium.App/` the WinUI 3 / .NET 8 source.
**Layout (restructured 2026-10-11):** project root holds shared things (`data/`, `config.json`,
`plans/`, `release/`, `media/`, `context/`, docs); `regular/` is the regular-workflow build
(`winui/`, `pilot-specs/`); `archive/agentic-2026-11-04/` holds the retired agentic twin (`winui-agentic/`, history only).

## 4. Section index

- `DECISIONS.md` — the 14 numbered business rules with full rationale (working hours as the diary
  window · plan-day arithmetic · overdue accrual · the one-task-per-day steady state and why
  Reschedule/Day-off and Move-to-today deliberately differ · archiving · the score floor and
  bonuses · day-off scoring · queued plan ideas · `DriftDays` · the progress-based "Day X of Y"
  counter · the lost/gained-earnings counter's daily-rate/backdated-start/non-retroactive-sign
  rules) plus **Standing lessons** (verification discipline, safety around real data including
  the scratch-`MENTOR_ROOT` technique, WinUI layout traps, prompt/timer/state rules, design
  lessons, agentic-pilot isolation) — read the relevant rule before changing anything it governs;
  several record a decision
  the user made after Claude argued the opposite. Includes the 2026-09-24 rule that a
  regular-workflow build must write its own Dashboard row on close-out, not leave it to the
  agentic side or a later recall pass.
- **A reported sidebar-balance swing is very often not a scoring bug.** Two standing causes to
  check first: `EnsureScoreCaughtUp` can post a large one-shot bulk credit for backlogged
  `daily_score` days at any startup (`DECISIONS.md` rule 9a); the chip is a plain `SUM(delta)` and
  reads negative during a heavy `replan_overdue`/`overdue_accrual` stretch, which a quick glance
  can easily misread with the minus sign dropped (2026-09-16 session, `context/todos.md`).
- `context/domain.md` — architecture/schema reference, headers by subject: display name and
  internal rename history · app architecture (+ directory map) · tech stack · Plan JSON format ·
  database schema · config.json key fields.
- `context/todos.md` — resolved work only. Done: pre-WinUI Python era (retired) · the full session
  log, 07-07 through 09-04, dated · resolved-and-closed one-line pointers. Decided not to
  do/settled without action: the 42 overlapping `time_diary` pairs · `ActivateQueuedPlan`'s
  non-atomic write · the memory footprint.

## 5. Rules that are not negotiable

- **`data/progress.db` is the user's real, live data — not a fixture.** Any direct write to it
  outside the app's own code requires the user's explicit confirmation **naming the specific table
  and change** before running it — the harness's auto-mode classifier enforces this and rejects a
  vague "yes, go ahead." Never simulate clicks/keystrokes that would mutate real plan/score data;
  verify that logic by code inspection plus a clean build instead. Full detail (including the
  scratch-`MENTOR_ROOT` technique for exercising the UI safely): `DECISIONS.md` — Standing lessons,
  "Safety around real data".
- **The repo is public** (`devbaghda/planillium`, flipped 2026-07-21). Never add secrets or
  personal data — there is a live public-exposure risk if something slips through. `.gitignore`
  excludes `data/`, `config.json`, and `plans/active/*.json`.
- **Check every sibling** before calling a fix complete — grep for the shape, not just the
  reported call site. Origin story and what it produced as a global rule: `CLAUDE.md` →
  "Regression-prevention lesson".
- **Solo flow since 2026-11-04** (was: two parallel workflows with separate documents, 2026-10-01 to 2026-11-04; the agentic twin is archived in `archive/agentic-2026-11-04/`). Method now: `~/.claude/reference/feature-workflow.md`. Old text follows as history: every feature
  ran both the regular build (this folder's docs) and the agentic pipeline (`agentic/winui-agentic/`, with
  its own `CONTEXT.md`/`DECISIONS.md`/`context/`). Method, rules and metrics:
  `~/.claude/reference/feature-workflow.md`. Never write one side's implementation notes into the
  other's docs; user decisions are recorded into each side's docs individually by the orchestrator.
  *(Supersedes the 2026-09-22 "pilot write-ups never go in CONTEXT.md" rule: the leak it guarded
  against is now impossible because the agentic side no longer reads this file.)*
- **One pair of working hours governs both the off-plan nag and the diary tracking window** —
  merging a second `diary_hours` block back into one was a deliberate 2026-08-04 simplification;
  a `diary_hours` block in an existing config.json is now inert.
- **One task per day is the steady state, but Reschedule/Day-off and Move-to-today deliberately
  shift differently** — the former is "insert, don't overlap," the latter transiently doubles up
  on purpose. Both now gap-close (2026-08-05), with one exception: an overdue task's own past day
  is never compacted.
- **"Day X of Y" is a progress counter, not a calendar counter** (`Plan.ProgressDay`) — display
  only; every scheduling/overdue/scoring decision uses the separate calendar-pure `Plan.PlanDay`.
- **`dotnet test -c Release` was silently hitting the real DB** (2026-08-13) — 154 bad rows
  deleted after backup+confirmation; fixed via a `PLANILLIUM_TESTS` define, not a `#if DEBUG` gate
  (those compile out under Release).
- **A settings page split across independent sections must save each section on its own success**
  — one invalid reminder field used to silently discard an already-valid working-hours edit.

## 7. Still open

One line per item; full detail and history in `context/open-items.md` (grep the item number or date).

- **0 (2026-10-01)** Eight-item batch (pie, diary filters, Top Distractions, away dialog) + payable tags / salary default — regular visuals OK'd, agentic pie legend was failing; payable-tags code was left uncommitted at the time.
- **0a (2026-10-09)** Replace remaining tasks + Plans-card layout — built, QA'd, pushed 44f6f19; live checks owed in both apps.
- **1 (2026-09-01)** `FlashContentRefresh` COMException on wake — caught, harmless; revisit if a visible glitch accompanies it.
- **2 (2026-08-14)** An archived plan at 11/23 tasks turned up in active — cause unconfirmed; watch.
- **3 (2026-08-13)** 08:00–11:28 diary gap on 08-13 — cause unconfirmed; revisit if it recurs.
- **4 (2026-08-07)** `IdleReturnDialog` / `EditDiaryEntryDialog` fields not live-UIA-verified (code-inspection only by design).
- **5 (2026-08-05)** Diary midnight rollover never observed.
- **6 (standing)** Scoring Settings' 12 inputs checked present, values never edited live (by design).
- **7 (2026-09-18)** Two-workflow pilot ENDED 2026-11-04: solo flow now (`~/.claude/reference/feature-workflow.md`); agentic twin archived. History: `context/open-items.md`, `context/todos.md`.
- **0b (2026-10-13)** AI layer + replace-remaining v2 — built, QA'd, local commits; live checks done for regular, agentic Ask failed on the 8000-token cap (A1, open).
- **0c (2026-10-21)** Vision: autonomous / self-learning Planillium — idea only; decisions (a)-(e) recorded in detail; still undecided: spending cap, push rule, backup/preview/undo for data changes.
- **0d (2026-10-23)** User's request batches B1-B4 / A1-A5: superseded by group plan 0e (G1-G14, all built). Full text: `context/open-items.md` ("Moved verbatim ... 2026-11-04").
- **0e (2026-10-27)** Group plan G1-G14: all built on the regular side; pushed to origin master fa70ec9 on 2026-11-04; Release exe rebuilt and relaunched 2026-11-04 (has G6-G14). **G9b and G9c built 2026-11-04** (items 0g, 0h), pushed f73d45b, live Release has them. Still open: what counts as an "app" (odd names like "74% complete"); click on page text loses the Tab position; salary box silently cuts to 9 digits. Full history: `context/open-items.md`.
- **0f (2026-10-30)** G10-G14 done (regular G14 4429235, QA PASS WITH CAVEATS, 0 defects). Agentic G14 dropped with the archive. Rulings (missing MENTOR_ROOT refuses to start, Reports headers wrap, Enter saves and leaves in AI cap/Model) are built. Model rule: Sonnet for build/checks/QA, Opus only rare planning. Full text: `context/open-items.md`.
- **0g (2026-11-04)** G9b learned combination rules BUILT (pushed f73d45b 2026-11-04; strict build 0/0, suite 268/268, UI acceptance PASS: `context/acceptance/2026-11-04-g9b-learned-rules.md` verdict). OWED to user: (1) F2b not achievable as written -- category `paid` is bought entertainment, not income, so after hours records only confident on-plan rules; say if income-after-hours is wanted (needs a tag-based rule design). (2) A rule acts alone only at >=10 examples AND Wilson lower bound >=85% (so >=22 perfect examples). (3) Choices made: no shared word = no proposal; the most specific matching rule governs even if it only suggests (falls back to keyword lists, not a weaker confident rule); counts table is exported/backed up and wiped by Clear actions; rules reload daily and on demand; Settings list sits in Activity keywords. Detail `context/todos.md` 2026-11-04 G9b.
- **0k (2026-11-12)** BUILT locally, UNCOMMITTED, live Release rebuilt and running 2026-11-12: (1) after-hours fix, neutral+tag rules record paid work; (2) learned rules v3: OR words, one card per app, Add rule, comma words, junk words refused (DECISIONS 19 o-r); (3) app-only rules (empty words = every window of the app, act at once); (4) word forms: rule word matches title words starting with it, Russian/Armenian tolerate a 2-letter root change, English strict (19 s-u); (5) Activity keywords REMOVED: unmatched windows are neutral, old config `activity_rules` ignored; (6) 79 rules merged to 28 (backup data/backups/progress-2026-11-12-pre-rules-merge.db). Strict build 0, suite 345/345. Dead code left: DataChangeDoor.TeachKeywords + undo-forget. OWED: user decides commit/push. Detail `context/todos.md`.
- **0l (2026-11-12) test-run incident, RESTORED, one OWED:** a `dotnet test` run wrote into the REAL data. Fixed: ModuleInitializer in `TestRootFixture.cs` + `DataSafetyTests` (DECISIONS lesson 2026-11-12), daily-tier backup retention (`DataChangeDoor.BackupsToPrune`). Restored with consent from `data/backup/progress-2026-09-29-pre-tzshift.db`: diary 29 Jun-29 Sep, `income_ledger` (299 real rows, unemployed; app re-posted to 11 Nov, total -30 428.71), learned rules rebuilt as 28. UNRECOVERABLE: diary 30 Sep-12 Nov, rules added/edited after the 28-rule merge, change history, real 2026-11-11 daily_score (now 0), the deleted older real backups. Built 2026-11-12: Settings > Learned rules > **Apply to history** (preview, backup, undoable; skips manual/idle/day-off rows) - user has NOT yet clicked it. Suite 349/349. Committed+pushed (19b2ac6). Sep-Nov RECONSTRUCTED from a 5 Nov Year-view screenshot (user-confirmed, tables time_diary/score_ledger/income_ledger): 48+ "restored info" diary rows (manual, tagged studioshoo for paid), ledger adjusted so monthly Balance and paid income match; NOT real activity; 6-11 Nov and Nov figures unrecoverable; Year view Jul/Aug score 322/186 vs 326/202 unexplained. Backups data\progress.pre-fill*.db. Lesson: Balance = ledger + task credit + paid work (tagged hours x EUR 10/h), Reports skips day-off dates. Detail `context/todos.md`.
- **0j (2026-11-05/06)** Rules/Diary/Reports batch committed+pushed (3763353). Follow-up BUILT in live Release (pid at 2026-11-06), UNCOMMITTED: Reports tables fit (no sideways bar), Diary page column takes free width + minutes flush right, light theme first pass (white cards, grey-blue ground), sidebar label FINAL BALANCE. Screenshot-verified on scratch root. Not yet seen: rule Edit dialog, Month/Year tables, very wide/narrow windows, light theme off Reports. Detail `context/todos.md` 2026-11-06.
- **0i (2026-11-05)** Light theme: first pass done 2026-11-06 (see 0j); more polish only if the user asks. Detail `context/open-items.md`.
- **0h (2026-11-04)** G9c BUILT (pushed f73d45b 2026-11-04, Release exe rebuilt and relaunched with G9b+G9c; strict build 0/0, suite 284/284, UI PASS: `context/acceptance/2026-11-04-g9c-offhours-paid-and-manual-rows.md` verdict). (1) Rules can carry a tag (e.g. Studioshoo); after hours a confident on-plan tag rule records the row WITH its tag, so it counts in "Of which paid work", income and points; neutral earns nothing (user ruling). F2b is now resolved this way. (2) Diary "Add entry": any time of day, any overlap refused (names the clashing row), backup, Undo. Limits: Edit entry does not check overlaps; tag-rule evidence covers only rows pruned since G9c. Also fixed: backup pruning could delete the newest backup (same-second names). Detail `context/todos.md` 2026-11-04 G9c.
- **0i (2026-11-04)** Vision 0c PLAN proposed, awaiting user answers (1) order: 'Needs your answer' list in Diary (unmatched rows grouped, one answer = a rule) -> Telegram chat names as rule words (no message text) -> AI suggests category/tag per group, titles only, within the cap, user confirms, never writes alone; push stays manual (secret scan first); (2) item a (self-editing code) NOT recommended, proposed instead: app writes change suggestions, built and tested in session. Done already: learning from corrections (G9b/G9c), after-hours work, cap, backup/preview/undo. Next: wait for answers, then acceptance cases first (solo flow).
- **0m (2026-11-26) Mac: blocks log-out:** fix installed 2026-11-29. Closes after one real log-out.
- **0n (2026-11-29) Mac vs Windows:** faults 1-3 + neutral overdue titles + rose "late" installed and running; Planillium added to Hammerspoon's keep list, close-to-hide seen working. User will do LATER: (c) lock the screen once (then check "Screen locked" in the log); (d) confirm Accessibility permission (a reinstall may drop it). Open, not requested: faults 4-7 and white-on-red danger buttons in dark. Previous app: `regular/avalonia/Planillium.Mac/dist/Planillium-previous-1.2.0-6e989bf.zip`. Detail `context/open-items.md` 0n.
- **0o (2026-11-30) Mac:** bottom cut-off, date icon, pie colour, opacity fixed, committed 1dc8879 and pushed; NOT yet installed in /Applications (asked 2026-11-30, awaiting yes; build with `regular/avalonia/Planillium.Mac/tools/build-app.sh`, keep a zip of the current app first). Awaiting too: does the pie blue match the user's PC. Detail `context/open-items.md` 0o.
- **Process (2026-10-25)** Lessons loop added: `regular/LESSONS-INBOX.md` and `agentic/LESSONS-INBOX.md` (PM-written) are merged into each side's `LESSONS.md` by its head; QA standing checks in `~/.claude/reference/app-qa-checks.md` §5.

## 8. Next steps

No standing backlog beyond §7 — the app is shipped and in daily use, not mid-build. Take §7 in the
order written if picking up idle work; otherwise this file's job is to be current when the next
real bug report, feature request, or pilot feature arrives.

## 9. Environment notes

- TickTick redirect URI must be registered at developer.ticktick.com as
  `http://localhost:8765/callback` in the **OAuth redirect URL** field (not "App Service URL").
- Build/verify commands, the live-vs-Debug-exe check, and UI-Automation verification technique are
  in `CLAUDE.md` (this project's own, not the machine-wide one) — don't duplicate them here.
- Machine-wide notes (`py` not `python`, cp1252 console) are in `~/.claude/CLAUDE.md`.

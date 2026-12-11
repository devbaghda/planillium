<!--
  Done, or decided not to do (with reasoning) — resolved work only. An item lives in exactly one
  place at a time: open items stay in CONTEXT.md §7; the instant one resolves, it's cut from
  there and pasted here under its outcome. Never compacted, no size ceiling. Tidy, not
  append-only.

  Migrated 2026-09-14 from the pre-split CONTEXT.md's "Session handoff notes" / "Session log" /
  "Open TODOs" (verbatim content, reorganized under dated headers only — nothing rewritten,
  nothing dropped). Blow-by-blow detail for any entry below still lives in git log; this file is
  the index, same as the source it was migrated from.
-->

# Todos — Planillium

## Done

### 2026-11-30 -- User sign-off on the installed Mac app: "all good now with the app"; closes the awaited view on 0o and 0q.

### 2026-11-30 -- Mac doubled diary rows: fix installed 15:10 and nine duplicate `time_diary` rows of 30 Nov deleted (user confirmed both; backup `data/backups/pre-dedup-2026-11-30.db`). Cause: Avalonia raises `Opened` on every `Show()`, so each menu-bar reopen started another tracker. Permission approved and checked 15:16; the two 26 Nov doubles (24939, 24940) deleted too (backup `pre-dedup-2026-11-26.db`).

### 2026-11-30 -- Mac: pages scroll to their end (Avalonia leaves `ScrollViewer.Padding` out of the scroll range; gap moved to a wrapper), date button shows a calendar icon, pie/legend/bars in Windows blue (`ChartBrush`, standard #005FB8/#60CDFF, assumed), opacity makes the window see-through (`Platform/WindowOpacity.cs`, NSWindow alpha). Windows code unchanged. Acceptance and verdict: `context/acceptance/2026-11-29-mac-scroll-picker-pie-opacity.md`. Seen, not fixed: `PaidWork_Equals...(Week)` fails only in the full test run.

### 2026-11-29 -- Mac (user: "fix 1-3, neutral titles, A"): window titles composed like Windows' app names (`Platform/WindowTitle.cs`); screen lock polled every 5 s ("Screen locked"); macOS quit/log-out no longer blocked, app named Planillium; overdue titles neutral, only "N days late" coloured; dark late/loss colour #F58CA6. Windows code unchanged. Already-recorded rows keep old names. Installed the same day (Planillium added to the Hammerspoon keep list); owed checks: CONTEXT item 0n.

### 2026-11-12 -- Activity keywords removed (Settings boxes, classifier fallback, teaching from Bulk Mark and plan tools); Cyrillic/Armenian root-change matching. Tests 345/345.

### 2026-11-12 -- Rule words match word forms (title word starts with the rule word): TitleWords.Covers; tests 327/327.

### 2026-11-12 -- App-only rules (no words = every window of the app), 79 live rules merged to 28 (backup data/backups/progress-2026-11-12-pre-rules-merge.db), Release rebuilt (solo flow, local, uncommitted). RuleEvidence.Stated; tests 322/322.

### 2026-11-11 -- Learned rules v3: OR words, one card per app, add by hand, junk words (solo flow, local, uncommitted)
Acceptance `context/acceptance/2026-11-11-rules-or-words-one-line-per-app.md`. `RuleMatcher.Match`/`Evidence` count ANY word (most hits wins, then tag, then older); `RuleProposer` OR-greedy (<=5 words, purity floor) and never proposes junk (`TitleWords.IsJunk`: fillers, <3 letters, app/brand names, digits/extensions); `TitleWords.ParseTyped` (comma list, refuses junk); `DataChangeDoor.SaveRule/AddRuleByHand/DeleteRules` (group = app+category+tag, merges, one undoable change; undo removes "added" before restoring "deleted"); Settings: one card per app, sub-row per category+tag, comma words, Add rule dialog; Reports proposal dialog uses commas. Storage unchanged (old multi-word rules simply became OR). Strict build 0 warnings, suite 319/319, scratch-root UI PASS (list, Add with junk refused, merge on save, Edit shows commas). Not yet in live Release.

### 2026-11-11 -- After-hours paid work recorded (solo flow, local, uncommitted)
Report: after-hours tracking "stopped after one day". Cause: only 2 of 79 rules were on-plan; neutral+tag rules (studioshoo) were dropped after hours (G9c H5). User ruling: paid work (tag) must be recognised. Fix: `ActivityTracker.HandleAfterHours` also records neutral confident rules that carry a tag. Tests H5 changed, H5b added; suite 296/296. Not yet in live Release.

### 2026-11-05 -- Rules window + Diary/Reports batch (solo flow, local, uncommitted)
Acceptance `context/acceptance/2026-11-05-diary-rules-batch.md` (A1-A9). Built: `DataChangeDoor.EditRule` + Edit dialog + scrolling list; `RuleProposer.MaxWords` 5 (loop); `AppNames.InheritedFilterGroups` (display/filter only); `Database.IdleAnswerCategories` + recency in `MostFrequentIdleAnswers`/`MostFrequentDescriptions`; Diary row accept column added only when used, Details width 147/187; Reports table widths + right-align. Strict build 0/0, suite 295/295. NOT live-UI-verified (A1, A4, A9 are visual) - pending a scratch-root run.

### 2026-11-04 -- G9c off-hours paid work + manual diary rows (solo flow, local, uncommitted)
(1) `learned_rules.tag` / `change_log_rule_ops.tag`, new `rule_tag_counts` (permanent tag counts, exported, cleared by Clear actions). `LearnedRule`/`HistoryRow`/`RuleProposal` carry a tag; `Evidence`/`Propose` count a row only if category AND tag agree. `RuleMatcher.Match` tie-break on equal word count: tag rule first, then older. `ActivityClassifier.ClassifyRule` returns (Category, RuleState, Tag); `ActivityTracker` keeps `_sessionTag`/`_pollTag` and writes the tag on every LogSession; after hours a poll qualifies only if Auto + on-plan, and then the tag is recorded (income = tag minutes x rate, so paid work counts after hours; neutral records nothing). Bulk Mark of a paid tag on ticked rows offers a tag rule; Diary Accept handles category and/or tag; Settings rules list shows the tag. (2) `DataChangeDoor.AddEntry` / `ValidateEntry` / `FindOverlap`, `Field.DiaryAdd` ("row_added"; Undo deletes an unchanged added row and re-scores), window text "Added by hand", rule_state manual; `Pages/ReportsPage.AddEntry.cs` dialog. (3) Fixed on the way: `MakeBackup` named backups to the second with a `-2` suffix that sorted before the plain name, so pruning deleted the newest backup (now `yyyy-MM-dd_HHmmss-fff`, `~n` on collision, regression test). Tests: `G9cOffHoursAndManualRowsTests` + updated G9b tests (284 total). Limits: Edit entry does not check overlaps; tag-rule history covers rows pruned since G9c only. F2b resolved.

### 2026-11-04 -- G9b learned combination rules (solo flow, local, uncommitted)
Rule = app + whole title words, proposed from a Bulk Mark (ticked rows) and confirmed by the user; most specific rule wins; acts alone only with >=10 examples and Wilson 95% lower bound >=85%, else suggests in the Diary (one-click Accept via the data-change door). After hours: only activity a confident on-plan rule marks is recorded (`HandleAfterHours`, test hook `SimulateAfterHoursPoll`); idle never logged after hours. Learns from all history + permanent counts table (kept when raw rows are pruned 90 days; in export/backup; wiped by Clear). Settings > Activity keywords > Learned rules: searchable, delete only (confirm; Undo in Change history). Diary "Rule status" filter. New files: LearnedRules.cs, LearnedRuleStore.cs, TitleWords.cs, ReportsPage.LearnRules.cs, SettingsPage.LearnedRules.cs + 4 test files (39 tests). Verdict and case list in the acceptance file. F2b (paid -> income after hours) not achievable: `paid` is not income. Lesson: check what a category means in the data model before promising a rule on it.

### 2026-11-01 -- Workflow visuals: map, cost heatmap, 3D graph (PM session, no code change)
Three private artifacts built from transcripts and file sizes. Workflow map https://claude.ai/artifact/HEDGG85gd2aCZin3JUgRgr; cost heatmap https://claude.ai/artifact/8ycPDbrwNUD3PfkTwMEDyA (B1B-G14, tokens and USD by step); regular-side 3D graph https://claude.ai/artifact/STZqtra1dTZTDJcpoY7mZm (doc size = bytes, line weight = estimated touches). Findings: regular ~$88, agentic ~$111 across the builds; regular cost is mostly Build and QA, agentic is Plan, QA and Coordination (lead $14.5), agentic Rebuild ~1.7x regular. PM main-session cost (~$29 since 10-27) excluded. Assumptions to remember: cache write = 1.25x input, Haiku cache read $0.01 assumed; step split is a heuristic (activity before first source edit = Plan; "Rebuild" from run description). Pre-10-30 rows used Opus often, so overstate today's cost. Member agents read only the 'Member protocol' section of feature-workflow.md; the two heads also read rules 3-12. Throwaway scripts (agg.py, agg2.py) lived in the session scratchpad, not kept.

### 2026-10-30 -- G12: Settings Esc everywhere, salary ceiling, bucket cents (regular side)
(1) Page-level `PreviewKeyDown` on SettingsPage: Esc reverts every non-money box to its saved value (`SavedText`/`SavedNumber`; NumberBox via NaN-then-saved under `_initialising`), skips the next LostFocus save (`_skipSaveFor`), re-runs SaveRules only if a rules error was showing (`_rulesError`), parks; Enter/LostFocus on AI cap saves (`SaveCapFromBox`); round 2: Model the same (`SaveModelFromBox`), `GuardStrayFocus` page-wide incl. PasswordBox (QA D1), park drops its tab stop before Shift+Tab; round 3 (QA D1 r2): a stray-focus park remembers the box held at press (`_pressLeftFrom`), not the box WinUI handed focus to, and Esc in the new-tag line parks instead of focusing the section list. Blank click parks any TextBox/PasswordBox. `IncomeFocusPark` moved to page level (title row overlay), name kept. (2) `IncomeService.MaxMonthlyEur` = 100 000; `MoneyBox.Maximum` + `TooLarge` (salary, tag rates), Add refuses too. (3) `ReportData.Bucket` folds per-day `Cents`, so Week Total = Month row = Year row.

### 2026-10-30 -- G11: group-QA fixes (regular side)
(1) `CompactReply.Pretty` built from `JsonSerializerOptions.Default` (from-scratch options had no TypeInfoResolver; `ToJsonString` threw on the generically-added tools array; reproduced in a plain console, so not app-only; no test covered Expand). (2) Reports EUR cells rounded to the cent (`Cents`), Total row = sum of shown cells (`SumOfShown`), no longer `SumForPeriod`/`PaidEarningsForPeriod` (DECISIONS rule 14). (3) Tag identity case-insensitive: `DiaryTag.Options` DistinctBy OrdinalIgnoreCase, `DiaryTag.Same`, tag filter set, dialog prefill, Settings add check, `PaidTags.All` dedupe, payable SQL `COLLATE NOCASE`. (4) `AppNames.NormaliseTitle`: "<dash> <messenger>" = that messenger. (5) Reports headers: no change (Auto columns, untrimmed captions, table already in a sideways ScrollViewer). (6) `AiSpend.TrySaveCap` reads a leading sign ("-5" -> more than 0); Settings clears a refused-cap message once the text differs; `MoneyFormat.Eur` is the one euro format (MainWindow.FormatEur forwards); `AiSpend.Changed` refreshes the spend line. (7) `AppPaths.ScratchRequested` (MENTOR_ROOT set at all) gates `CredentialStore`; `PLANILLIUM_SCRATCH_AI_KEY` seeds the in-memory store (Debug/test only). Strict build 0 warnings, 229 tests. QA deferred.

### 2026-10-29 -- G9a: monthly AI cost cap + Telegram chat name (regular side)
(1) New `Services/AiSpend.cs` (plain C#, linked into the test project): cap (`ai.cap_eur` in config.json, default 5, refuses empty/text/<=0/>10000) and spend (`ai.spend_month` "yyyy-MM" + `ai.spend_eur`; a stored month other than the current one reads as 0, so a new month starts at zero with no job). Cost is ESTIMATED (the API reports tokens, not money): stream token counts (fallback chars/4) x list price per million tokens by model family (sonnet-like 3/15, opus 15/75, haiku 1/5, USD figures used as EUR, so it over-states slightly and the cap stops early). `AiClient.CompleteAsync` (the only code path that sends an AI request: Ask Claude, Add plan, Replace remaining, Settings Test connection) refuses with `AiFailure.CapReached` before any request when spend >= cap, and records the estimated cost in a `finally` once the server accepted the request. Settings -> AI: "Monthly AI cap (EUR)" box saved by the existing Save button (a bad value saves nothing, the typed text stays, message in AiResult) and a "Spent this month (an estimate)" line. (2) Telegram chat name: Page column/filter/search/rules already used `AppNames.Sub`; fixed the one gap: a chat name containing a dash ("Team - Sales - Telegram") was cut at its own dash and the row's app came out wrong. `AppNames.SplitParts` now cuts at the last " dash Telegram"-type separator. Titles with no chat name fall back to the bare app name. Precheck: strict Debug build 0 warnings, 229/229 tests. QA deferred by user ruling 2026-10-29. G9b not started.

### 2026-10-29 -- G10: App filter "Other", compact Ask, start-with-Windows guard (regular side)
(1) `AppNames.FilterGroup` (new): a window title with no dash separator that is not a known program/browser/messenger/Telegram folds into "Other"; Diary App filter uses it for options (Other last) and matching; rows, search and Page filter unchanged. (2) `CompactReply` (new, Services): AiAskPanel appends a compact-format instruction and expands the one-line minified reply (short keys, per-task arrays) back to the full plan ```json block before the host dialog sees it; not-compact/old-form/malformed reply -> message via Fail, nothing applied; `ReplyProgress` also counts compact tasks. Manual copy/paste and .json file load keep the full form. Sample 14-task plan JSON: 7 753 -> 4 584 chars (-41%) before the dropped prose briefing. (3) `StartupService` guard on `AppPaths.IsScratch` (IsEnabled false, SetEnabled no-op). Sibling check: other out-of-folder effects = Credential Manager/AI/TickTick (G7), toasts (justified, not data), everything else writes under AppPaths.Root. Strict build 0 warnings, 229 tests. QA deferred.

### 2026-10-29 -- G3 round 3: idle rows teach no keyword (regular side)
`ReportsPage.BulkMark.cs` keyword-teach loop skips rows whose window is "idle" (case-insensitive); category mark still applies to them; nothing recorded for them in change_log_rules. Vanishing ticks closed (pre-G3 live exe). Strict build 0 warnings, 229 tests. QA deferred.

### 2026-10-29 -- G3 round 2: Undo forgets taught keywords, no-tick marks teach none (regular side)
`DataChangeDoor.TeachKeywords` records newly taught keywords in new `change_log_rules`; `Undo` forgets them via `ConfigService.ForgetActivityRule` (only if still in the taught category; restores a moved keyword's old category); `DescribeUndo` reports forgotten/kept. Diary passes `teach = ticked rows > 0`. Settings Undo confirm mentions keywords; after Undo reloads keyword boxes (else Save on LostFocus would re-add them), summaries, tracker. Change-history text notes backups hold full window titles. Ticks: 1daa545 already keeps them across Mark/Undo (scratch repro, UIA + mouse, today/yesterday); the vanishing seen was the pre-G3 `selectedIds.Clear()`. Tag buttons on all matches, Settings Undo confirm, Show all past 300 were already in place. Strict build 0 warnings, 229 tests. QA deferred (group end).

### 2026-10-28 -- G3 Diary bulk marking + one safe door for data changes (regular side)
New `Services/DataChangeDoor.cs` (preview -> backup via SQLite online backup to data/backups, newest 5 -> one transaction writing only changed rows + `change_log`/`change_log_rows` old values and after-state signature -> Undo restoring rows whose full state still equals the after-state, others skipped and counted; history pruned to 20 changes / 30 days; category changes re-score affected days). Diary Mark buttons act on ticked rows or else all filter/search matches, show the count, confirm (filled/overwritten/unchanged/total, "Mark N rows"/Cancel), message bar with Undo above the toolbar (`ReportsPage.BulkMark.cs`); ticks static and kept after Mark; old `MarkSelectedDiaryRows(Tag)` removed (they also re-wrote start/end/desc/tag from the on-screen snapshot). Settings "Change history" section (`SettingsPage.History.cs`). Clear actions delete backups; change tables exported/cleared with the rest. MainWindow day-change guard on diary selection removed (ticks survive Render now). Disappearing marks: DB never reverted a mark (scratch 2 401 rows, survives navigation + restart); causes were filter-hides-marked-rows, ticks cleared after Mark, old 300-row cap, and idle placeholder rows deleted by `DiaryWriter.ClearIdlePlaceholder`. Strict build 0 warnings, 229 tests. QA not run (brief).

### 2026-10-25 -- B1d input fixes (regular side)
Root cause of the user's "asd saved at 0": the add-line amount box started as "0", so a name-only line passed the NaN check. Now it starts empty and `TryAddPaidTag(out fix)` refuses NaN and <= 0, with the reason in a red line under the add line (`ErrorHint`, shared with the minus message; cleared only when name or amount value changes, so a re-format can't wipe it) and `SaveStatus` cleared. Add button: success -> `Park(NewPaidTagAdd)`, refusal -> focus the box to fix. `MoneyBox.Update` now sets `IsNegative` before raising `ValueChanged` (the readout read the stale sign: "-500 123" -> "500 123" stuck on "= --/h"); readout also refreshes on `NegativeChanged`. `MoneyBox.KeepsStoredValue`/`Accepts`/`Reverted`: salary and tag boxes left empty (tags also at 0) revert to the stored amount with a status message. `GuardStrayFocus` after every press and release: an Income text box holding focus that the click was not on gets parked (guards the "first focusable box" jump). Strict build 0 warnings, 229 tests.

### 2026-10-25 -- B1c Enter, focus and minus sign (regular side)
`MoneyBox`: minus kept in front of the digits (`MoneyFormat` still formats the unsigned part, so its QA tests stand); `IsNegative` + `NegativeChanged` replace `NegativeTyped`; `Committed` never fires while negative; new `Submitted` on Enter. `SettingsPage`: `Park(from)` moves focus to `IncomeFocusPark` on Enter, on a heading/caption/blank-space click (`IsNonInteractive`, now page-wide) and after Remove (whose button leaves the tree and used to drop focus into the salary box); Tab/Shift+Tab on the park continue from the parked-from box (`IncomeFocusPark_PreviewKeyDown`) -- a plain Tab from the park was what put the cursor in the salary box. Enter in the new-tag name/amount box = `TryAddPaidTag` (shared with Add). Negative message: error colour + icon, semibold, live-region announced (`NegativeHint(box)`). Salary toggle save keeps the stored amount while the box is negative. Rule 17 in `DECISIONS.md`. Strict build 0 warnings, 229 tests pass; QA: `regular/winui/QA-REPORT.md`.

### 2026-10-25 -- B1b money boxes (regular side)
`MoneyBox` gained `Committed` (fires on LostFocus/Enter when the number changed since the last commit) and `NegativeTyped(bool)` (minus typed -> hint "Amounts can't be negative.", sign still dropped; cleared on next minus-free keystroke or leaving the box). Settings saves (previous salary, payable-tag rates) now listen to `Committed`, not `ValueChanged` (kept for the live "= EUR/h" readout). New-tag amount saves nothing until Add. Clicking a plain heading/caption while a MoneyBox has focus parks focus on the section list (`SettingsPage.Page_PointerPressed`/`IsPlainText`). Strict build 0 warnings, 229 existing tests pass; QA: see CONTEXT.md section 7.

### 2026-10-23 — B1 Reports/Settings batch (regular side)
Reports: two-figure EUR strip (`ReportsPage.IncomeStrip`, no new calculation). Insight wording "apps and activities" (`ReportExport.Suggestions`). Settings → Income: `MoneyBox` + `MoneyFormat` (thin-space grouping, no arrows; dot+3 digits = thousands, user decision 2026-10-23), previous salary built by the same `RateRow` as payable tags, Esc/click-outside on the new-tag line (LostFocus + page pointer handler; focus parks on the section list). Debug build 0 warnings; Release not rebuilt while the live app ran. QA: see CONTEXT.md section 7.

### 2026-10-13 — replace-remaining v2 + AI layer (regular side)
v2: full task content in prompt, words-that-must-be-gone check (commit 1991f52). AI layer: `AiClient` (streaming, 120 s idle / 6 min cap), `AiSettings`, `AiAskPanel`, Settings → AI, wired into Replace remaining + Add plan (9770b30). Env override `PLANILLIUM_AI_BASE_URL` read only in Debug/tests. QA: both PASS WITH CAVEATS, 0 defects. Known: scoring rows for not-yet-scored days use the post-replace plan; "Clear all my data" does not remove the key; Test connection has no cancel. Live UI checks still owed.

Later same day: QA of the never-overwrite rule (0 defects, regular 197 tests / agentic 299) found two gaps -- text typed during a request or while the notice is open could still be overwritten, and the retry text said "ask again" with a non-empty box. Fixed: reply box re-checked after notice accept and when the answer arrives (answer discarded with a message); retry text says to clear the box. Regular de9b185, agentic c7b1420. Agentic test project's 9 old xUnit analyzer errors fixed (485eeac) -- `-warnaserror` clean on both sides. Dashboard rows written (replace-remaining-v2, ai-layer; tokens/time null, no clean window). MANUAL.md covers Settings -> AI and Ask Claude. Release rebuilt and relaunched.

### Project history (pre-WinUI, Python/Tkinter era — retired 2026-07-07/08)

Built 2026-06-28 through 2026-07-06 as a single-file Tkinter app (`main.py` +
`tracker/`, `ticktick/`). Delivered, in order: plan engine + daily view, TickTick
sync, activity tracker + idle detection, weekly reports, multi-plan support, a
spendable score economy, light/dark theming, a UX/accessibility remediation pass,
and a Claude-assisted plan-generation wizard. A 2026-06-29 security audit fixed
credential storage (moved to keyring/Credential Manager), SQLite thread isolation,
OAuth CSRF, and a plaintext-secret git-history leak (rewritten out via
`filter-branch`). Full blow-by-blow detail for all of this lives in git log — every
commit from that era is still there, the source itself is not. Nothing from this
period needs re-reading to work on the app today; the WinUI rebuild ported every
feature that mattered.

### Session log — through 2026-07-29

(full detail in git log): WinUI 3 rebuild landed 07-07 as v1.0.0. Audit
rounds 1-6 (07-09→07-15): `Database.RunInTransaction`, `JsonFileIO` atomic writes,
`PlanStore.IsValidPlanId`, transactional dialogs — the mechanisms every later round built on —
plus completed-task-shift data-loss fix (`DECISIONS.md` rule 7), move-to-today backward
compaction. 07-16: day-off/reschedule overlap fix. 07-17: `TreatWarningsAsErrors`, "Clear all my
data", day-off scoring (rule 10). 07-18→07-22 (tests 19→83): `asOf`-aware streaks; closed-form
`PlanDayForDate`; 42 overlapping `time_diary` pairs found, only 2 matching the known bug — **user's
call: leave untouched**; personal-data git-history purge (134 commits); repo renamed `planillium`,
**v1.1.0 public**; `DispatcherQueueTimer` root-caused (`DECISIONS.md` — Standing lessons); queued
plan ideas (v1.2.0); `ActiveWindowTitle` process-name fallback. 07-23: internal rename
`MentorOverseer`→`Planillium` (3 legacy-compat exceptions, see `context/domain.md`); "Exclusion
Impact" panel removed (rule 12); 26 `ContentDialog` sites unified onto `DialogControls.Build`; four
5-category audits (0 Critical), 86/86 tests. 07-27: app wouldn't start — bisected to
`SetDefaultDllDirectories` breaking WinRT activation, reverted; `HandleIdleReturn` now always logs
"unaccounted time" on detection. 07-28: Diary Edit/Split unreachable via rounded-clip
(`DECISIONS.md` — Standing lessons); plan tasks gained `tools`. 07-29: `SplitDiaryEntryDialog`'s
"+ Add activity" never wired; Diary filters didn't narrow each other.

### Session log — 08-04 → 08-28

(full detail in git log; first date's commits `e4c4f11`/`ee981c0`/`488424f`/`0ffdde4`):
- **08-04/05**: diary window merged into working hours; midnight rollover fixed; "Day X of Y"→
  `Plan.ProgressDay` (rule 13); all 12 scoring rules made editable. `ActivityTracker` God-Object
  split into `NativeInput`/`WindowTitleResolver`/`ActivityClassifier`/`DiaryWriter`. Reports follow
  the period selector; report tables gained all 5 categories + per-row Total (**meaning changed**,
  Year total 80h10m→294h34m). "Asks about absence twice" (#1 of two related dedup bugs — this one
  in `ActivityTracker.PendingDayGap`, fixed via `_openSessionStart`/`_accountedUntil` clamps;
  #2 is 08-17's idle-return duplicate below). `RescheduleTask` now one compact-then-push formula.
  New descriptive `DiaryTag` axis. 144/144.
- **08-07**: Tag got its own diary column. `IdleReturnDialog` gained explicit Category/Tag
  (auto-guesses until touched, then stops) + a Mark-tag toolbar row on bulk diary actions —
  **not yet live-UIA-verified**. Real bug: a diary edit could pre-empt the evening review's write
  and freeze `daily_score` at 0 — fixed (`PersistReview` recalculates); real `score_ledger` rows
  140/138 corrected (user-confirmed, backed up first). Sibling check hardened Enter-key bypass of
  disabled buttons across 4 dialogs. 147/147.
- **08-13**: Day-offs folded into the score card caption. Real finding: `dotnet test -c Release`
  was silently hitting the REAL db (lesson → `DECISIONS.md`) — 154 bad rows deleted after
  backup+confirmation, fixed via a `PLANILLIUM_TESTS` define. Diary's horizontal-scrollbar/
  column-width fix (`DiaryListWidth` staleness) — **not yet live-UIA-verified**. Surfaced a
  genuine 08:00→11:28 gap with no placeholder row — **cause never found, still open**.
  `MaxActivePlans` 2→3. 151/151.
- **08-14**: an archived plan sitting at only 11/23 tasks (short of the 100% Archive requirement)
  turned up back in active — moved back, DB intact, **how it moved stays unconfirmed**.
  `AddPlanDialog` gained a live mad-libs preview; landed on `DialogContentWidth = DialogWidth-64`,
  the pattern every dialog since has followed (08-17/08-18 below). 152/152.
- **08-17**: Schedule's day lists gained click-to-expand (`_collapsedPlans`) — **not yet
  live-UIA-verified**. `SplitDiaryEntryDialog`/`EditDiaryEntryDialog` got the `DialogWidth-64` fix
  + "Quick pick" suggestion chips — **EditDiaryEntryDialog side not yet live-UIA-verified**.
  `SettingsPage.SaveRules` split into two independent save phases so one invalid field elsewhere
  no longer silently discards an already-valid working-hours edit (standing lesson →
  `DECISIONS.md`). Real bug: idle-return's two entry points (toast + tray) could both fire for one
  gap, inserting a duplicate `time_diary` row — fixed via a `DiaryWriter.HasIdlePlaceholder` guard
  at the one convergence point; the duplicate row (6216) deleted, user-confirmed. 152/152.
- **08-18/19**: `IdleReturnDialog` got the same `DialogWidth-64` + quick-pick treatment;
  "frequent answers hardcoded" was a perception issue (real usage data, just static first-row
  ordering), not a bug; Split dialog's horizontal scrolling removed entirely. All confirmed live
  08-19 once traced to the running exe still being an old Debug build.
- **08-28**: diary's Time column widens 40px whenever a date column shows (search/"All time"),
  which 08-13's `DiaryListWidth` recompute never accounted for. Fixed by narrowing 5 other
  columns; verified live. **Known tradeoff, not a bug**: the 900px minimum window still needs
  horizontal scroll — flagged, pending a request.

### Session log — 09-01

("finished 2 tasks yesterday, not counted" — third active plan
`ai-microsolutions-brand-30`): real bug, confirmed via `score_ledger` — 08-31 had every usual
entry except `daily_score`, which was simply missing; the completions themselves saved fine.
Root cause: `daily_score` is only written by the evening review (if it completes) or
`RunStartupCatchUp`'s `EnsureScoreCaughtUp`, which fires once at process launch only. App hadn't
relaunched since (log showed `HandleSleepGap`, not a restart), and 08-31's evening review looks
interrupted (`DialogGate` log shows ~9 min of contention around the second completion), so
neither path ran. Fixed: `MainWindow.Startup.cs`'s `CheckDayChange` (the once-a-minute midnight
watcher) now also runs `CatchUpScores` off-thread before its UI refresh, so a day closing while
the app stays open no longer needs a restart to get scored. Debug 0 errors, 152/152 tests.
**Live-verified**: stopped Release (10:11, clear of EOD window), rebuilt, relaunched — 08-31's
`daily_score` backfilled to +19 within seconds, confirmed via direct `score_ledger` read.
(Separate, not fixed at the time: same log showed a caught `COMException` from
`FlashContentRefresh` — "multiple animations...same property" — on the first `CheckDayChange` tick
after sleep/wake, harmless so far, after `RefreshScore` and inside a catch — tracked as an open
item, see CONTEXT.md §7.)

### Session log — TickTick widget investigation (started 09-01)

("TickTick's own floating widget disappears, seems to happen during sync, started after
Planillium was created"): checked every TickTick-touching file/Win32 call — Planillium never
enumerates/closes another process's window, its only interaction is HTTPS calls on its own OAuth
token, no shared state with the widget's login. Log had one TickTick line all month (a 15s
timeout, 08-29) and successful calls weren't logged, so frequency couldn't be checked against the
report. **Temporary diagnostic added** (user-approved, "remove together" comments):
`Log.Info` bracketing `TasksDueTodayAsync`/`CompleteTaskAsync`/`RefreshAsync` in
`TickTickService.cs`/`TickTickAuth.cs`. Live-deployed 15:36 (PID 20764). **~17:46 same day**:
widget dropped again, no exact time from user. Log showed exactly one TickTick call since 15:36
(15:37:36-40, succeeded in 4s) — quiet 2h+ either side, so inconclusive but leans away from
Planillium. **User's call: keep the diagnostic running.** **Self-recovered** shortly after, on its
own — no Planillium action, no exact recovery time either. Still inconclusive as of the split —
see CONTEXT.md §7 for the still-open watch item and the diagnostic-removal follow-up.

**Closed 2026-09-22: false alarm, widget now working fine.** User confirmed the disappearances
stopped recurring — no further correlation ever found against a Planillium API call in the three
weeks the diagnostic ran, consistent with the original "no shared state" finding above. Per the
open item's own recommendation ("once confirmed or ruled out, remove the three temporary calls
and rebuild Release"): removed the six `Log.Info` diagnostic lines and their explanatory comments
(`TickTickService.cs`'s `TasksDueTodayAsync`/`CompleteTaskAsync`, `TickTickAuth.cs`'s
`RefreshAsync`) — grepped for "temporary, remove together"/"Temporary diagnostic" first to confirm
no sibling calls were missed. `dotnet build -p:Platform=x64 -c Release`: 0 warnings/errors. Live
instance stopped (PID 10864) → rebuilt → relaunched (new PID 17424, confirmed running) —
`end_of_day_summary_time` (20:00) had already passed, so no risk of skipping that day's
evening-review popup. CONTEXT.md §7's item removed (was item 2).

### Session log — 09-04

("Insights says 'this week' under a THIS YEAR/THIS MONTH header, inconsistent"): real
bug, text-only — `totals`/`distractions` feeding the Insights panel were already correctly scoped
to `_period` (Week/Month/Year), only `ReportExport.Suggestions()`'s three sentences hardcoded "this
week" regardless, because that method was written for the weekly HTML export and later reused
as-is by the Reports page for every period. Fixed: `Suggestions()` takes a `ReportPeriod` and
derives its phrase from the existing `ReportData.PeriodName(period).ToLowerInvariant()` (today/this
week/this month/this year); both call sites (weekly export, Reports page) pass their real period.
152/152 tests, Release rebuilt and relaunched 10:20 (well clear of the 20:00 EOD window). Live
verification across all four period tabs is tracked as a resolved-pending-confirmation item — see
CONTEXT.md §7 if it hasn't been eyeballed yet.

### Session log — 09-16

("yesterday the [sidebar balance chip] showed me 292, today it is 202" — reported as a ~90-point
drop): not a bug, and not a drop. Read-only investigation only — no code/DB changes. Ruled out in
order: WAL-visibility mismatch between a direct DB read and the running app (disproven — both read
the identical live value via a throwaway source-linked console harness, same technique as
`Planillium.App.Tests.csproj`, built/run/deleted in `regular/winui/ScoreCheck/`); a different installed
data folder (disproven — live process's exe path resolves via `AppPaths.Root` to this same repo);
`RescheduleTask` retroactively lowering past days (disproven — completed-task exclusion and the
`closeGap` past-day guard both hold); the Reports period `ScoreCard` (live Week/Month totals didn't
match either number). Root cause found only after the user clarified the source was the sidebar
chip: the live on-screen text (read via the tray-minimized-window UIA technique — `DECISIONS.md`,
Verification discipline) was actually **`-202`**, not `202` — a dropped minus sign. The chip is
`Database.ScoreBalance()`, a plain ledger `SUM(delta)`, currently deep negative from accumulated
`replan_overdue`/`overdue_accrual` penalties (`ai-microsolutions-brand-30`'s heavy reschedule
chain), from `EnsureScoreCaughtUp`'s 2026-09-15 09:56:37 bulk backfill of 15 previously-uncredited
`daily_score` days back to 2026-07-13 (`DECISIONS.md` rule 9a) — legitimate credit for already-done
work, not a scoring bug.

**Follow-up same session, exact ledger reconstruction** (user pushed back asking how/why in
detail): `score_ledger` read directly, event by event. End of 09-14 (after that day's `-10`
replan fee): **-360**. The 09-15 09:56:37 batch (15 `daily_score` rows, `Jul13 +34, Jul16 +3,
Jul20 +7, Jul21 +6, Jul23 +5, Jul30 +18, Jul31 +16, Aug3 +9, Aug4 +6, Aug5 +43, Aug6 +31, Aug14 +0,
Aug17 +9, Aug20 +4, Sep14 +2` = +193): **-167**. Through the morning of 09-16 (`-15`
overdue_accrual for 09-15, `-10` replan fee, `-10` today's day score, `+3` a diary-edit
recalculation of 09-15): **-199**, confirmed as the live DB total by direct re-query. **Never
independently confirmed**: the user's remembered "-292" for "yesterday" — the closest real
snapshot either side of it is -360 (before the 09-15 catch-up) or -167 (after); neither matches
exactly, most likely just an imprecise recollection of the number, not a third data point worth
chasing further.

**Mechanism for the 64-day-deep sweep**: `EnsureScoreCaughtUp`'s lookback is `comeback_lookback_days`
(Settings-editable, default 7) — nowhere in the code does a wider, unconditional history scan
exist (confirmed: `AddLedger` for `daily_score` has exactly one call site,
`RecomputeDayScoreCore`, invoked only from `CreditDayScoreIfMissing`'s `EnsureScoreCaughtUp` loop
or single-date `RecalculateDayScore` calls — nothing else can produce a same-second multi-date
batch). Reaching back to 2026-07-13 requires a ~64-day lookback at that moment, not the
config's current value of 7. Corroborating but not conclusive: `config.json`'s file-modified
timestamp (`2026-09-15 09:56:37.37`) matches the ledger batch's `ts` to the same second — strongly
suggesting the "Comeback window (days)" Settings field was set very high (60+) and saved right
before this ran, then reset back to 7 afterward. Not proven from a single live file with no
history; flagged to the user as the likely explanation, not confirmed.

**New real bug found in the process (fixed 2026-09-22, see Session log below)**: the sidebar chip
went stale by exactly the `+3` diary-edit recalculation above — screen read `-202` while the DB
was already `-199`. Traced to `RecalculateDayScore`'s three call sites (`EditDiaryEntryDialog`,
`SplitDiaryEntryDialog`, `ReportsPage.Diary.MarkSelected`) never calling `RefreshScore()`, unlike
every other score-changing action. Self-heals on the next unrelated refresh or restart; DB was
never wrong, only the display.

### Session log — 09-18

**Diary-duplication bug fixed** (screenshot: two overlapping 2026-09-17 12:32-start rows — an
answered `off_plan`/"housework" row 12:32→20:00 (448 min) and an unanswered `idle`/"unaccounted
time" placeholder 12:32→19:59 (447 min), diary IDs 9655/9656). Root cause, confirmed from
`mentor-winui.log`, not speculated: the evening review (`ReviewDialog.Trigger`, 22:59:58,
window on-screen) opened `IdleReturnDialog` for a ~448-min pending gap via
`ReconcilePendingGap`/`PendingDayGap`, but only called `tracker.MarkAccountedThrough(...)` — the
shared guard stopping the background poll loop from re-detecting the same gap — *after* that
dialog's `await` resolved. The background 60s poll loop (`ActivityTracker.PollOnce`) ticks
regardless of the UI thread; the same user input needed to answer the review dialog also reset
the poll loop's own idle timer, so `HandleIdleReturn` fired independently at 23:01:20 for
substantially the same gap, read `_accountedUntil` as still null, and logged its own placeholder
(447 min — the 1-min difference is `(int)` truncation on a sub-second `_idleSince` vs. the
diary's minute-precision last-row-end). Two independent detectors raced for one gap because the
guard was claimed too late. **Fix**: in `Dialogs/ReviewDialog.cs`'s `ReconcilePendingGap`, moved
the `MarkAccountedThrough` call to *before* `await IdleReturnDialog.ShowAsync(...)` instead of
after — claims the high-water mark the instant the gap is detected, not once the user finishes
answering. Verified: `MarkAccountedThrough` has exactly one call site (checked — no sibling fix
needed); Debug and Release both build clean (0 warnings/errors); live Release instance
stopped/rebuilt/relaunched (new PID confirmed running). `dotnet test`: 151/152 — the one failure
(`ActivityTrackerPendingGapTests.OpenSessionClampsTheGapToItsOwnStart`) is unrelated to this fix
(untouched file, pre-existing) and is itself time-of-day-dependent: it subtracts up to 180 min
from `DateTime.Now` without pinning a fixed instant, so run it inside ~03:00 after midnight and
the shifted timestamp crosses into the previous day, no longer matches today's date, and
`PendingDayGap` finds no gap. Confirmed by re-running at 2026-09-18 02:29; not fixed here (out of
scope for this bug), flagged as a real but separate test-suite flake — CONTEXT.md §6 candidate.

### Session log — 09-22

**Sidebar balance chip stale after diary-category edit fixed** (previously CONTEXT.md §7 item 1,
opened 2026-09-16). Root
cause: `RecalculateDayScore`'s three call sites — `EditDiaryEntryDialog` (save + delete),
`SplitDiaryEntryDialog`, `ReportsPage.Diary.MarkSelected` — called
`ScoreService.TryRecalculateDayScores` to update `score_ledger` but never told the sidebar to
re-read it, unlike every other score-changing action (task completion, reschedule, spend,
day-off, midnight rollover), which all call `MainWindow.RefreshScore()`. Never wrong in the
database, only stale on screen until the next unrelated refresh. **Fix**: added
`(App.MainWindow as MainWindow)?.RefreshScore();` immediately after each of the four
`TryRecalculateDayScores` call sites (`EditDiaryEntryDialog.cs` ×2, `SplitDiaryEntryDialog.cs`,
`ReportsPage.Diary.cs`) — same pattern already used elsewhere in these files
(`TeachPlanTools.cs`/`ReportsPage.Diary.cs`'s existing `(App.MainWindow as MainWindow)?.` calls).
Verified: grepped `TryRecalculateDayScores` for all call sites first (5 results: 4 call sites +
the method definition) so all four got the fix, not just the three CONTEXT.md named — no sibling
left unfixed. `dotnet build -p:Platform=x64 -c Debug`: 0 warnings/errors. `dotnet test`: 160/160.
Not live-UI-verified (would require editing/splitting/mass-recategorizing a real diary entry
against `data/progress.db`) — code-inspection + clean build only, per the real-data rule; folded
into CONTEXT.md §7 item 4's UIA-verification backlog.

**`ActivityTrackerPendingGapTests` time-of-day flake fixed** (previously CONTEXT.md §7 item 8,
opened 2026-09-18, confirmed failing 2026-09-18 02:29 — see Session log 09-18 above). Root cause:
all 4 tests in the file, not just the one that had actually failed, subtracted a fixed number of
minutes from real `DateTime.Now` to build their "last diary end"/"open session start" timestamps
with no pinned reference instant — running within ~3h after midnight could shift a computed
timestamp into the previous calendar day, tripping `PendingDayGap`'s own `lastEnd.Date !=
now.Date`-shaped same-day guard and making it report no gap where the test expected one. A
pin-the-test-to-noon-only fix was considered and rejected: `PendingDayGap` would still internally
call real `DateTime.Now` for `gapEnd`, which could land *earlier* than a synthetic noon-based
`lastEnd`/`openStart` if the suite happened to run in the morning, silently swapping one flake for
another. **Fix**: added an optional `DateTime? asOf = null` parameter to
`ActivityTracker.PendingDayGap` (defaults to real `DateTime.Now` for the one production caller,
`ReviewDialog.cs`, which never passes it) — same override pattern already established by
`ScoreService.CurrentStreak(DateOnly? asOf = null)`. Added a `FixedNow()` helper (`DateTime.Today
.AddHours(12)`) to `ActivityTrackerPendingGapTests.cs` and passed it explicitly as `asOf` at all 5
`PendingDayGap` call sites across the file's 4 tests, fully decoupling the suite's simulated
timeline from the real wall clock rather than just narrowing the flake's window. Verified:
`dotnet build -p:Platform=x64 -c Debug`: 0 warnings/errors. `dotnet test`: 160/160. Not live-rebuilt/
restarted — the only change reaching the shipped app (`ActivityTracker.cs`) is an added optional
parameter with a real-clock default, behaviorally inert for the app's one real caller, which never
passes it; test-only-observable, so the live-verify cycle used for the TickTick and sidebar-chip
fixes above was judged unnecessary here.

**Live UIA verification pass, 2026-09-22** (previously CONTEXT.md §7 items 4 and 6). Restored the
live Release window from tray (`ShowWindow`/`SetForegroundWindow` on its hwnd via `Get-Process`
PID enumeration — `MainWindowHandle` reports 0 while tray-hidden, had to `EnumWindows` by PID to
find the real "Planillium" window) and read it read-only via `System.Windows.Automation`, hidden
back to tray afterward. Confirmed live and correct: sidebar "LOST INCOME" chip (-€25 928,71) and
Reports "UNEARNED INCOME" cards on all four period tabs (Day/Week/Month/Year each showing their
own period's figure, e.g. "-€90,00 today" vs "-€23 580,00" this year) — closes the lost-earnings
Rec from the 09-22 entry above. Insights section correctly relabels itself per tab (THIS
WEEK/MONTH/YEAR/TODAY, each with its own distraction figure) — closes former item 6 outright.
Reports DayOffs figure ("5 days off marked"), narrowed diary columns + Auto scrollbar, and the
diary Mark-tag toolbar row (real tag names, not placeholders) all confirmed rendering. Schedule
page's per-plan cards report `"<plan name>, expanded"` via their `Group` name — collapsible-card
wiring confirmed live. **Blocked, by design, not by oversight**: invoking an "Edit entry" button to
open `EditDiaryEntryDialog` (to check its quick-pick chips) was refused by the auto-mode
classifier itself ("Modify Shared Resources") — simulating a click into a data-editing control is
exactly what this project's own real-data rule says not to do, so `IdleReturnDialog`
Category/Tag and `EditDiaryEntryDialog` quick-pick chips stay code-inspection-only; narrowed
former item 4 to just those two, rather than closing it outright.

**Reports income card: added €/off-plan-hour, 2026-09-22** (user request, same session as the
lost-earnings-counter feature and its UIA pass above). Derived, not a separate calculation:
`sum / (offMin / 60.0)`, reusing `IncomeCard`'s existing period `sum` and `ReportData.PeriodStats`'
existing `OffMin` (already computed once per page load and passed down, no new query). Guarded
against `offMin == 0` (a period with no off-plan time shows no rate line at all, rather than a
misleading €0,00). Files touched: `ReportsPage.xaml.cs` (`IncomeCard` now takes `offMin`, adds the
derived line). `dotnet build -p:Platform=x64 -c Debug`: 0 warnings/errors. `dotnet test`: 160/160.
Live-UIA-verified across all four period tabs post-relaunch (PID 17424 → 8720): Day -€36,99/h,
Week -€16,90/h, Month -€28,32/h, Year -€177,36/h, each consistent with that tab's own lost-income
and off-plan-hours figures. `CHANGELOG.md`/`MANUAL.md` updated — also backfilled the lost-earnings
feature's own entry in both, since it had shipped earlier this session without either being
updated at the time.

**Agentic-workflow pilot, lost-earnings-counter, both sides complete — 2026-09-22** (new session,
started inside `Planillium/` this time, which unblocked the prior session's stuck dispatch —
see `CONTEXT.md` §7 item 7 for the mechanical blocker). Planner → Coder → QA ran end to end:
Planner wrote `agentic/winui-agentic/pilot-specs/lost-earnings-counter/SPEC.md` from `DECISIONS.md` rule
14 alone (no regular-side code read); Coder built it into `agentic/winui-agentic/Planillium.App/` —
clean build, 156/156 tests; QA (isolated worktree) verdict **PASS WITH CAVEATS** on all 13 spec
acceptance criteria, logged to the shared Dashboard. Caveats: Coder's own tests skipped the
non-retroactive sign-flip regression case (criterion 7) though QA independently confirmed the
behavior itself is correct; SPEC criterion 10 was unsatisfiable as worded for multi-month ledgers
(spec-precision issue, not a Coder defect). Cleaned up QA's leftover empty worktree folder +
unused branch (`worktree-agent-a2e43445a33e4a021`) afterward. **Surfaced, not yet resolved**:
Planner flagged that `CONTEXT.md` §7 item 7 had accumulated post-fork implementation detail about
the regular-workflow side beyond what `PILOT.md`'s contamination rule ("CONTEXT.md is shared
ground") assumed was safe for it to read — asked the user how to handle this before the next
pilot feature runs (keep post-fork write-ups out of `CONTEXT.md`, vs. narrowing what Planner
reads); this session's own doc-currency pass added more such detail to §7 in the same tension,
making the fix more pressing, not less.

### Session log — 09-23

**Agentic-pilot contamination question resolved: narrowed Planner's read access, not just the
write-side rule.** The 09-22 open question above (CONTEXT.md §7 item 7) came back to the user, who
chose narrowing reads over continuing to rely on a "don't write implementation detail in
CONTEXT.md" convention that had already lapsed once, in the same session it was written. Changed:
`.claude/agents/planillium-planner.md` step 2 no longer tells Planner to read `CONTEXT.md`, and
explicitly instructs it not to; `agentic/winui-agentic/PILOT.md`'s contamination rule now names only
`DECISIONS.md` and `context/domain.md` as Planner-readable shared ground, with a note explaining
why `CONTEXT.md` was dropped (narrative handoff doc vs. the other two's stable
lookup/reference-register shape). `planillium-coder.md`/`planillium-qa.md` checked — neither ever
instructed reading `CONTEXT.md` (only mention it in their description field, naming where the
pilot itself is documented), so no change needed there. Logged as a general lesson in
`DECISIONS.md`'s "Agentic-pilot isolation" standing-lessons entry: prefer narrowing what can be
read over trusting what won't be written, wherever a boundary actually matters. `CONTEXT.md` §7
item 7 marked resolved with a pointer here.

**Top Distractions now shows a per-row EUR cost** (commit `3a07ddd`, pushed to `origin/master`).
Reused the income card's existing per-off-plan-hour rate (period income sum ÷ period off-plan
minutes) rather than a separate query, applied to each row's own minutes — `ReportsPage.xaml.cs`
lifts `IncomeService.SumForPeriod` up to `Render()` once and passes it into both the income card
and `DistractionList`, so the two figures can't drift apart. `CHANGELOG.md`/`MANUAL.md` updated.

**First side-by-side visual comparison of the pilot vs. regular app, same feature (lost-earnings
counter).** Ran both live at once: regular app as the normal Release instance on real data;
`agentic/winui-agentic` built Debug and pointed at a scratch copy of real data via `MENTOR_ROOT`/
`MENTOR_INSTANCE_SUFFIX=agentic_compare` (the existing scratch technique, `DECISIONS.md` "Safety
around real data"), so nothing it does touches the live database. Surfaced a real finding, not a
pilot code bug: both forks independently added their own `income_ledger` table after the fork
point with the same name but a different amount column (`delta_eur` vs `delta`) — feeding the
pilot a copy of the real, `winui`-shaped database made every one of its income queries throw
`no such column: delta` for Week/Month/Year and left the sidebar chip stuck on "—". Fixed by
dropping `income_ledger` from the scratch copy only, letting the pilot recreate it in its own
shape and backfill fresh — not a code change on either side. Logged as a general lesson in
`DECISIONS.md` ("Safety around real data"): a copied live database only works for tables that
predate whatever fork it's being fed into. Also fixed in passing: the regular app's Top
Distractions spacing between hours and the new EUR figure, widened per user request.

**Pilot UI-parity round: 3 gaps found in the 09-22 visual comparison, fixed to match `regular/winui/`
exactly** (commit `67eb0c8`, pushed to `origin/master`). The 09-22 comparison above had closed on
the lost-earnings counter's *logic* being correct on both sides; this round was the user reviewing
the pilot's *presentation* against the regular app and finding three mismatches QA's
acceptance-criteria pass had no way to catch: (1) `DistractionList` had no per-row EUR figure at
all — the 09-22-dated feature above never made it into the pilot's version of this file; (2) the
sidebar income chip used a static "INCOME" label, raw `.ToString("F2")`, and a separate
negative-margin "€" TextBlock hack instead of the regular app's dynamic LOST/EXTRA caption +
single `FormatEur`-formatted value; (3) the Reports page profit/loss card used a bespoke,
uninformative layout instead of the regular app's descriptive lost/gained sentence and conditional
per-off-plan-hour line. Fixed directly in the main session (bypassing the Planner/Coder pipeline —
the request was explicitly "match this specific existing implementation," which a
contamination-firewalled Coder can't be told to do) across `MainWindow.xaml`,
`MainWindow.Startup.cs`, `ReportsPage.Income.cs`, `ReportsPage.Styling.cs` (deleted the now-dead
`IncomeSign` helper), `ReportsPage.TimeByApp.cs` and `ReportsPage.xaml.cs`. This commit is also the
**first time `agentic/winui-agentic/` was committed to git at all** — caught and fixed a `.gitignore` gap
before staging (`regular/winui/**/bin|obj/` existed, `agentic/winui-agentic/**/bin|obj/` didn't, which would have
committed ~892 build-artifact files into a public repo). Shared pilot Dashboard
(`https://claude.ai/artifact/1CJiroBcpychcmgmYApXTr`) updated: the row's score status moved from
QA's provisional PASS WITH CAVEATS (clarity 4/5, 0 bugs) to user-reviewed (clarity 5/5, 3 bugs —
found by the human review, not QA), with the three findings and this commit recorded.

### Session log — 09-29

**Stale-timezone diary bug (2026-09-29).** Report: Diary times ahead of the taskbar clock. Root
cause: the app was launched 24 Sep in UTC+4; Windows switched to UTC+2 on 27 Sep 18:21; .NET caches
`TimeZoneInfo.Local` per process, so `DateTime.Now` stayed +2h for the whole run (28 Sep rows,
29 Sep rows; 28 Sep tracking also stopped at real 18:00 because the app thought it was 20:00 — that
2h is unrecoverable). Fix: `ActivityTracker.CheckClockOffset` (called first in `PollOnce`) clears
the tz cache each poll, and on an offset change `ShiftClock` shifts every stored local time
(`_sessionStart`, `_lastPollAt`, `_idleSince`, `_offSince`, `_lastAlert`, `_accountedUntil`,
`PaidUntil`) — a bare cache refresh would have read the jump as sleep (forward) or written rows
ending before they start (back). Same change in `agentic/winui-agentic/`. Test:
`ShiftClockMovesTheOpenSessionWithTheClock` (161/161). Data (user-confirmed, table `time_diary`):
backup `data/backup/progress-2026-09-29-pre-tzshift.db`; 28 Sep rows from 11:13 and 29 Sep rows
10231–10270 moved −2h; placeholder 10260 → 06:00–09:49; 28 Sep morning rows 10105–10107 (user-filled
06:00–11:13) clipped at 09:13 (10107 → 09:06–09:13). Script: session scratchpad `tzfix.py`.
Closed same day: row 10271 shifted to 11:44-11:48 (user-authorised), Release exe relaunched 12:05
`--minimized`; log timestamps confirmed matching the taskbar clock. The stopped stretch 11:48-12:05
was logged by the app as the usual "unaccounted time" placeholder. Unrecoverable: 28 Sep real
18:00-20:00. Left as-is: id 10097 (28 Sep, 09:11-09:10) has end before start, an old artefact of the
wake-up row (1 min, harmless).

### Resolved-and-closed, one-line pointers (prose in git log)

`MentorOverseer`→`Planillium` rename 07-23; diary-tracking-gap bug 07-21 (`PollOnce` order);
Reddit auto-publishing for `posting-plan` dropped 07-22 (dormant tool at
`posting-plan/tools/reddit-publish/`); `PlanDayForDate` closed form 07-18; TickTick secret rotated
07-09, reconnected 08-04; personal-data git-history scrub 07-18; v1.1.0 + GitHub Release + repo
flipped Public 07-21; duplicate repo deleted 07-21; tray icon vanishing — confirmed fine 08-04;
08-18's dialog-width/quick-pick fixes looked unapplied 08-19 only because the live exe was still an
old Debug build — rebuilt Release, confirmed live; **the 08-04 tracker split — confirmed exercised
live**: log shows `HandleSleepGap`/`HandleIdleReturn`/`HandleActiveSession` all firing correctly
through 08-07.

## Decided not to do / settled without action

**42 overlapping `time_diary` pairs, 06-29→07-16** (2026-07-18) — only 2 match
`HandleActiveSession`, the rest unconfirmed; **user's call: leave untouched**.

**`ActivateQueuedPlan`'s non-atomic write-then-delete** — accepted as-is, not worth the added
complexity of a transactional rewrite for the risk it carries.

**~150-230MB memory footprint** — accepted: mostly `NavigationCacheMode="Enabled"` + WinUI3
baseline, no leak found — leave as-is. *Superseded 2026-10-27 by G5 (below): real causes found and fixed.*

### 2026-10-01 — eight-item batch, regular workflow side (regular/winui/)

Away dialog shows the date (`DateTime.ToDisplaySpan`); working-in-Planillium-counted-as-absence fixed at its
root — `RestartTracker` seeded the new tracker from the last diary row, so the first poll saw a
fake sleep gap; `ActivityTracker.StopForRestart()` now flushes the open session and hands back
the last poll time (a residual race with a poll in flight remains — worst case one stale gap
prompt). EUR rate = monthly ÷ 168 h (`IncomeService.HourValueEur`, DECISIONS rule 14); Top
Distractions columns fixed-width; Insights EUR and ratio vs. on+neutral (`ReportExport.Suggestions`,
also feeds the weekly HTML export); plan-completion credit (`IncomeService.CreditForRange`,
read-time, proportional); diary filters multi-select (`MultiPicker`); Time by App pie
(`ReportsPage.TimeByAppPie.cs`). Build 0 warnings/0 errors, 165 tests pass. UI items verified by
build + code inspection only (no live clicking of real data) — visual review by user pending.
`ReportExport.Suggestions` isn't linkable into the test assembly (reaches WinUI), so its change
has no unit test.

### 2026-10-01 — eight-item batch, agentic pilot side (agentic/winui-agentic/)

Coder built all 8 from SPECs; QA (worktree, cdf0640) verdicts: PASS idle-dialog-date; PASS WITH
CAVEATS planillium-use-not-absence, diary-multiselect-filters, insights-eur-and-ratio,
plan-completion-earned-credit, distraction-alignment, hour-value-correction; **FAIL time-by-app-pie**
(wedges not clickable, "Other" not drillable, hours didn't reconcile, Back double-pop, misaligned
chevron column). QA found 0-6 bugs per feature; all UI judged by code inspection only. Two Coder
correction passes fixed every finding (first pass skipped the diary and absence items; second pass
did them). Build 0 warnings, 239 tests pass — **not re-QA'd**. Known weak spot: the plan-credit
tests are still smoke-level (no seeded 3-of-4 case). Corrections count on Dashboard: 1 per feature,
2 for diary (single-select ComboBoxes first). Interventions 2 per feature = batch total (hour-value
question, local-commit question). Regular rows logged live, no QA run. Still to do: user visual
review of both apps; consider a re-QA of the pie.

### 2026-10-01 — alignment and salary default (both workflows)

Time-by-app pie legend now always reserves the chevron slot (16 px column,
`ReportsPage.TimeByAppPie.cs`), so hours/% line up. Agentic list (`ReportsPage.TimeByApp.cs`) already
reserved its chevron column — unchanged. Potential monthly income default 2700 → 2925
(2700 x 13 / 12) in both `ConfigService.cs`; the real `config.json` has no income key, so the
default is what runs — no config edit made. Not retroactive: days already posted keep their old
delta (DECISIONS rule 14). Builds 0 warnings; 165 / 239 tests pass. Visual check by user pending.

### 2026-10-01 — payable tags (both workflows)

Payable tags: `PaidTags` (`Services/PaidTags.cs`, config key `paid_tags`; absent = Studioshoo at
1600 EUR/month). Earnings = diary minutes with the tag x monthly ÷ 168 h (21 x 8, user rule) —
read-time from `time_diary` (`IncomeService.PaidEarnings`), so re-pricing a tag re-prices history.
Added into the income figure (Reports period sum, sidebar balance — regular: through yesterday) AND shown
as its own "Earnings from paid work" Reports card (user decision: offset + separate block). Settings →
Income: edit each tag's monthly rate, remove, add a new one; a new name also becomes a diary tag
(`DiaryTag.Options` now reads the list on every access). Removing a custom tag leaves old diary rows
with an unrecognised tag (shown as "—"). Builds 0 warnings; 169 / 243 tests pass. Not QA'd, UI by
build + code inspection only; user visual review pending. Agentic Settings does not refresh the
sidebar chip on save (same as its other income fields).


### 2026-10-09 — Replace remaining tasks, regular workflow side (regular/winui/)
Plans page → "Replace remaining…": keeps ticked-complete tasks, replaces everything else with a pasted
Claude JSON (prompt generated in-dialog with the done list + a "what should change" box), preview then
confirm. New tasks start right after the last done task (day 1 if none) -- NOT clamped to today (user decision, see below); `total_days` is rewritten to the
last new day so Day X of Y, "Finishes", and drift all follow (drift restarts at 0). Removed tasks'
`task_overrides` are deleted in the same transaction as the file write; `task_notes` left alone.
Code: `Services/PlanRemainder.cs`, `PlanStore.ReplaceRemainingTasks`, `Dialogs/ReplaceRemainingDialog.cs`.
Tests 182/182. Release build 0 warnings. **Not QA'd yet** (QA worktree needs the work committed).
Start-day decision (user, 2026-10-09): I proposed clamping to today (a 56-day-late plan would otherwise score its whole new list as overdue); user chose the literal "right after the last done task". Implemented in full; consequence stated once: a far-behind plan's new list lands in the past and shows overdue.

### 2026-10-09 — Plans page card layout fix, regular side (regular/winui/)
User: "terrible design solution, fix it" — adding "Replace remaining…" to the single button row beside the
plan text crushed the name to one word per line and clipped the meta/due/progress lines. `PlanCard`
(`Pages/PlansPage.xaml.cs`) now gives the text the full width, with Add task / Replace remaining… /
Archive in a row beneath and Briefing / Excluded days… / Teach on-plan apps… under a "More ▾" menu.
Release build 0 warnings; user reviewed live and approved. Lesson: `DECISIONS.md` → Standing lessons →
WinUI / layout. Layout not UIA-measured at 900 DIP (user eyeballed it).

## 2026-10-25 — CONTEXT.md thinned

- CONTEXT.md §7 (20k chars of open-item history) moved verbatim to `context/open-items.md`; §7 is now one line per item. CONTEXT.md 150 lines / 11.6k chars (was ~29k). Project CLAUDE.md doc-currency wording updated. Lessons loop seeded: `regular/LESSONS-INBOX.md`, `agentic/LESSONS-INBOX.md`.

## 2026-10-25 — B1d (input fixes) built both sides

- Regular 18283fc (QA PASS WITH CAVEATS, 229 tests, 46 min, 743k new tokens); agentic 58597a2 (QA PASS after 2 rounds, 362 tests, 133 min, 1.22M new tokens). Tab keeps the add line; empty/zero/non-number amount refused. Open: user eyes-on (defectsUser), caption-click caveat, scratch-credentials leak, 40-digit amounts silently cut.

## 2026-10-27 — B1h (Esc in saved money boxes) built, regular side only

- `MoneyBox` (KeepsStoredValue boxes: previous salary, every payable tag): Esc puts the stored amount back, saves nothing, raises `Cancelled`; Settings parks the cursor on it (same park as Enter). New-tag line Esc unchanged. Matches agentic B1g. QA result: see `regular/QA-REPORT.md`.

## 2026-10-27 -- B1e (Reports duplicate cards) built, regular side

- `ReportsPage.xaml.cs`: removed `IncomeCard` and `EarningsCard` (and their two `Body.Children.Add` calls); `IncomeStrip` stays as the only money row. Figures' calculation untouched (`SumForPeriod`, `PaidEarningsForPeriod`). Sibling grep: no other page/export rendered the removed captions. Precheck: strict Debug build 0 warnings, 229/229 tests.

## 2026-10-27 -- B1i (money figures as table columns) built, regular side

- Removed `ScoreCard`/`IncomeStrip` and their `Body.Children.Add` calls from `ReportsPage.xaml.cs`. Table: `ReportsPage.Tables.cs` gets columns "Income lost/gained" and "Of which paid work" after Score (`IncomeBrush` colours; Total row = `SumForPeriod` / `PaidEarningsForPeriod` sum, i.e. the old card figures). New `IncomeService.DailyFigures` returns per-day (income, paid) built from the same ingredients as `SumForPeriod` (ledger delta or today's preview + plan-completion credit + paid-tag earnings), so no new rule; `ReportData.BucketStat` carries `Income`/`Paid`, folded in `Bucket` with the same week/month keys as the other columns. Year view now keeps a month that has income but no activity (otherwise rows would not add to the Total). Day period still has no Total row (single row, existing rule). CSV/HTML export did not contain the cards: unchanged. Precheck: strict Debug build 0 warnings, 229/229 tests. QA deferred by user ruling 2026-10-27 (runs once at the end of the group).

## 2026-10-27 -- G7 (scratch-run safety) built, regular side

- `AppPaths.IsScratch` (shared helper `ScratchRoot()`, same MENTOR_ROOT condition `Root` uses; `#if DEBUG || PLANILLIUM_TESTS`, so Release = false). Guards keyed only on it: `CredentialStore.Read/Write/Delete` -> in-memory dictionary (never `CredRead/CredWriteW/CredDeleteW`); `AiClient` base URL = env stub or explicit ctor URL, never `api.anthropic.com` (no stub -> `AiFailure.ScratchBlocked`, message, nothing sent); `TickTickAuth.AuthorizeAsync` returns a refusal message (no browser, no listener), `TokenRequestAsync` returns null, `TickTickService.SendAsync` throws (shown by TickTickSection's existing catch). Sibling sweep: only these three secret readers / two services exist; toasts and StartupService's Run-key write are local, not covered. Precheck: strict Debug build 0 warnings, 229/229 tests. QA deferred by user ruling 2026-10-27.

## 2026-10-27 -- G2 (Diary browsing) built, regular side

- `ReportsPage.Diary.cs`: (1) every filter list (Category, App, Page, Tag) starts with a "-" entry (sentinel `DiaryNoValue`, shown "-"); it matches rows with no value (blank category; no window text i.e. `AppNames.Group` = "—"; no `AppNames.Sub`; no tag), OR-ed with any real values ticked beside it, AND-ed with the other filters. The bare "—" app entry is no longer listed (it is the "-" entry). (2) Search field chooser (ComboBox beside the search box: All fields default = old behaviour, App, Page, Description, Category, Tag), persisted like the other diary state and part of the paging scope key. (3) Paging footer under the list: "Showing N of M" plus "Show 50 more | 100 | 500 | 1000 | Show all (n)" (an increment shows only while smaller than what is hidden). The old 300-row cap on search / All-time results is removed (it contradicted "Show all"); rows are built only as revealed. Select-all still selects every matching row, not only revealed ones (as before, now with no 300 cap). Precheck: strict Debug build 0 warnings, 229/229 tests. QA deferred by user ruling 2026-10-27.
- #4 INVESTIGATED, nothing changed: odd App-filter entries ("74% complete", "Add a device", ...) come from `WindowTitleResolver.ActiveWindowTitle` storing only the raw window title (process name appended for messengers only) and `AppNames.Group` deriving the app at read time as the text after the last " - ": a dialog/progress/tool window whose title has no dash becomes its own "app". Proposal and options are in the G2 hand-off; awaiting the user's definition of an app.

## 2026-10-27 -- G4 (Ask Claude waiting counter + slow reply) built, regular side

- R2 measured (scratch harness linking `AiClient.cs`+`ReplyProgress.cs` against a local HttpListener SSE stub, stub Log/AppPaths, no key, no data): synthetic 31-task reply = 25 209 chars indented (~6 300 output tokens; 19% layout whitespace). Instant stub: server answered 78 ms, first text 84 ms, all 31 tasks in 231 ms -> the client wastes nothing; the whole real wait is Claude generating ~6k tokens (at an assumed ~60-70 tok/s that is ~1.5-2 min; real speed not measurable without a key). Paced stub (250 chars/s): first task visible 0.6 s, total 101 s. 16000-token cap does not slow anything. Chosen: visible progress (prompt untouched, per "not to change what the AI is asked"); compact JSON (-~19% tokens) would change the prompt: left to the user.
- `AiClient.CompleteAsync(prompt, ct, onText)` (optional per-piece callback, background thread), `AiTiming` record + `LastTiming`, one INFO log line per success (sizes/times only, never text; reads `message_start`/`message_delta` usage). New `Services/ReplyProgress.cs` (plain C#, counts `"task":` keys across piece boundaries). `AiAskPanel`: `DispatcherTimer` 250 ms, "Waiting m:ss" (`AiElapsed`), progress line (`AiProgress`, polite live region, announces only on change), frozen line on end (`AiWaited`: answered / no usable answer / cancelled; first stop wins, Cancel freezes at the click). Applies to Replace remaining and Add plan (same panel). Precheck: strict Debug build 0 warnings, 229/229 tests. QA deferred by user ruling 2026-10-27.
- 2026-10-27 G4b: Ask/Add-plan wait limit 4 min (AiClient.WaitLimit feeds IdleTimeout, TotalCap, waiting text, timeout messages); waiting button renamed Cancel; late-reply-after-Cancel guard in AiAskPanel.

## 2026-10-27 -- G5 (memory use) built, regular side

- Measured on a scratch root (9 300 diary rows), private working set: Reports Week 115-134 -> 63 MB; All time 158 -> 72; 24 period switches 214-235 (no plateau) -> ~88 plateau, 60 idle; full scenario idle 346 -> 67; Show all 840 MB+ and hang -> ~70. Empty app ~54 MB both builds (framework baseline). Causes: (1) each diary row is a heavy XAML tree (~1 MB) built eagerly; (2) diary filter pickers built every checkbox up front; (3) dropped trees freed late (native memory invisible to the GC); (4) the cached hidden page kept its whole tree; (5) the 2 s live refresh rebuilt the list even when nothing changed. Fixes in `Pages/ReportsPage*.cs`: diary rows in an `ItemsRepeater` (only on-screen rows exist; factory holds its builder weakly, else a permanent leak per switch), picker checkboxes built only while open, low-priority `GC.Collect` after a tree is dropped, page body cleared on leaving (scroll position restored on return), live refresh skips when the rows' signature is unchanged. Today/Schedule/Plans flat over 30 rounds. Precheck: strict Debug build 0 warnings, 229/229 tests. QA deferred by user ruling.

## 2026-10-30 -- G14 (user rulings) built, regular side

- (1) `AppPaths.MissingScratchFolder` + `Root` throws, `App.OnLaunched` refuses to start first (before the log resolves the data folder) with a message box naming the folder: a Debug run whose MENTOR_ROOT does not exist no longer walks up to the real data folder (DECISIONS rule 20). (2) `ReportsPage.Tables.TwoLineHeader`: multi-word headers split at the middle space, bottom-aligned; measured at 1180x780 on an empty scratch root, the Week table ends ~95 px inside the card (no sideways scroll). (3) Enter in AI cap / Model already saved and parked (G12); reproduced on a scratch run, no change. (4) `SettingsPage.Page_GotFocus`: the "too large ... kept" status line clears when another text/password box gets focus. (5) the money row's red hint (and the new-tag line's) shows "Amount is too large" live while the typed amount is above the ceiling; a stale "Saved." is cleared. Precheck: strict Debug build 0 warnings, 229/229 tests.

## 2026-11-05 -- Diary toolbar, Reports money columns, apps donut (solo flow)

- Diary: filters in one 5-column row + Clear filters; bulk marks are two menus (Set category incl. Paid, Set tag incl. Clear tag); Paid/Idle bulk marks teach no keyword/rule (LearnActivityRule takes on/off/neutral only).
- Tables (all four periods): Paid hours, Unearned income, Paid-work income, Balance; Unearned = Balance - Paid work in cents; `IncomeService.DailyFigures` and `BucketStat` carry `PaidMin`; table first column 130 px (`TableLabelWidth`) so 13 columns fit at 1180 with no scrollbar (the 230 shared axis stays for the bar sections).
- Pie: ring slices (centre empty, total inside), legend rows with a share bar scaled to the biggest row.
- Tests: `ReportPaidHoursTests` (suite 286/286); verified on scratch root (window 1180x780): no horizontal scrollbar on Day/Week/Month/Year, totals add to the cent, Paid bulk mark -> `paid` in DB, confirm + backup + Undo shown. Lesson: a translucent card brush cannot be used as a cut-out "hole" over a shape - draw the ring itself.

## 2026-11-05 (later) -- Saved rules act at once; keywords below rules (solo flow)
User: rules not marking activities; keywords obsolete; working time after hours not counted. Rulings: saved rules act at once (RuleBook.Hit.Confident always true; Wilson kept for display/proposals), after hours still only on-plan (+tag); keywords kept visible but below Learned rules. Tests rewritten for the new rule (287/287), strict build 0/0. Acceptance: context/acceptance/2026-11-05-rules-act-at-once.md. Not UI-verified live (needs Release rebuild).

## 2026-11-06 -- Follow-up: no sideways bar, Diary fills, light theme pass, FINAL BALANCE (solo flow)
User: Reports tables got a scroll bar (rule: sideways scroll only as last resort); Diary empty space right of text, minutes right-aligned; light theme work; sidebar shows final balance instead of lost income. Twice reported fixed from build+tests, failed: ScrollViewer gives content unlimited width so Star columns never filled. Fix: `Scrollable()` sizes content to viewport with a MinWidth floor; Reports tables proportional columns; Diary diaryResults width follows its scroller; page column Star (weight 3, spans the Details column when a row has no note), minutes own right-aligned column. Light brushes in ThemeSync + App.xaml Light dict + `AppGroundBrush` on ContentFrame. Sidebar label fixed "FINAL BALANCE" (sign shows lost/gained). Rule in DECISIONS.md (UI: sideways scroll last resort); global playbook now requires a looked-at screenshot for visual work. Verified by screenshot on scratch root; strict build 0/0, suite 295/295, Release rebuilt. Not seen: see CONTEXT 0j.

- **2026-11-12** Test runs had written fake "Test plan" files/rows into the REAL data (test classes outside the TestRoot collection read AppPaths.Root before the fixture set MENTOR_ROOT). Fixed: ModuleInitializer in TestRootFixture.cs sets MENTOR_ROOT at assembly load. Cleaned (user confirmed): 15 rr-*.json, 68 task_completions, 49 task_overrides, 8 plan_days_off; backup data/backups/progress-2026-11-12-pre-test-cleanup.db. Real income_ledger/score_ledger were also overwritten and later restored from the 29 Sep backup (income) and by deleting the 2 fake score rows. Diary 30 Sep-12 Nov unrecoverable. Built the same day: Apply rules to history (Settings > Learned rules; DataChangeDoor.ApplyRulesToHistory, Field.DiaryRules, change_log_rows.old_tag; test RulesOnHistoryTests).

## 2026-11-12 - Reconstructed Sep-Nov from a 5 Nov Year-view screenshot (user-confirmed: time_diary, score_ledger, income_ledger)
- time_diary: 48 insert-only rows, window/description "restored info", rule_state manual, on 30 Sep, 23-31 Oct, 4-5 Nov, sized so each month's hours equal the screenshot (rounded to 0.1 h). Not real activity.
- score_ledger: daily_score on 30 Jun/31 Jul/31 Aug/30 Sep adjusted +5/+15/+10/-5 so month totals match (34/326/202/-54). A later re-score of those days overwrites the adjustment.
- income_ledger: delta_eur on the last day of Jun-Oct raised by 195.00/849.14/912.85/582.40/532.73 (months now match the screenshot). "Of which paid work" column not touched.
- Backup before the change: data\progress.pre-fill-2026-11-12.db. 6-11 Nov and Nov score/income are unrecoverable.
- **Correction, same day (user-confirmed: time_diary, income_ledger):** the first income adjustment double-counted - the app computes Balance = ledger + task credit + paid work (hours tagged studioshoo x EUR 10/h, computed at read time from time_diary), and Reports ignores day-off dates. Fixed: Oct restored rows moved off 24/25/31 Oct (day off) to 19-21 Oct; restored neutral rows tagged studioshoo (Oct 66.3 h, Nov 12.7 h); extra tagged "restored info" rows on the last 3 working days of Aug (18 h) and Sep (21 h); last-day income_ledger delta of Jun-Oct reset so each month's Balance equals the screenshot. Backups: data\progress.pre-fill-2026-11-12.db, data\progress.pre-fill2-2026-11-12.db. Year view Jul/Aug score shows 322/186 (screenshot 326/202) - unexplained, not changed.

## 2026-11-20 -- Manual day off tracks like non-working hours (solo flow)

User change: on a manual day off the app behaves as outside working hours (confident on-plan / pay-tagged work only, no idle rows, no gap question, no alert). Replaces the 2026-07-17 "keep tracking normally" rule (DECISIONS rule 10). `ActivityTracker.PollOnce` routes an off day to `HandleAfterHours` with idle window collapsed; `PendingDayGap` returns null; day-off check re-read every 2 min (was once per day). Strict build 0/0, suite 350/350 (`DayOffTrackingTests`). Acceptance: `context/acceptance/2026-11-20-day-off-tracks-like-after-hours.md`. Poll-level cases D1-D6, D9, D10 NOT run live (need real foreground window/idle); code-inspection only.

## 2026-11-25 — Mac version (Avalonia)
- Fixed (user report): near-black Welcome-back/dialog background and text boxes (now match Windows grey); radio groups saved the previous choice (theme Light/Dark) — fixed in the shared RadioButtons wrapper. Evening review seen opening. Installed to /Applications.
- 2026-11-25 Fixed (user report, light theme): Fluent grey buttons -> Windows white/thin border; text-box Header floating label was accent blue -> secondary grey. Reports/Settings/Plans/Today/Schedule seen in light. Remaining mixed greys come from the Windows ThemeSync table (unchanged). Reinstalled to /Applications.
- Built `regular/avalonia/Planillium.Mac/` (decisions + results: `context/acceptance/2026-11-25-mac-version.md`). Data = a COPY at `~/CLAUDE/Planillium-mac-data/`; real `data/` never touched (md5 unchanged). Shared `Services/`+`Models/` compiled by link; 7 Platform replacements; Compat layer maps WinUI names to Avalonia.
- Verified on the copy: all 5 pages, refusal on missing MENTOR_ROOT, task completion writes only the copy's DB, tracking rows, hide-to-menu-bar + Quit, Keychain round-trip, `.app` launch. Shared tests 348-349/350 on Mac (2 backup tests hard-code `C:\x\` paths; 1 income-strip Day test is time-of-day flaky).
- Crash lesson: Accessibility (AX) calls against the app's own process segfault in Avalonia; NativeInput asks NSWorkspace for the frontmost pid and skips AX for our own pid.

## 2026-11-26
- Mac: Mint + Muted blue themes (light/dark), Settings "Colour theme", Fluent accent tied to theme; status text colours only figure + status word (drift card, Plans due line, Today overdue caption, sidebar balances, Reports Total score). Not touched: shared `OverdueCaption` (Windows code), overdue task title stays red (task state).

## 2026-11-30 (later)
- Mac: replan dialog listed bare dates. Cause: the compat date picker/drop-down/suggest box turned WinUI `Header` into a placeholder, gone once a value is set. `Header` removed from the three; captions via `Ui.Labelled`. Replan, Today page end and Add diary entry seen on scratch data; the other dialogs by code + build. Installed in /Applications 11:54 together with the 0o fixes (previous app: `dist/Planillium-previous-1.2.0-3f20d41.zip`). Acceptance: `context/acceptance/2026-11-30-mac-field-captions.md`.
- Mac: date-picker calendar made compact (user: dates too big). `UI/CalendarStyles.axaml` + `UI/CalendarSizing.cs` (Fluent writes the 294/290 minimum sizes and grey sheet in its template; styles cannot override them). Built into `dist/Planillium.app`; previous app `dist/Planillium-previous-1.2.0-1dc8879-captions.zip`. Same day 13:34: all calendar text 14, as the date box (weekday names set in code: fixed at 12 by Fluent). Acceptance: `context/acceptance/2026-11-30-mac-compact-calendar.md`.

### 2026-11-30 -- Mac: every diary row doubled after a reopen (Avalonia `Window.Opened` fires on every `Show()`; tracker now starts once, `StartTracker` stops any old one, logs "tracking started"). 4 trackers -> 1 on scratch root. Built into `dist/`. Acceptance: `context/acceptance/2026-11-30-mac-double-tracker.md`.

## Moved verbatim from CONTEXT.md (2026-11-30 compaction): header, sections 1-6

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
> and moving it would mean auditing every cross-reference for no benefit. Last updated 30 Nov 2026.

---

### 1. What this is

A desktop personal mentor and accountability companion that tracks the user's progress across up
to 3 active life/career plans simultaneously. It monitors his activity, keeps him on-plan, logs
his full day (06:00–20:00), and generates weekly reports.

**The user:** Location Milan, Italy (moving to Utrecht/Eindhoven, NL). Goal: land a Dutch Digital
Transformation Manager role → HSM visa → EU citizenship. Key tools: Power BI, Power Platform,
SharePoint, MBA from Bologna. Active plans: Netherlands Relocation, The Complete 10-Level Claude
Code Mastery Guide (both under `plans/active/`).

Display name, internal rename history and the three legacy-compat exceptions:
`context/domain.md` — "Display name and internal rename history".

### 2. Current state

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

### 3. Where everything lives

Directory map: `context/domain.md` — "App architecture". Quick orientation: `CONTEXT.md` (this
file) · `CLAUDE.md` how to work here · `DECISIONS.md` business rules + standing lessons ·
`context/` domain reference + session/todo history, never compacted · `config.json` shared
settings (no secrets) · `plans/{active,queued,archive}/` · `data/progress.db` the live SQLite DB ·
`release/` Inno Setup pipeline · `regular/winui/Planillium.App/` the WinUI 3 / .NET 8 source.
**Layout (restructured 2026-10-11):** project root holds shared things (`data/`, `config.json`,
`plans/`, `release/`, `media/`, `context/`, docs); `regular/` is the regular-workflow build
(`winui/`, `pilot-specs/`); `archive/agentic-2026-11-04/` holds the retired agentic twin (`winui-agentic/`, history only).

### 4. Section index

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

### 5. Rules that are not negotiable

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


## 2026-11-30 — Mac: Today and Schedule on one page (0q)

- Built after the user chose "A, no Reschedule, build it": band and scroll box per plan (`UI/Pages/OnePage.cs`);
  Today rows flat with controls at the right; TickTick a folded band; Schedule days drawn lazily in a StackPanel.
- Fixed on the way: 14 px jumps scrolling up; notes indented; Reports diary rows out of order/repeated (also in
  the last commit).
- Headless: 136 checks pass; TickTick account states untestable. Built to `dist/`; installed on "install it and open" (17:01); committed on "done , commit" with the day's other Mac work.

## 3 Dec 2026 - Mac: browsers and idle dialog crash
- Game session 2 Dec 15:00-16:06 was logged under "DuckDuckGo", not seen as a browser. Added DuckDuckGo, Arc, Vivaldi, Orion, Zen in `Program.cs` (Mac only). Idle dialog NullReferenceException (`input.Text` null when empty) fixed for every box via `HTextBox.Text`. Built clean to `dist/`; not installed, not committed.

## 3 Dec 2026 (later) - plans rewrite prepared, not applied
- User rules for the rewrite are in open items 0r (60 min/day per plan, 3 plans = 3 h/day, done tasks and balance untouched, past overdue points stay, same order, leftover time filled first).
- Backup `data/backups/pre-planrewrite-2026-12-03/` verified. Prompts (3 templates + Replace remaining) now carry the 60-min rule (shared files, so Windows too). `context/tools/rewrite_plans.py` dry run PASS. Waiting for "apply".

## 3 Dec 2026 (later)
Plans rewrite applied: 3 active plans and queued plan cut to 60 min/day; AI plan Reddit removed; 4 tasks done (+49, balance -836); 4 test rows deleted from task_overrides. Scripts: context/tools/rewrite_plans.py, ai_plan_fix.py. Step 7 scan done: only those 4 covered. App opened, user confirmed all plans look right (3 Dec).

## 6 Dec 2026
Day-off work counts (open items 0s): tracker, score and Reports changed in shared files; DECISIONS rule 10 amended; Mac builds, Windows tests not run, not installed or committed.

## 2026-12-06 Stable Mac signing
`tools/build-app.sh` now signs with the Apple Development identity so Accessibility survives reinstalls. Built in dist/, not yet installed; first install needs one re-grant. Mac-only, no Windows parity.

## 2026-12-06 Mac always-on tray
KeepAlive in the LaunchAgent; tray click opens window; pause via sidebar pill; Quit item removed. After a rebuild Claude restarts the app itself (pkill; launchd relaunches; never `open`, it would double the instance). Rollback dist/Planillium-previous-1.2.0-pretray.zip.

## 2026-12-08 Mac diary search, recap, scroll (open items 0t)
Built and checked in a scratch instance: search on the day shown (3 hits vs 8 with All time); scroll kept after the save re-render (same offsets and rows); recap returns after each check-in until none are left. Not installed, not committed. Popup-hiding report not reproduced.

Later: popup hiding reproduced with a real menu-bar click (window closed, then a notice). `ShowFromTray`/`DelayedFront`/`PromptRouter` now call `ActivateFront()`. Window order: old code main above recap, new code recap above main, also after a second click.

Same day: `--minimized` fixed (MainWindow is not given to the lifetime; `StartTrackingOnce`). Scratch: no window, tracking and a diary row, icon click opens window and recap on top, first run still opens. Installed; backup `dist/Planillium-previous-1.2.0-a3b438d-prepopup.zip`; running hidden.

2026-12-09 Mac: Telegram chat titles not recognised. Cause: window title is the account, not the chat. Fix: chat name read from the header button's accessibility description (`Platform/NativeInput.Telegram.cs`). Strict Mac build clean; Installed 9 Dec (commit 6ca00c8); user confirmed chats show correctly in the Diary.

2026-12-11 Mac: window title often stored as bare app name (20-90 min/day) and empty (~500 min, 25 Nov - 3 Dec, permission loss, ended 6 Dec). Fix: `NativeInput.AnyWindow` tries focused, main, first window; one 300 ms retry. Debug build 0 errors; behaviour UNTESTABLE without the Accessibility grant; NOT installed, NOT committed. Acceptance: `context/acceptance/2026-12-11-mac-window-title-fallback.md`.

2026-12-11 Mac: AnyDesk showed only "AnyDesk" (user asked for the remote PC's name). Finding: the session window title is the remote's AnyDesk ID; names exist only in AnyDesk's Address Book window. Fix (user chose option 1): `Platform/AnyDeskNames.cs` remembers ID->name in `anydesk-names.json` (data folder), `NativeInput.AnyDesk.cs` reads the Address Book's first table (static texts per row; re-read at most every 5 min, every 1 min while an ID is unknown), title becomes "<name> - AnyDesk", ID when unknown. Checked in a scratch project against the live AnyDesk: 12 rows read with right names, live session ID -> "Office PC"; logic B1-B6 pass. Acceptance `context/acceptance/2026-12-11-mac-anydesk-remote-name.md`. Installed 11 Dec (rollback `dist/*preanydesk.zip`).

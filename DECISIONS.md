# Planillium — Decisions & Standing Lessons

> **Lookup register, not a read-through.** `CONTEXT.md` is the file to read start to finish every
> session; this one is what you consult when you are about to change something in these areas.
> Split out of `CONTEXT.md` on 2026-08-04, when that file had reached ~535 lines against a 400
> threshold and the remaining bulk was no longer narrative to condense but two registers that
> simply belong in their own file — the same move the DigiFlow project made for the same reason.
>
> **Nothing here was rewritten in the move.** Every business rule and lesson is the text that was
> in `CONTEXT.md`, relocated verbatim.
>
> **Read the relevant section before changing anything it covers.** These rules cost real bugs to
> learn; several record a decision the user made after I argued the opposite.

## Key business rules
1. **Working hours (`working_hours.start`/`.end`, config.json + Settings; default 08:00–20:00)
   are the diary tracking window too** — one pair of hours governing both, since 2026-08-04.
   They decide when the off-plan nag may fire *and* when activity is recorded at all
   (`ActivityTracker.InWorkingHours`, the single predicate both use). Outside them nothing is
   tracked and no gap is counted against the user. **Amended 2026-10-28 (rule 19d): work-classified
   activity after hours will be recorded and counted. Built 2026-11-04 (G9b): after hours records only activity a learned rule marks on-plan (SUPERSEDED 2026-11-05, user: every saved rule acts at once - the >=10 examples / Wilson 85% bar no longer gates acting, evidence is display only); suggestion-only, off-plan, neutral and idle are not recorded. G9c (2026-11-04): a confident on-plan rule that carries a tag records the row with that tag, so it counts as paid work and income after hours; neutral earns nothing (user ruling). Rows can also be added by hand at any hour (any overlap refused).**
2. The diary window used to be a pair of hardcoded 06:00/20:00 statics in `ActivityTracker`,
   unrelated to working hours and unreachable from the UI — so moving the working day to 08:00
   left 06:00–08:00 still tracked and back-filled as "unaccounted time" every morning (the
   2026-08-04 report). It spent a few hours as its own `diary_hours` config block with its own
   Settings pair before the user's call to merge the two: one pair of hours is the whole idea,
   a second pair is just another thing to keep in sync. **A `diary_hours` block in an existing
   config.json is inert** — not read at all, and stripped on the next Settings save.
   `SettingsPage.SaveRules` rejects work start ≥ end, which only became worth enforcing once
   these hours gated tracking: inverted, that isn't a short day, it's no tracking at all.
3. Reminder grace: 15 min off-plan before first alert; escalates every 5 min after
4. Idle threshold: 10 min; a wall-clock gap much larger than the poll interval is
   treated as sleep, not idle
5. Plan day: `(today − start_date).days + 1`, exclusion-aware (`excluded_weekdays`,
   `plan_days_off`)
6. Overdue: any incomplete task from a past day resurfaces; `task_overdue_penalty`
   applies once for the day-of miss (folded into that day's `daily_score`) and again
   *every subsequent day* it stays outstanding (`overdue_accrual`, capped at 3 days).
   Rescheduling doesn't refund penalties already taken.
7. **The user's steady-state rule: one task per day, and no dead days either.**
   *Amended 2026-12-03: plans now carry as many tasks per day as fit in 60 min (per plan, per day;
   no task over 60 min; longer work is split "Name (1/2)"). Prompt templates enforce it.* A day
   holding two tasks is only ever a transient fact ("I did two things today"), never a
   permanent state a scheduling action should create; a day left holding zero once
   something moves off it isn't meant to be permanent either. Reschedule/Day-off and
   Move-to-today still differ on the *doubling-up* half of this (confirmed 2026-07-09,
   after an audit flagged the difference and the user clarified it wasn't an
   inconsistency), but as of 2026-08-05 (bug report: two upcoming weekdays showed empty
   in Schedule after individual reschedules) they no longer differ on the *gap* half:
   - **Reschedule / Day-off** use the "insert, don't overlap" forward shift: whatever's
     already on the target day (and everything after it) shifts forward one day first,
     rather than doubling up — because these are "place this specific task on this
     specific day" actions, and the one-task-per-day rule must hold going forward.
   - **Move-to-today** does *not* shift forward: pulling a future task to today just adds
     it alongside today's own task (a deliberate, transient exception to the rule — you
     really did finish two things today).
   - **Gap-closing now applies to both.** If a move empties out the task's old day,
     everything after it shifts *back* one day to close the gap — Move-to-today already
     did this (2026-07-09: finishing ahead of schedule compresses the remaining plan);
     Reschedule now does too (2026-08-05), computed as one combined formula per task
     rather than two independent shift passes, so a task caught between the old and new
     day isn't fought over by both — see `ScoreService.RescheduleTask`'s own doc comment
     for the worked-through cases. **Exception: an overdue task's own (already past) day
     is never compacted** — that would pull a currently-future task backward across
     today, silently making it overdue too, rather than filling a hole in the *upcoming*
     schedule. `ReplanOverdueDialog` relies on this: every day it reschedules off of is
     by definition already overdue/past.
   - **Already-completed tasks are never shifted** by any of these four operations
     (fixed 2026-07-09; see context/todos.md — shifting a completed task orphaned
     its `task_completions` row, keyed by assigned day, silently unmarking it and
     moving it to tomorrow).
8. Archive: plan moves to `plans/archive/` when ALL tasks done; frees a slot (max 2
   active plans). Archiving now also offers to immediately start a queued idea if one
   exists (2026-07-22) — see business rule 11.
9. Score floor: daily score floors at −10; a `weekly_comeback_bonus` (20 pts) rewards
   a full week back on track after a bad stretch; a `multi_task_bonus_per_extra_task`
   (3 pts, added 2026-07-09) rewards each task completed beyond the first one on the
   same day, on top of the flat per-task rate.
9a. **`ScoreService.EnsureScoreCaughtUp()` can post a large one-shot jump to the sidebar balance
    chip (`Database.ScoreBalance()`, a plain `SUM(delta)` over `score_ledger`, no
    offset/transform), because its lookback (`comeback_lookback_days`, Settings-editable, default
    7) decides how many past days it's willing to backfill in one pass.** Confirmed 2026-09-16: a
    single 2026-09-15 09:56:37 batch credited 15 backlogged `daily_score` dates back to
    2026-07-13 (exact rows and running-balance reconstruction: `context/todos.md`, 09-16 session
    log), +193 points at once — legitimate bulk credit for real, previously-untallied work, not a
    scoring bug. That reach (64 days) is only possible if the lookback was far above its default 7
    at that moment; `config.json`'s file-modified timestamp matches the batch's `ts` to the second,
    pointing at a transient Settings edit to "Comeback window (days)" as the likely trigger —
    **not independently proven**, since a single live config file carries no history. When a
    reported balance swing doesn't reconcile against recent `replan_overdue`/`overdue_accrual`
    activity, check `score_ledger` for a `daily_score` cluster sharing one `ts` before assuming
    anything is wrong. Also note the chip can read negative (deep `replan_overdue`/
    `overdue_accrual` debt) and a quick glance easily drops the minus sign — and can lag the true
    DB total after a diary-edit recalculation — fixed 2026-09-22, `context/todos.md` Session
    log 09-22.
10. **Day-off scoring (added 2026-07-17)**: when EVERY active plan considers a day off
    (recurring exclusion or manual day-off — `ScoreService.AllPlansScoringExempt`; one
    plan off while another still has real work due does NOT trigger this), that day's
    on/off-plan minutes, missed-task penalty, and streak bonus are all suppressed —
    "no points calculation" is the default for a day off. **Amended 2026-12-06 (user): work
    done on a day off counts.** On-plan minutes score, and on-plan and paid minutes count in the
    Reports totals; off-plan, neutral and idle minutes stay out. A recurring rest day (weekend)
    now tracks like a manual day off (only confident work is recorded), not nothing at all.
    One exception, as before: a task
    actually brought in and completed that day (e.g. via Move-to-today onto an
    off day) still earns its own task-completion + multi-task-bonus credit — being off
    doesn't forfeit credit for real work done anyway. The same day-off dates are also
    excluded from Reports' aggregate totals (weekly/monthly/yearly summary, Time-by-App,
    Top Distractions) — tracked and still visible in the raw Diary list, just not
    counted toward any total. Editing a diary entry's category/time (or bulk-marking
    several) now recalculates that date's `daily_score` via `RecalculateDayScore`
    (unlike `CreditDayScoreIfMissing`, this overwrites an already-credited day — it has
    to, since the whole point is a stale figure needs updating). The off-plan nag alert
    also doesn't fire on a manually-off day (`ActivityTracker.IsFullyOffToday`).
    **Tracking on a manual day off (changed 2026-11-20, user; replaces the 2026-07-17 "keep
    tracking normally" rule):** the whole day behaves like non-working hours — only confident
    on-plan work, or neutral work with a pay tag, is recorded; nothing else; idle is never
    recorded; no "where were you" question and no evening-review gap. A recurring rest day
    still tracks nothing at all. Marking/unmarking a day off takes effect within ~2 minutes
    (the check is re-read, not once per day); work already open when the day is marked off is
    kept. Acceptance: `context/acceptance/2026-11-20-day-off-tracks-like-after-hours.md`.
11. **Queued plan ideas (2026-07-22)**: hitting the 2-active-plan limit in "Add Plan" no
    longer just blocks — it offers to save the new plan to `plans/queued/` instead. A
    queued plan is completely inert (not loaded into scoring/Today/Schedule, no
    `start_date` set at creation) until `PlanStore.ActivateQueuedPlan` moves it to
    `plans/active/` and resets `start_date` to the activation date. Two entry points to
    activate one: the Plans page's own "Queued ideas" section ("Start now," enabled only
    when a slot is free), or a suggestion dialog offered automatically right after
    archiving a plan frees one up.
12. The sidebar/Plans-page "Xd late from plan" (`Plan.DriftDays`) measures reschedule/overdue
    slip *beyond* the plan's own excluded-weekday pattern (current last-task date vs. the
    originally-due date, both already mapped through the exclusion pattern) — this is now the
    only "days late" figure in the app. Reports used to also show a second, differently-computed
    figure (the "Exclusion Impact" panel); removed 2026-07-23 for showing a different-looking
    number for the same plan that read as a bug (it wasn't — see the 2026-07-23 session note)
    and for not earning its keep otherwise.
13. **"Day X of Y" is a progress counter, not a calendar counter** (`Plan.ProgressDay`, added
    2026-08-04) — **display only**, on Today/Plans/Schedule. Every scheduling, overdue and
    scoring decision still uses `Plan.PlanDay` (the pure calendar count); the two are
    deliberately different numbers for different questions. The rule: stop at the earliest plan
    day still holding an incomplete task, never run ahead of the calendar day, never exceed the
    plan length shown after the "of". So missing day 10's task keeps the header on day 10 the
    next morning, and working ahead doesn't release it — only closing the day behind it does.
    That can't strand the counter, because **the user's stated way to skip a day's task is to
    reschedule it** (Reschedule / "Replan all overdue"), which moves its `AssignedDay` forward
    and releases the counter by itself; a task nobody reschedules and nobody finishes is exactly
    the case that should hold it. The plan-length clamp is what stops a 28-day plan reading
    "Day 30 of 28" once it overruns — lateness is reported by the overdue list and `DriftDays`
    (rule 12), not by inflating this number. All three screens read the same value on purpose
    (see the 2026-07-23 DriftDays lesson on two screens showing different-looking numbers for
    the same thing).
14. **Lost/gained-earnings counter (`income_ledger`/`IncomeService`, added 2026-09-22)** — a EUR
    sidebar figure for unearned income while unemployed (or gained income once employed), settled
    over several corrected rounds with the user:
    - **Daily rate = configured monthly net income ÷ actual calendar days in that specific
      month** (28–31), never a flat /30 and never annualized — a full month always sums to exactly
      the configured figure regardless of its length.
    - **Start date 2025-12-04**, real and backdated — confirmed only after two live corrections
      (first misheard as forward-dated 2026-12-04, then as 2025-12-04). The running total is
      backfilled from this date in one pass on first build/run, not started from €0.
    - **Employment status is a boolean toggle, default OFF (unemployed).** OFF deducts the daily
      rate each posted day; ON adds it. A toggle flip changes the sign **forward only** — an
      already-posted historical day keeps whatever sign applied when it posted, never relabeled
      retroactively. Mechanically free: the ledger only ever posts a fully-closed day
      (`EnsureIncomeCaughtUp`, mirroring `EnsureScoreCaughtUp`'s catch-up shape), so "status as of
      end of that day" falls out of the architecture rather than needing a special case.
    - **`income_ledger` is a global singleton table, `UNIQUE(date)` alone** — not plan-scoped,
      same shape as `score_ledger`'s `DailyScore` reason (rule set via `sl_reason_date`). One user,
      one income figure; each row stores its own `employed` value so a later toggle flip can't
      touch it.
    - **Posted-balance vs. live-preview split**, reused verbatim from the score system's BALANCE
      chip vs. Reports' "Today's Score": the sidebar chip (`Database.IncomeBalance`) is
      posted-days-only and excludes today (not over yet); Reports' day/week/month/year figures
      (`IncomeService.SumForPeriod`) add today's live, not-yet-posted preview on top, so a period
      including today isn't stuck showing yesterday's total for ~24h. The two numbers can
      legitimately differ during the day by design.
    - Reports text must name the exact timerange ("today," not "this month") and stay
      sign-consistent ("lost"/"unearned" vs. "gained"/"earned extra") — driven off the *computed
      period sum's own sign*, never off the raw current toggle value, so a period spanning a
      toggle flip can't show a number of one sign next to wording implying the other.
    - Settings' monthly-income field and employment toggle follow the existing
      independent-per-section save convention (rule set out under `SettingsPage`, §"A settings
      page split across independent sections..." below).
    - **Payable tags (user decision 2026-10-01):** diary time tagged with a payable tag (shipped:
      Studioshoo, 1600 EUR/month net; more addable in Settings) is paid work, valued at that tag's
      monthly ÷ 168 h. Counted twice on purpose: added into the income figure (offsetting the loss)
      and shown as its own Earnings block in Reports. Read-time from the diary, never in the ledger.
    - **Hour value = monthly net ÷ 168 h (21 days × 8 h), ≈ €16/h at €2,700** (user decision
      2026-10-01). Every EUR-per-hour figure (Top Distractions rows, the Reports income card's
      off-plan line, Insights) uses it. The earlier rate — period lost income ÷ off-plan minutes —
      spread every calendar day (nights, weekends) over the few off-plan hours and priced an hour
      at several times its value (37.3 h read as −€5,353).
    - **Plan completion earns money back (user decision 2026-10-01): proportional.** On each
      unemployed day, tasks done ÷ tasks planned (`ScoreService.DayTaskCounts`) × that day's rate
      is added back to the lost figure (3 of 4 done → 75% of the day's rate). Computed at read time
      (`IncomeService.CreditForRange`), never written to `income_ledger`, so it also covers
      already-posted days without rewriting a stored row. A day with no planned tasks earns no
      credit; employed days get none (they already add the full rate); today counts live in the
      Reports figure but not in the sidebar chip (posted days only, as before). Tasks count on the
      day they were assigned, so a late completion credits its assigned day.
    - **Reports table: the Total row is the sum of the rows as shown (G11, 2026-10-30, user: "go with your
      recommendations").** Every cell of the two EUR columns (Income lost/gained, Of which paid work) is rounded to
      the cent, and the Total row adds up exactly those cents, so the rows always sum to the Total. It is no longer
      the separately computed period figure (`SumForPeriod`), which drifted a cent from the rows (4 x -€81,66 showed
      a Total of -€326,63). G12 (2026-10-30): the Month and Year rows are built from the same per-day cents
      (`ReportData.Bucket` adds each day's rounded figure), so one week's paid work reads the same to the cent in the
      Week Total, its Month row and its Year row (it read 99,20 vs 99,21 before).
    - **Money ceiling: €100 000 a month (G12, 2026-10-30, user asked for "a sensible ceiling").** The previous
      salary and every payable-tag amount above `IncomeService.MaxMonthlyEur` (100 000) are refused with "Amount is
      too large", nothing is saved and the box shows the saved amount again (it silently saved 999 999 999 before).
    - **Esc in any Settings box reverts to the saved value (G12, user ruling 2026-10-30).** Every text, number and
      password box on Settings: Esc puts back what is saved, drops the validation message about the discarded text
      and leaves the box; a click on blank space leaves the box too and saves as before. The AI cap and the Model box
      also save on leaving the box or Enter (Model: user ruling, round 2) and then show exactly what is stored; the API
      key still saves only with Save (Esc discards a typed key). A blank click leaves no box holding the cursor. After
      leaving a box by Esc or a blank click, Tab/Shift+Tab continue from that box (round 3); Esc in the new
      payable tag line empties it and leaves the cursor nowhere, like every other box.
    - **A tag's identity ignores letter case (G11).** "Studioshoo" and "studioshoo" are one tag: listed once in
      every tag list and the Diary tag filter, one Mark button, one payable entry, and payable minutes are matched
      case-insensitively (never counted twice).


15. **Replace remaining tasks: new tasks start right after the last done task** (user decision
    2026-10-09; day 1 if none is done). Done tasks (ticked complete) never move; everything else is
    replaced. **Not clamped to today**: Claude proposed `max(last done + 1, today's plan day)` so a
    far-behind plan would not show its whole new list as overdue; the user chose the literal rule
    and reaffirmed. Consequence stated once: such a plan's new tasks land in the past and read as
    overdue. `total_days` is rewritten to the last new day, so "Day X of Y", "Finishes" and drift
    follow (drift restarts at 0). Removed tasks' `task_overrides` are deleted in the same
    transaction as the file write. A new title equal to a done title is rejected.
16. **AI layer ("Ask Claude")** (user decisions 2026-10-13). Anthropic API key in Windows Credential
    Manager only — never config.json, DB, repo or installer. Scope: Replace remaining + Add plan.
    Manual copy/paste stays as the fallback (no key, or call failed). Overdue tasks are still always
    replaced by Replace remaining (the user declined a "keep overdue" checkbox; consequence stated:
    not-yet-scored days and later diary recalculations use the post-replace plan; booked score rows
    are untouched). **Ask Claude never overwrites text already in the reply box** — it refuses and
    says to clear the box first. The one-time "what gets sent" notice, once accepted, is not
    withdrawable from the UI — deliberately left as is.
17. **Settings -> Income money boxes: Enter, the cursor, and the minus sign** (user decisions
    2026-10-25, B1c; the minus part reverses B1b's "minus is dropped"). Enter in a money box saves
    and the cursor ends nowhere (parked on an invisible focus target with no caret); Enter in the
    new-tag line = the Add button, and on success the cursor ends nowhere too. Leaving a box (Tab,
    click elsewhere) saves it and must never put the cursor in the salary box; Tab after a park
    continues from the box that was left. A typed minus is kept with the digits; "Amounts can't be
    negative." stays visible exactly while the text is negative; while negative nothing is saved and
    no tag can be added; leaving such a box keeps the text and the message, and the stored value
    stays as it was. Kept from B1: Esc or a click outside the new-tag line clears it without adding
    a tag — for that line's amount box this wins over "the text stays" (a Tab out of the line keeps
    it). A refused Enter-add (no name, negative or empty amount) leaves the cursor in the line so it
    can be fixed (builder's choice; not stated by the user).
    **B1d additions (user decisions 2026-10-25):** the new-tag line refuses an empty amount, an
    amount of 0 and a non-number (letters are stripped as typed, so it arrives empty) -- nothing is
    added, a red message shows under the line until the line is changed, and any old "Saved." is
    removed; the line's amount box starts empty, never "0". A Tab out of the new-tag amount box
    keeps the text (only Esc / a click outside clear the line). After the Add button adds a tag the
    cursor ends nowhere (Tab continues from the button); after a refused button-Add it goes to the
    box to fix (builder's choice). The cursor never lands in an Income box the click was not on,
    whatever was clicked. Leaving the salary or a payable-tag box empty (or a tag box at 0) puts the
    stored amount back with a status message -- box and stored value always agree (builder's choice
    of the two options the user allowed; a minus still stays as typed). A payable tag is never
    saved at 0.
    **B1h (user decision 2026-10-27, to match the agentic app):** Esc in the salary box or a
    payable-tag box throws away whatever was typed (amount, emptied box, letters, spaces, a minus),
    shows the saved amount and the cursor ends nowhere; nothing is saved, no status message. The
    new-tag line's Esc is unchanged (clears the line).
18. **Diary browsing (G2, user request 2026-10-23, built 2026-10-27).** Every diary filter list
    (Category, App, Page, Tag) has a "-" entry meaning "no value for this field": blank category;
    no window text (App "—"); no detected sub-item (Page); no tag. It combines with other ticked
    values (OR inside a filter) and other filters (AND). The search has a field chooser (All fields
    = the original behaviour). Paging offers 50 / 100 / 500 / 1000 / Show all with "Showing N of M";
    the old 300-row cap on search / All-time results was dropped because it contradicted Show all.
    What counts as an "app" (odd entries like "74% complete") is NOT decided: nothing is filtered
    out, no stored data changed -- see `context/todos.md` 2026-10-27 G2.
    **Amended 2026-12-08 (user, Mac):** search stays on the day shown; only "All time" widens it.
19. **Bulk marking + learned rules (G3+G9, user decisions 2026-10-28, walkthrough approved as drawn).**
    (a) Bulk Mark applies to ALL matches of the current filter, behind a confirm dialog showing
    counts filled / overwritten / unchanged; overwriting existing values is allowed. (b) Every data
    change goes through ONE door: preview -> automatic backup -> write (old values stored) -> Undo.
    Undo covers the last 20 changes, kept 30 days. Backup is automatic before every bulk or learned
    change, keep the last 5. (c) Learned rules are shown with a Wilson 95% range, never a bare
    percentage; a rule acts alone only with >=10 examples AND range lower bound >=85%, otherwise it
    asks. (d) **After-hours work counts**: where the learned rules say an activity is work, it is
    recorded and counts for score and income even outside the working hours. This amends rule 1
    ("outside them nothing is tracked") -- built under G3+G9; until then rule 1 stands in code.
    (e) AI cost cap: default EUR 5/month, configurable in Settings. (f) Telegram identifies chats by
    chat name only. (g) Self-changing code / push rule is NOT part of G3+G9 (own walkthrough later).
    **Added 2026-10-29 (G3 answers):** (h) Undo of a category mark also forgets the activity keywords
    that mark newly taught (only those; never rules that existed before). (i) A mark with nothing
    ticked teaches no keywords. (j) Idle rows are skipped when teaching keywords ("idle" is never
    learned). (k) Clear actions in Settings also delete all backups; backups hold full window titles.
    **Added 2026-11-04 (G9b design):** (l) A combination rule is app + one or more window-title words, learned from Bulk Mark; the rule with more conditions wins (words-only keyword boxes remain the simple rules). (m) A rule below the act-alone bar (19c) shows as a suggestion on matching Diary rows with one-click accept; nothing asks live. (n) After-hours: only activity a confident learned rule marks as work is recorded outside working hours; all else stays untracked (amends rule 1 when built).
    **Added 2026-11-11 (user, rules v3; amends (l)):** (o) A rule's words are an OR, not an AND: the rule matches when any one of its words is in the title; of several matching rules of one app, the one with most matching words wins, then the one with a tag, then the older. (p) Settings shows one card per app, one sub-row per category + tag; rules can be added by hand; typed words are separated by commas; adding to an existing app + category + tag merges into it. (q) Never proposed and refused when typed: filler words (and/the/for/with/of, и/в/на/для/по), words under 3 letters, app/brand names (google, chrome, microsoft, word, excel, edge, the app's own name), digits/dates/file extensions. Saved rules that already hold such words are left alone. (r) After hours, a confident rule that carries a paid tag records the work even when its category is neutral (user, 2026-11-11: "on-plan or paid work"). **Added 2026-11-12 (user):** (s) A rule may have no words: an app-only rule covers every window of that app (e.g. AnyDesk = neutral + studioshoo). It acts at once without history, loses to any rule with a word hit, swallows the word rules of its own app + category + tag, and a word rule never merges into it. (t) A rule word also fires on its word forms: a title word that starts with it ("акт" fires on акты, актов; "quote" on quotes) - never on a word that merely contains it. For Russian and Armenian the rule word may be up to 2 letters longer than the root it shares with the title word (min 3 shared: "акты" and "актов" cover "акт", "рынок" covers "рынка"); English stays a pure prefix match ("report" never fires on "repository"). (u) The Activity keywords lists (config activity_rules) were removed (user 2026-11-12, reaffirmed after being told unmatched windows become neutral and on-plan keywords stop counting): classification is learned rules only, nothing teaches keywords any more (Bulk Mark, plan tools), the old config key is left in place and ignored. The idle-answer library stays.
20. **A missing data folder never falls back to the real data (G14, user ruling 2026-10-30).** When a
    test build is started with MENTOR_ROOT set to a folder that does not exist, the app refuses to
    start with a plain message naming that folder; it never searches for another data folder (the
    search used to find the real one next to the repo and open the user's real database). With
    MENTOR_ROOT not set, nothing changes; Release builds never read MENTOR_ROOT at all.

---


### Standing lessons
_The durable ones. Every entry here cost a real bug to learn; none may be dropped in a
compaction. General versions of several now also live in the global `windows-app-auditor` /
`windows-app-tester` skills._

**Verification discipline**
- **Names that must sort by age need a fixed-width, sortable stamp and a collision scheme that sorts after the plain name.** The backup name (to the second, `-2` on a clash) made the newest backup sort first, so pruning deleted it (found 2026-11-04 in G9c). Now millisecond stamp and `~n`; test it with two backups in one second.
- **When a lookup picks "the oldest wins" on ties, a rule added later that is more specific is ignored.** A tag rule on the same words as a category-only rule never applied (G9c sibling sweep). Ties now prefer the rule with a tag, then the older.
- **`dotnet test --no-build` runs whatever DLL is already there.** The x64 app build puts the test DLL elsewhere, so it can be stale; build the tests project itself (plain `dotnet build -warnaserror`) first.
- **Tag-rule evidence is only as old as the tags.** Rows pruned before G9c lost their tags, so tag rules count only rows pruned since; say so when explaining a tag rule's example count.
- **Before promising a rule on a category, check what the category means in the data.** G9b's plan said "paid work -> income after hours", but `paid` is bought entertainment; income is tag-based. Found at build time, not in review.
- **Teaching (rules, keywords) happens only for ticked rows**, so a UI test of the rule dialog must tick rows (Select all), not just press Mark.
- **A long-running .NET process caches the timezone (`TimeZoneInfo.Local`) at first use and never
  refreshes it.** Left running across a Windows timezone change or DST switch, every `DateTime.Now`
  is wrong by the offset until restart (2026-09-29: 2h-ahead diary rows). `ActivityTracker` now
  clears the cache each poll and shifts its stored local times by the offset change — a bare cache
  refresh is not enough, it turns the jump into a fake sleep gap or backwards rows. Any new
  long-lived local-`DateTime` state must be added to `ActivityTracker.ShiftClock`.
- **Re-run the exact check that flagged something, after fixing it** — don't trust that it looks
  right. A build regression (`ReportsPage.xaml.cs:369`) survived three sessions as an assumed
  "pre-existing harmless warning" because nobody re-ran a clean `/warnaserror` build.
- **A change to process bootstrap or native interop isn't verified until the app has actually
  been relaunched** — not just built clean and unit-tested. The 07-24 `SetDefaultDllDirectories`
  hardening passed both and then sat in `App.xaml.cs` for 3 days, having broken WinUI's native
  activation so the app wouldn't start at all (found 07-27, reverted).
- **A remediation's re-audit must re-check the fix's own new code, not just confirm the original
  finding is gone.** Round-8's R8-05 fix reproduced the very "silent failure" shape it was
  written to close, inside itself — caught only because the full checklist was re-run rather
  than "is R8-05 gone".
- **Check every sibling** before calling a fix complete. Grep for the *shape*, not the reported
  call site. This project's uncaught instance: round-5's shared colour table
  (`ReportsPage.Styling.CategoryBrushKey`) never got the tray pill (`MainWindow.Tracker
  .UpdatePill`) migrated onto it, and a doc comment falsely claiming "both now read from this one
  table" stood for two rounds.
- **Don't infer a business rule** from one comment or one screenshot. If a fix depends on a rule
  that isn't written down, ask.
- **A `#if DEBUG`-gated test-only safety hook is only as safe as "tests always build Debug."**
  `TestRootFixture`'s real-DB-isolation override compiled out under `dotnet test -c Release`
  (2026-08-13), silently writing 112+42 real rows before anyone noticed. Gate test-only behaviour
  on a constant the test project defines unconditionally in every configuration, not on `DEBUG`.
- **A settings/save page split across independent sections must save each section on its own
  success, not gate the whole page behind one shared validation pass.** `SettingsPage.SaveRules`
  used to validate scoring/reminder fields before writing *anything*, including the unrelated
  working-hours pair the user had actually just changed — one invalid reminder box silently
  discarded a correct working-hours edit with no error naming which field blocked it. Split into
  independent phases (2026-08-17), each with its own validate-then-write and its own error
  message; a failure in one phase never blocks a different phase's already-valid write.
- **A tray-minimized WinUI3 window has no `MainWindowHandle` via .NET's `Process` class** (`H
  .NotifyIcon`, which Planillium uses for the tray icon, leaves the live process with no visible
  top-level window) — a UIA search by `ProcessIdProperty` at the automation root's direct children
  finds nothing. To read its on-screen text live and read-only (2026-09-16, chasing a reported
  score-chip value), enumerate ALL windows owned by the PID via raw Win32 P/Invoke (`EnumWindows` /
  `GetWindowThreadProcessId` / `GetWindowText`, PowerShell `Add-Type`) to find the hidden hwnd, then
  `ShowWindow(SW_RESTORE)` + `SetForegroundWindow` to reveal it before `AutomationElement
  .FromHandle`/`FindFirst` can see it — and `ShowWindow(SW_MINIMIZE)` afterward to leave the tray
  state as found. Confirmed the on-screen chip read `-202`, not `202` as reported — the user had
  dropped the minus sign.

**Safety around real data**
- Never simulate input (clicks/keystrokes) that would mutate real plan/score data — verify
  data-mutating logic by code inspection plus a clean build. Any direct write to
  `data/progress.db` outside the app's own code needs explicit confirmation naming the table and
  change (the harness's auto-mode classifier enforces this and rejects a vague "yes"). Read-only
  queries against it are always fine.
- Check `end_of_day_summary_time` before killing a live instance near EOD — killing it early can
  skip that day's evening-review popup entirely.
- The live instance runs from `bin\x64\Release\...`, not Debug — confirm before trusting a Debug
  rebuild as verification.
- **To exercise the UI without touching real data, run a second Debug instance against a scratch
  `MENTOR_ROOT`** (copy config.json + plan files, empty DB) with `MENTOR_INSTANCE_SUFFIX=verify`
  — the DEBUG-only mutex suffix exists for exactly this. Back-dating the scratch plans' start
  date stages date-dependent behaviour that is otherwise very hard to reach (2026-08-04). Where
  realistic *content* is needed (Reports layout, bar widths), copy the real `progress.db` into the
  scratch root — reading real data is fine, and every write then lands on the copy.
- **A scratch `MENTOR_ROOT` now also isolates secrets (G7, 2026-10-27, regular side).** Before G7 a scratch
  copy read the real AI key and TickTick secret/tokens from Windows Credential Manager (and its "Clear all my
  data" / "Remove key" would have deleted them). Now `AppPaths.IsScratch` (the same condition that picks
  MENTOR_ROOT as the data root; always false in Release) routes `CredentialStore` to an in-memory store, makes
  `AiClient` call only the `PLANILLIUM_AI_BASE_URL` stub (no stub = clear refusal, nothing sent) and refuses
  every TickTick connect, token and API call. Any new secret or external call must key on `IsScratch` too.
  G10 (2026-10-29, regular side): the "start with Windows" registry entry is covered too: under `IsScratch` `StartupService.IsEnabled` is false without reading the registry and `SetEnabled` returns without writing/deleting. Not covered (not a secret or service): Windows toasts. Every other write goes under `AppPaths.Root` (the scratch folder): database, log, exports, plan files, change backups.
- **Copying a SQLite database is not copying one file.** `progress.db-wal` and `-shm` hold recent
  writes; copying only the `.db` into a root that already has an older instance's sidecars makes
  SQLite replay *those* over your copy, and the app opens what looks like an empty database with
  no error anywhere. Delete `progress.db*` in the destination first, then copy. Cost 20 minutes
  and one wrong conclusion ("the copy failed") on 2026-08-05.
- **A copied real database only works for tables that predate the fork it's being fed into.**
  Running the `agentic/winui-agentic` pilot build against a scratch copy of the real `progress.db`
  (2026-09-23, visually comparing the lost-earnings feature) crashed Reports for every period past
  Day and left the sidebar's income chip stuck on "—". Cause: both forks independently built their
  *own* `income_ledger` table after the 2026-09-22 fork point, same table name, different amount
  column (`delta_eur` in `regular/winui/`, `delta` in `agentic/winui-agentic/`) — `CREATE TABLE IF NOT EXISTS`
  silently no-ops against the real, foreign-shaped table already in the copy, so every query for
  the missing column throws. Not a pilot bug: the pilot's schema is self-consistent against a
  database it created itself. Fix for the comparison setup, not the code: `DROP TABLE
  income_ledger` from the *scratch copy only* before first launch, so each fork recreates it in its
  own shape and backfills it fresh. General lesson: before feeding a copied live database to any
  fork built after a pilot's fork point, drop tables either side added independently rather than
  assuming a shared name means a shared schema.
- **`git filter-repo` must never run in-place in a repo with other live worktrees attached** —
  it refuses unless the repo looks freshly cloned, and forcing it risks corrupting them via the
  shared object store. Rewrite in an isolated scratch clone (`git init` + `git fetch <path>
  branch:branch`, which also excludes local-only branches), verify with a git *blob* diff
  (`git diff <old> <new> --stat` — a raw `diff -rq` falsely flags nearly every file, because two
  clones differ in line endings), push from there, reset the real working copy after. Also:
  `--replace-text` only rewrites blob content — a separate `--replace-message` pass is needed to
  get a string out of "history" in the sense a user means it.
- **A `.gitignore` rule scoped to one source tree doesn't cover a sibling tree with the same
  shape.** `regular/winui/**/bin|obj/` existed; when `agentic/winui-agentic/` (a full source-only fork of
  `regular/winui/`) was committed to git for the first time (2026-09-23), nothing excluded
  `agentic/winui-agentic/**/bin|obj/` — a bare `git add agentic/winui-agentic/` would have staged ~892
  build-artifact files (DLLs, PDBs, test-platform binaries) into a public repo. Caught by checking
  `git status --untracked-files=all` before staging, not by any warning. General form of the
  "check every sibling" rule above, applied to repo config rather than code: before first-time
  committing a new sibling of an existing tree, check whether every `.gitignore`/CI/build rule
  scoped to the original was actually written to also match the new one, rather than assuming a
  glob like `regular/winui/**/` was meant to be, or already is, general.

**WinUI / layout**
- **A `Border` with a non-zero `CornerRadius` corner-clips its content to its own *arranged*
  bounds**, regardless of the child's MinWidth, DesiredSize or alignment — no layout lever on a
  descendant can compensate; the Border itself must be wide enough. A clipped element's UI
  Automation `BoundingRectangle` reads `Empty`, identical to "never given layout space", so that
  signature must not rule clipping out. When a dynamically-built row that used to fit stops
  fitting after a sibling column grew, check every rounded-corner Border between the content and
  its ScrollViewer.
- **`Expander` needs `HorizontalContentAlignment="Stretch"` or its content is arranged at its
  own minimum width**, no matter how wide the Expander itself is. A three-column grid inside one
  collapses to the width of its text instead of filling the row — the same silent under-sizing
  class as the rounded-`Border` clip above, with the same absence of any error. Set it on every
  Expander, and verify with UIA rects rather than by eye (2026-08-04).
- **`MaxWidth` on a control centres it inside its cell; `MaxWidth` on the `ColumnDefinition` packs
  it left.** Capping the controls looks right in isolation and wrong in a form — consecutive rows
  stop sharing a left edge, because each control is centred in whatever width its own column
  happened to get. Cap the column. Related: `MaxWidth` + `HorizontalAlignment="Left"` on a *panel*
  makes it size to its content rather than to its cell, which collapses every star column inside it
  — the same trap as the `Expander` one above. A capped star column has neither problem (2026-08-05).
- **A `ListViewItem` whose content is a panel rather than a string has no accessible name** — a
  screen reader announces nothing at all for it. Set `AutomationProperties.Name` on every such
  item. Invisible on screen and in code review; only reading the UIA tree back finds it
  (2026-08-05, all seven Settings menu entries).
- **`BoundingRectangle.Empty` inside a ScrollViewer usually means below the fold, not clipped** —
  resolve the ambiguity rather than guessing, by calling `ScrollItemPattern.ScrollIntoView()` on
  the furthest element and re-measuring: the far items acquire rects and the near ones go Empty in
  turn. Note `ScrollPattern.SetScrollPercent` was a silent no-op on this app's ScrollViewer, so
  don't read "nothing moved" as "nothing to scroll" — check `VerticallyScrollable`/`VerticalViewSize`
  first (2026-08-05).
- **Adding a control to a row of `Auto` columns beside a `Star` column takes the width from the
  `Star` column — check the row at real width before showing it.** "Replace remaining…" was added as
  a 4th–6th button beside the Plans-page card text and crushed the plan name to one word per line
  and clipped the meta/due/progress lines (user: "terrible design solution", 2026-10-09). Rule: a
  card's text gets the full width; actions go in their own row, with rarely-used ones under a
  "More" menu. Before any change that adds a control to a shared row/card, read each text element's
  UIA `BoundingRectangle` (or a `PrintWindow` capture) at the default **and** narrowest window width
  — a clean build proves nothing about layout. Sibling sweep: any other row of ≥4 Auto-width
  buttons (check each page's card/toolbar builders). Swept 2026-10-09: Today rows have ≤3 Auto
  columns, Schedule rows ≤2 — no other offender.
- `CopyFromScreen`/GDI `BitBlt` doesn't capture WinUI3 Mica/DirectComposition content — use
  `PrintWindow` with `PW_RENDERFULLCONTENT` (flag `2`). For exact layout comparisons, UIA
  `BoundingRectangle` beats pixel-diffing.
- Cached `AutomationElement` references go stale across any `Render()` that rebuilds the visual
  tree — re-query fresh inside loops.
- `DispatcherQueueTimer.Tick` was confirmed to silently never fire while `IsRunning` read true
  (60+ missed intervals, diagnostics in place). All watchers use `System.Threading.Timer` +
  `_dq.TryEnqueue`, each **stored in a field** — an unrooted one is GC-eligible and stops firing.
- Subscribe to `AppNotificationManager` events *before* `.Register()`; the reverse order throws
  at the WinRT layer.

**Prompts, timers and state**
- Any "show a prompt on a timer" trigger needs BOTH the `IsOnScreen()`-check-then-toast-fallback
  pattern AND an "already showing, don't reopen" guard — confirmed missing on `StartEodWatcher`,
  `ReviewDialog`, `KickoffDialog`. A once-per-day "don't re-offer" flag must be set only by the
  *automatic* path: a manual preview button sharing the same show-and-persist function silently
  burns the automatic offer, with no error to catch it.
- **A surface that repeats another prompt's copy ("click to X") must carry that prompt's action
  too, not just its text.** They drift apart the moment a prompt is shown through a second
  surface (a recap, a log, a history view) that wasn't part of its original click path.
- **When a background poll first *notices* a state change, the poll's timestamp is not when the
  change happened** — it lags by up to the full poll/threshold interval. Close events out at the
  back-computed real moment, not "now", or two records meant to be back-to-back overlap instead.
- **State that must survive a rebuild has to live outside the thing being rebuilt.** A `static`
  field seeded once at class load is not the same as state that tracks "today" — Reports' diary
  date was static and so stayed pinned to yesterday overnight even though the day-change watcher
  faithfully re-rendered the page (2026-08-04).

**Design / simplicity**
- **Prefer the closed form over a cache when the repetition has structure.** `PlanDayForDate`'s
  O(days-elapsed) walk could have been memoized — but that adds an invalidation surface for a
  problem the maths dissolves: the exclusion pattern is weekly-periodic, so skipping whole weeks
  in closed form is O(1) with no state to keep in sync. A cache is right when the work is
  genuinely irreducible (e.g. `ScoreService.DaysOff`), not when it's unexploited structure.
- **A defaults table beats a default retyped at each call site.** `("task_overdue_penalty", -5)`
  appeared three times and five more rules were consts with no config presence at all; adding a
  Settings UI would have made a sixth copy. One `ScoringRules` table now feeds the formula, the
  config lookup and the Settings section (2026-08-04).
- **A code comment anticipating a confusion doesn't prevent the confusion.** The 2026-07-23
  DriftDays/shiftDays report is a round-4 finding's *predicted* confusion happening for real, a
  year of comments later. Put the clarification where the user looks — the UI — not only in a
  doc comment a future session reads.
- A dedup helper (e.g. `ToIsoDate()`) needs a second pass to check *adjacent* formats (e.g.
  timestamps) weren't left uncovered by the same helper.

**Agentic-pilot isolation** — *superseded 2026-10-01: documents are now fully split between the two workflows (`agentic/winui-agentic/` has its own copies), so the shared-ground/read-list problem below no longer exists; the Dashboard row is now written by the orchestrator for both sides after a QA run. Kept for history.*
- **A living handoff doc can't double as a blind-comparison boundary.** `agentic/winui-agentic/PILOT.md`
  lists `CONTEXT.md` as safe "shared ground" for Planner/Coder/QA to read — true for business
  rules, false the moment a session logs an implementation write-up of one side's build into it,
  which is exactly what a handoff doc's normal job is. Caught 2026-09-22 (lost-earnings-counter):
  a regular-workflow write-up sat in `CONTEXT.md` while Planner was independently speccing the
  agentic side; Planner noticed and declined to use it, but nothing structural had stopped it.
  Fix: pilot outcomes are logged only in `context/todos.md`, which isn't on the pilot agents' read
  list; `CONTEXT.md` and `PILOT.md`'s own "Runs" section carry a bare pointer, never
  implementation detail.
- **A "don't write X here" rule needs an enforcement mechanism, not just a memory.** The fix above
  relies on every future session remembering not to log implementation detail into `CONTEXT.md` —
  the exact kind of discipline that had already lapsed once, in the same session the rule was
  written. Hardened 2026-09-23: removed `CONTEXT.md` from Planner's reading list entirely
  (`.claude/agents/planillium-planner.md` step 2, `PILOT.md`'s contamination rule) rather than
  trusting the write-side rule alone. Only `DECISIONS.md` and `context/domain.md` remain
  Planner-readable shared ground — both are structurally lookup/reference registers, not narrative
  handoff docs, so they can't accumulate session write-ups the way `CONTEXT.md` can. General
  lesson: where a boundary matters, prefer narrowing what can be read over trusting what won't be
  written.
- **The Dashboard write is a step in the agentic pipeline's own routine — nothing calls it on the
  regular-workflow side.** Confirmed 2026-09-24 (recall, lost-earnings-counter): the regular build
  (session `15712360...`, 2026-09-22) finished with its own closing checklist updating only
  `CONTEXT.md`/`DECISIONS.md` — the Dashboard row never got written, not because anyone forgot on
  the day, but because no step in the regular workflow's completion routine ever calls
  `ArtifactData` on it; only the agentic pipeline's own review step does. The Dashboard silently
  showed agentic-only data for two days before this was noticed. Fix: **a regular-workflow session
  that finishes building a feature also queued for pilot comparison must write its own `runs` row
  to the Dashboard (`https://claude.ai/artifact/1CJiroBcpychcmgmYApXTr`, collection `runs`,
  `workflow: "regular"`) as part of its own close-out, the same turn it updates `CONTEXT.md`/
  `DECISIONS.md` — not left for the agentic side or a later recall pass to backfill.**


- **UI rule (user, 2026-11-05): horizontal scroll bars are the last resort.** Before adding or keeping one,
  make the content fit first (proportional/Star columns, smaller gaps, trimming with a tooltip). A bar may
  appear only below a stated minimum width (`Scrollable()` sizes its content to the viewport and the table's
  own `MinWidth` is that minimum). Diary rows fill the card (Details is the Star column; duration is its own
  right-aligned column).

- **Never run `dotnet test` (or anything that opens `AppPaths.Root`) in the live tree without a hard guard (2026-11-12 incident).** Test classes outside the `TestRoot` collection read `AppPaths.Root` before the fixture set `MENTOR_ROOT`; the static cache then pointed at the REAL data folder and a run wiped real learned rules, real diary rows and change history, and its backup burst pruned the older real backups. Rules now: (1) `TestRootBootstrap` (ModuleInitializer in `TestRootFixture.cs`) sets `MENTOR_ROOT` at assembly load, and `DataSafetyTests` fails if the run ever resolves a non-temp root; (2) backup pruning keeps the newest 5 AND the earliest backup of each of the last 14 days (`DataChangeDoor.BackupsToPrune`), so a burst can never evict the real copies; (3) before any test run in the live tree, copy `data/progress.db` to `data/safe-copies/` (outside the pruned folder) — the project's workflow rule (tests in an isolated worktree) stays the primary defence; (4) after a run, confirm `data/progress.db` and `plans/active` are unchanged.

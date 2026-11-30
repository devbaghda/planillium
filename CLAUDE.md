# CLAUDE.md — Planillium

How to work here. What is true here: `CONTEXT.md` — **read it in full at session start** (not @-imported on purpose).
Machine-wide rules are in `~/.claude/CLAUDE.md`. Full detail of everything below: `context/how-we-work.md`.

## Rules
- **Real data is off limits:** `data/`, `config.json`, `plans/`, the Mac data in
  `~/Library/Application Support/Planillium` and the live app are not read, written or run against.
- **Any direct write to `progress.db`** needs the user's confirmation **naming the table and change**.
- Never click or type anything that changes the user's real plan/score data; verify by code inspection + clean build.
- **Public repo** (`devbaghda/planillium`): never commit secrets or personal data.
- **Every commit is pushed right after it:** commit on `winui-rebuild`, secret scan as its own command, read it, then
  `git push origin winui-rebuild:master`. Never push `winui-rebuild` by name.
- Solo flow (`~/.claude/reference/feature-workflow.md`; tests: `testing-playbook.md`). No dashboards unless asked.
  `archive/agentic-2026-11-04/` is history: do not edit.
- Check every sibling. Don't make `MoveTaskToToday` and `RescheduleTask` "match" without asking.
- `DECISIONS.md`: read the relevant rule before changing what it governs.
- **Mac-only changes by default** (user, 30 Nov). Log each in `context/windows-parity.md` in the same pass, for a later Windows port.

## Build & verify
- Windows (`regular/winui/Planillium.App/`): `dotnet build -p:Platform=x64 -c Debug -warnaserror --no-incremental`,
  then `dotnet test --no-build` from `../Planillium.App.Tests/`. Tests source-link files; no `ProjectReference`.
- Mac (`regular/avalonia/Planillium.Mac/`): `tools/build-app.sh` builds `dist/Planillium.app`.
- Tests run in an isolated worktree against a scratch `MENTOR_ROOT` (empty DB) with `MENTOR_INSTANCE_SUFFIX=verify`;
  AI only through a local stub (`PLANILLIUM_AI_BASE_URL`). Kill only your own process. UI is PASS only if seen;
  UNTESTABLE only for real data, missing credentials/hardware, or code-only lines.

## Read `context/how-we-work.md` when
- touching the live Windows app, adding a test file, or using UI Automation / screenshots;
- reporting an audit (its own table, with a plain-language **Explanation** column: why, fix, why it works);
- pushing and unsure about branches or repo history.

## Docs, same pass as the change
- Shipped: dated entry in `context/todos.md`; update `CONTEXT.md` section 7 and `context/open-items.md`;
  `CHANGELOG.md` (Unreleased) and `MANUAL.md` if user-visible.
- Business rule or hard-won lesson → `DECISIONS.md`. Size budgets are enforced by the Stop hook (characters).

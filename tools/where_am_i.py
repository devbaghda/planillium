#!/usr/bin/env python3
"""Read-only: show which tasks the Planillium app lists on a given app day.

Usage:
  where_am_i.py DAY [plan_id]   tasks on that app day, with done / open
  where_am_i.py [plan_id]       first open tasks per plan

App day = task_overrides.assigned_day if the task was moved, else the plan file's own day.
Reads the live data in ~/Library/Application Support/Planillium. Writes nothing.
"""
import glob, json, os, sqlite3, sys

BASE = os.path.expanduser("~/Library/Application Support/Planillium")


def load_plan(path):
    plan = json.load(open(path, encoding="utf-8"))
    tasks = [t for ph in plan["phases"] for t in ph["tasks"]]
    return plan["id"], tasks


def main(args):
    day = int(args[0]) if args and args[0].isdigit() else None
    ids = [a for a in args if not a.isdigit()]
    # mode=ro: opening must never create or change the database.
    db = sqlite3.connect(f"file:{BASE}/data/progress.db?mode=ro", uri=True)
    for path in sorted(glob.glob(f"{BASE}/plans/active/*.json")):
        pid, tasks = load_plan(path)
        if ids and pid not in ids:
            continue
        moved = dict(db.execute(
            "select task_text, assigned_day from task_overrides where plan_id=?", (pid,)))
        done = {r[0] for r in db.execute(
            "select task_text from task_completions where plan_id=? and completed=1", (pid,))}
        rows = sorted(((moved.get(t["task"], t["day"]), t) for t in tasks), key=lambda r: r[0])
        if day is not None:
            rows = [r for r in rows if r[0] == day]
        else:
            rows = [r for r in rows if r[1]["task"] not in done][:3]
        print(f"== {pid}")
        for d, t in rows:
            mark = "done" if t["task"] in done else "open"
            shift = f" (file day {t['day']})" if d != t["day"] else ""
            print(f"  day {d}{shift} [{mark}] {t['task']} ({t.get('duration_min', '?')} min)")
            print(f"      {t.get('detail', '')}")
        if not rows:
            print("  none")


if __name__ == "__main__":
    main(sys.argv[1:])

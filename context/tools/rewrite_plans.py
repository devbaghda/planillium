#!/usr/bin/env python3
"""One-off (3 Dec 2026): re-cut every open plan task into parts of at most 60 min per day per plan.

Default is a DRY RUN (reads only). `--apply` writes plan JSON + task_overrides/task_notes; needs the app
closed and a backup made first. Done tasks, task_completions and score_ledger are never touched.
Usage: python3 rewrite_plans.py [--apply] [--today YYYY-MM-DD] [--home DIR] [--cap 60] [--min-part 20]
"""
import argparse, copy, datetime as dt, json, os, shutil, sqlite3, subprocess, sys, tempfile

ap = argparse.ArgumentParser()
ap.add_argument("--apply", action="store_true")
ap.add_argument("--today", default=dt.date.today().isoformat())
ap.add_argument("--home", default=os.path.expanduser("~/Library/Application Support/Planillium"))
ap.add_argument("--cap", type=int, default=60)
ap.add_argument("--min-part", type=int, default=20)
ap.add_argument("--only", nargs="*", help="plan ids to rewrite; the queued plan is then skipped")
a = ap.parse_args()
today = dt.date.fromisoformat(a.today)
DB = os.path.join(a.home, "data", "progress.db")


def excluded(d, ex):  # .NET DayOfWeek: Sunday=0 ... Saturday=6
    return (d.weekday() + 1) % 7 in ex


def plan_day_for(start, ex, target):
    n, d = 0, start
    while d <= target:
        n += 0 if excluded(d, ex) else 1
        d += dt.timedelta(1)
    return n


def date_for(start, ex, day):
    n, d = 0, start
    while True:
        if not excluded(d, ex):
            n += 1
            if n == day:
                return d
        d += dt.timedelta(1)


def split(dur, left, cap, minp):
    """Parts for one task, given minutes left on the current day. Returns [(minutes, new_day_before)]."""
    out, rem = [], dur
    while rem > 0:
        if left < minp:
            out.append((None, True)); left = cap; continue
        take = min(rem, left)
        r = rem - take
        if 0 < r < minp:                       # never leave a tiny tail
            take = rem - minp
            if take < minp:                    # task too small to split: move it whole
                out.append((None, True)); left = cap; continue
        out.append((take, False)); rem -= take; left -= take
    return out


def main():
    ro = sqlite3.connect(DB)  # selects only; mode=ro cannot open a WAL db that has no -shm
    report, jobs = [], []
    for pid in (a.only or ["netherlands", "claude-code-10-level-mastery", "ai-microsolutions-brand-30"]):
        path = os.path.join(a.home, "plans", "active", pid + ".json")
        plan = json.load(open(path, encoding="utf-8"))
        start = dt.date.fromisoformat(plan["start_date"]); ex = plan["excluded_weekdays"]
        off = {r[0] for r in ro.execute("select day from plan_days_off where plan_id=?", (pid,))}
        ov = dict(ro.execute("select task_text,assigned_day from task_overrides where plan_id=?", (pid,)))
        done = {r[0] for r in ro.execute("select task_text from task_completions where plan_id=? and completed=1", (pid,))}
        notes = {r[0] for r in ro.execute("select task_text from task_notes where plan_id=?", (pid,))}
        # a title used twice (one done, one open) cannot keep its override key: flag it
        titles = [t["task"] for ph in plan["phases"] for t in ph["tasks"]]
        dups = {x for x in titles if titles.count(x) > 1}
        entries = [(pi, ti, t) for pi, ph in enumerate(plan["phases"]) for ti, t in enumerate(ph["tasks"])]
        open_ = [(pi, ti, t) for pi, ti, t in entries if t["task"] not in done]
        open_.sort(key=lambda e: (ov.get(e[2]["task"], e[2]["day"]), e[2]["day"], e[0], e[1]))
        day = plan_day_for(start, ex, today) + 1
        while day in off: day += 1
        left = a.cap
        new_by_phase = {i: [] for i in range(len(plan["phases"]))}
        note_moves, removed_texts, nparts, before = [], [], 0, 0
        perday = {}
        for pi, ti, t in open_:
            removed_texts.append(t["task"]); dur = int(t.get("duration_min") or 0); before += dur
            title = t["task"] + (" (repeat)" if t["task"] in dups else "")
            if dur == 0:
                n = copy.deepcopy(t); n["day"] = day; n["task"] = title
                new_by_phase[pi].append((day, n)); nparts += 1; continue
            plist = split(dur, left, a.cap, a.min_part)
            parts = []
            for m, newday in plist:
                if newday:
                    day += 1
                    while day in off: day += 1
                    left = a.cap
                else:
                    parts.append((m, day)); left -= m
                    perday[day] = perday.get(day, 0) + m
            # a "move whole" marker may precede the parts; the parts list holds only real placements
            k = len(parts)
            for i, (m, d) in enumerate(parts, 1):
                n = copy.deepcopy(t); n["day"] = d; n["duration_min"] = m
                n["task"] = title if k == 1 else f"{title} ({i}/{k})"
                if k > 1:
                    n["detail"] = f"Part {i} of {k} (about {m} min). " + (t.get("detail") or "")
                    if i > 1: n.pop("mentor_note", None)
                new_by_phase[pi].append((d, n)); nparts += 1
            if t["task"] in notes and k >= 1:
                note_moves.append((t["task"], new_by_phase[pi][-k][1]["task"]))
        # assemble: done tasks stay exactly as they are; new parts follow their phase's done tasks
        out = copy.deepcopy(plan)
        for pi, ph in enumerate(out["phases"]):
            ph["tasks"] = [t for t in ph["tasks"] if t["task"] in done] + [n for _, n in sorted(new_by_phase[pi], key=lambda x: x[0])]
        out["phases"] = [ph for ph in out["phases"] if ph["tasks"]]
        last = max(t["day"] for ph in out["phases"] for t in ph["tasks"])
        out["total_days"] = last
        after = sum(int(t.get("duration_min") or 0) for ph in out["phases"] for t in ph["tasks"] if t["task"] not in done)
        mx = max(perday.values()) if perday else 0
        first_day = min(perday) if perday else None
        report.append(dict(plan=pid, open_tasks=len(open_), new_parts=nparts, minutes_before=before, minutes_after=after,
                           max_min_per_day=mx, first=str(date_for(start, ex, first_day)) if first_day else None,
                           last_day=last, finishes=str(date_for(start, ex, last)), old_total=plan.get("total_days"),
                           dups=sorted(dups & {t['task'] for _, _, t in open_}), notes_moved=len(note_moves)))
        jobs.append((pid, path, out, removed_texts, note_moves, done))
    for r in report: print(json.dumps(r, ensure_ascii=False))
    ok = all(r["minutes_before"] == r["minutes_after"] and r["max_min_per_day"] <= a.cap for r in report)
    print("CHECKS", "PASS" if ok else "FAIL")
    qpath, qout, qok = (None, None, True) if a.only else queued_job()
    ok = ok and qok
    print("QUEUED CHECK", "PASS" if qok else "FAIL")
    if not a.apply or not ok: return
    if subprocess.run(["pgrep", "-f", "Planillium.Mac"], capture_output=True).stdout.strip():
        sys.exit("Planillium is running: quit it first.")
    con = sqlite3.connect(DB)
    try:
        with con:
            for pid, path, out, removed, note_moves, done in jobs:
                con.executemany("delete from task_overrides where plan_id=? and task_text=?", [(pid, t) for t in removed if t not in done])
                for old, new in note_moves:
                    if old != new: con.execute("update task_notes set task_text=? where plan_id=? and task_text=?", (new, pid, old))
        for pid, path, out, *_ in jobs:
            fd, tmp = tempfile.mkstemp(dir=os.path.dirname(path)); os.close(fd)
            json.dump(out, open(tmp, "w", encoding="utf-8"), ensure_ascii=False, indent=2)
            os.replace(tmp, path)
        if qpath:
            fd, tmp = tempfile.mkstemp(dir=os.path.dirname(qpath)); os.close(fd)
            json.dump(qout, open(tmp, "w", encoding="utf-8"), ensure_ascii=False, indent=2)
            os.replace(tmp, qpath)
        print("APPLIED")
    finally:
        con.close()

def queued_job():
    """Queued plan: no dates yet. Re-cut every task to parts of <= cap min, packed from day 1 in the same order."""
    path = os.path.join(a.home, "plans", "queued", "ai-agent-architect-fast-track.json")
    plan = json.load(open(path, encoding="utf-8"))
    day, left, before, perday = 1, a.cap, 0, {}
    out = copy.deepcopy(plan)
    for ph in out["phases"]:
        new = []
        for t in sorted(ph["tasks"], key=lambda x: x["day"]):
            dur = int(t.get("duration_min") or 0); before += dur
            parts = []
            for m, nd in split(dur, left, a.cap, a.min_part):
                if nd: day += 1; left = a.cap
                else: parts.append((m, day)); left -= m; perday[day] = perday.get(day, 0) + m
            k = len(parts)
            for i, (m, d) in enumerate(parts, 1):
                n = copy.deepcopy(t); n["day"] = d; n["duration_min"] = m
                if k > 1:
                    n["task"] = f"{t['task']} ({i}/{k})"
                    n["detail"] = f"Part {i} of {k} (about {m} min). " + (t.get("detail") or "")
                    if i > 1: n.pop("mentor_note", None)
                new.append(n)
        ph["tasks"] = new
    out["total_days"] = max(t["day"] for ph in out["phases"] for t in ph["tasks"])
    after = sum(int(t.get("duration_min") or 0) for ph in out["phases"] for t in ph["tasks"])
    print(json.dumps(dict(plan="queued/" + plan["id"], tasks_before=sum(len(ph["tasks"]) for ph in plan["phases"]),
          parts=sum(len(ph["tasks"]) for ph in out["phases"]), minutes_before=before, minutes_after=after,
          max_min_per_day=max(perday.values()), total_days=out["total_days"])))
    return path, out, before == after and max(perday.values()) <= a.cap


main()

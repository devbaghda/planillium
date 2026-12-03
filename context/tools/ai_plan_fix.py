#!/usr/bin/env python3
"""One-off (3 Dec 2026): AI brand plan. Drop Reddit (dropped 9 Oct), take LinkedIn wording from Postings/docs/brand-plan.json,
collapse split parts back to whole tasks, and record 4 tasks as done. Needs the app closed. Run, then rewrite_plans.py --only ai-microsolutions-brand-30 --apply."""
import copy, datetime as dt, json, os, re, shutil, sqlite3, sys
H = os.path.expanduser("~/Library/Application Support/Planillium")
PL = f"{H}/plans/active/ai-microsolutions-brand-30.json"; DB = f"{H}/data/progress.db"; PID = "ai-microsolutions-brand-30"
bp = json.load(open(os.path.expanduser("~/CLAUDE/Postings/docs/brand-plan.json")))
new_by = {t["task"]: t for ph in bp["phases"] for t in ph["tasks"]}
RENAME = {"Draft post #1 in both platform versions": "Draft post #1 for LinkedIn",
          "Publish post #2 on Reddit and stay in the thread": "Publish post #2 on LinkedIn and stay in the thread",
          "Draft the give-away-the-method Reddit post": "Draft the give-away-the-method LinkedIn post"}
DROP = {"Start the Reddit standing clock"}
DONE = {"Fold in the stray Planillium posting tracker": "2026-10-09",
        "Draft post #1 for LinkedIn": "2026-10-13",
        "Produce the attachment for post #1": "2026-10-13",
        "Publish post #1 on LinkedIn and work the first 90 minutes": "2026-10-13"}
plan = json.load(open(PL)); ex = plan["excluded_weekdays"]; start = dt.date.fromisoformat(plan["start_date"])
def pday(d):
    n, x = 0, start
    while x <= d:
        n += 0 if (x.weekday() + 1) % 7 in ex else 1; x += dt.timedelta(1)
    return n
con = sqlite3.connect(DB)
done_old = {r[0] for r in con.execute("select task_text from task_completions where plan_id=? and completed=1", (PID,))}
phases = []
for ph in plan["phases"]:
    keep = [t for t in ph["tasks"] if t["task"] in done_old]
    whole = {}
    for t in ph["tasks"]:
        if t["task"] in done_old: continue
        b = re.sub(r" \(\d+/\d+\)$", "", t["task"])
        if b in whole: whole[b]["duration_min"] += t.get("duration_min") or 0; continue
        w = copy.deepcopy(t); w["task"] = b
        w["detail"] = re.sub(r"^Part 1 of \d+ \(about \d+ min\)\. ", "", w.get("detail") or "")
        whole[b] = w
    out = []
    for b, w in whole.items():
        if b in DROP: continue
        if b in RENAME: w = copy.deepcopy(new_by[RENAME[b]]); w["day"] = whole[b]["day"]; b = RENAME[b]
        if b in DONE:
            w["day"] = pday(dt.date.fromisoformat(DONE[b])); w["completed_on"] = DONE[b]
        out.append(w)
    phases.append((ph, keep, out))
rows, ledger = [], {}
for ph, keep, out in phases:
    ph["tasks"] = keep + [{k: v for k, v in w.items() if k != "completed_on"} for w in out]
    for w in out:
        if "completed_on" in w: rows.append((w["day"], w["task"], w["completed_on"]))
plan["phases"] = [ph for ph in plan["phases"] if ph["tasks"]]
print("done rows:", rows)
if "--apply" not in sys.argv: sys.exit("dry run")
bk = f"{H}/data/backups/pre-planrewrite-2026-12-03/step2"; os.makedirs(bk, exist_ok=True)
shutil.copy(PL, bk); b2 = sqlite3.connect(f"{bk}/progress.db"); con.backup(b2); b2.close()
rate_t, rate_b = 10, 3
with con:
    for day, text, d in rows:
        n = con.execute("select count(*) from task_completions where completed=1 and substr(completed_at,1,10)=?", (d,)).fetchone()[0]
        delta = rate_t + (rate_b if n >= 1 else 0)
        ts = f"{d} 12:00:00"
        con.execute("insert into task_completions(plan_id,plan_day,task_text,completed,completed_at,last_updated) values(?,?,?,?,?,?)", (PID, day, text, 1, ts, ts))
        con.execute("insert into score_ledger(ts,date,delta,reason,detail) values(?,?,?,?,?)",
                    (dt.datetime.now().strftime("%Y-%m-%d %H:%M:%S"), d, delta, "task_completed", f"retro credit: {text[:60]}"))
        print(d, text[:50], "+%d" % delta)
json.dump(plan, open(PL, "w", encoding="utf-8"), ensure_ascii=False, indent=2)

#!/usr/bin/env python3
"""What should AGENT do next in the identity study?   python3 tools/identity/status.py AGENT   (no AGENT: overview)
Status comes from files: catalog/<batch>.<agent>.tsv = labelled, catalog/<batch>.tsv = judged,
taxonomy-drafts/<agent>.md, taxonomy.md containing 'v1 agreed', DISCUSSION.md threads that name you as waiting."""
import os, re, sys
ID = os.path.join(os.path.dirname(__file__), "..", "..", "identity")
A = ["Claude", "Codex", "Antigravity", "Cursor"]
ex = lambda *p: os.path.exists(os.path.join(ID, *p))
sched = []
for l in open(os.path.join(ID, "SCHEDULE.md"), encoding="utf-8"):
    m = re.match(r"\| (\S+) \| (\w+), (\w+) \| (\w+) \|", l)
    if m and m.group(1) != "batch": sched.append((m.group(1), m.group(2), m.group(3), m.group(4)))
disc = open(os.path.join(ID, "DISCUSSION.md"), encoding="utf-8").read()
threads = re.split(r"(?m)^### ", disc)[1:]
def open_threads(agent):
    out = []
    for t in threads:
        head = t.splitlines()[0]
        if "[closed]" in head or "[for the user]" in head: continue
        # waiting on you: listed in 'Waiting on:' line and you haven't replied with '- <Agent>' since
        w = re.search(r"(?m)^Waiting on: (.*)$", t)
        if w and agent in w.group(1) and not re.search(rf"(?m)^- \*\*{agent}\b", t): out.append(head.strip())
    return out
v1 = ex("taxonomy.md") and "v1 agreed" in open(os.path.join(ID, "taxonomy.md"), encoding="utf-8").read()
def nxt(agent):
    todo = [f"reply in {t}" for t in open_threads(agent)]
    if not ex("taxonomy-drafts", agent + ".md") or not ex("catalog", f"Calibration.{agent}.tsv"):
        todo.append("S1.1: blind calibration labels + your taxonomy draft"); return todo
    if not all(ex("taxonomy-drafts", a + ".md") for a in A):
        todo.append("wait: other agents' S1.1 (" + ", ".join(a for a in A if not ex("taxonomy-drafts", a + ".md")) + ")"); return todo
    if not v1:
        todo.append("S1.2: merge the taxonomy drafts into taxonomy.md v1" if agent == "Cursor" else "S1.2: vote in the taxonomy D-threads"); return todo
    for b, x, y, j in sched:
        if agent in (x, y) and not ex("catalog", f"{b}.{agent}.tsv"): todo.append(f"label {b} (blind, with {y if agent == x else x})"); break
    for b, x, y, j in sched:
        if j == agent and ex("catalog", f"{b}.{x}.tsv") and ex("catalog", f"{b}.{y}.tsv") and not ex("catalog", f"{b}.tsv"):
            todo.append(f"judge {b} (compare.py {b})"); break
    return todo or ["nothing ready: wait and check again"]
for a in ([sys.argv[1]] if len(sys.argv) > 1 else A):
    print(a + ":"); [print("  -", t) for t in nxt(a)]

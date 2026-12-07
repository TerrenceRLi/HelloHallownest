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
        if agent in (x, y) and not ex("catalog", f"{b}.{agent}.tsv") and not ex("catalog", f"{b}.tsv"): todo.append(f"label {b} (blind, with {y if agent == x else x})"); break
    for b, x, y, j in sched:
        if j == agent and sum(ex("catalog", f"{b}.{a}.tsv") for a in A) >= 2 and not ex("catalog", f"{b}.tsv"):
            todo.append(f"judge {b} (compare.py {b})"); break
    # substitutes (2026-12-06): an agent with no catalog output for IDLE_MIN minutes is treated as away; any agent who is
    # neither labeller nor judge of a batch may take an away labeller's place, and any non-labeller an away judge's place
    if not todo:
        for b, x, y, j in sched:   # review mode: one label only, its partner away -> a reviewed second label (non-blind)
            labels = [a for a in A if ex("catalog", f"{b}.{a}.tsv")]
            if len(todo) == 0 and not ex("catalog", f"{b}.tsv") and len(labels) == 1 and agent not in labels and agent != j \
               and all(away(m) for m in (x, y) if m not in labels):
                todo.append(f"review label {b} (check {labels[0]}'s labels against the sheets; write {b}.{agent}.tsv, notes 'review')"); break
        for b, x, y, j in sched:
            labels = [a for a in A if ex("catalog", f"{b}.{a}.tsv")]
            if ex("catalog", f"{b}.tsv"): continue
            if len(labels) == 0 and agent != j and agent not in (x, y) and any(away(m) for m in (x, y)):
                todo.append(f"substitute label {b} (blind; for away {', '.join(m for m in (x, y) if m not in labels and away(m))})"); break
        for b, x, y, j in sched:
            labels = [a for a in A if ex("catalog", f"{b}.{a}.tsv")]
            if not ex("catalog", f"{b}.tsv") and len(labels) >= 2 and agent not in labels and agent != j and away(j):
                todo.append(f"substitute judge {b} (for away {j}; compare.py {b})"); break
    # phase 3: blind equivalence proposals for every listed group (after any catalog work above)
    if not todo:
        for gp in sorted(glob.glob(os.path.join(ID, "equivalence", "*", "GROUPS.md"))):
            d = os.path.dirname(gp); m = os.path.basename(d)
            groups = re.findall(r"^\| (G\d+) \| (.+?) \| (.+?) \| \d+ \| (\w+) \|", open(gp, encoding="utf-8").read(), re.M)
            mine = [g for g in groups if not os.path.exists(os.path.join(d, f"{g[0]}.{agent}.md")) and not os.path.exists(os.path.join(d, f"{g[0]}.md"))]
            if mine: todo.append(f"propose {m} {mine[0][0]} ({mine[0][1]} > {mine[0][2]}; blind) - {len(mine)} groups left"); break
        for gp in sorted(glob.glob(os.path.join(ID, "equivalence", "*", "GROUPS.md"))):
            d = os.path.dirname(gp); m = os.path.basename(d)
            for g in re.findall(r"^\| (G\d+) \| (.+?) \| (.+?) \| \d+ \| (\w+) \|", open(gp, encoding="utf-8").read(), re.M):
                props = [a for a in A if os.path.exists(os.path.join(d, f"{g[0]}.{a}.md"))]
                done = os.path.exists(os.path.join(d, f"{g[0]}.md"))
                # merge when Antigravity and Cursor have proposed (Codex away; Claude's merge/proposal is the third view on major groups)
                # 2026-12-06 19:00: while Codex and Cursor are both away, Claude's blind proposal counts as the second view
                second = {"Codex", "Cursor"} | ({"Claude"} if away("Codex") and away("Cursor") else set())
                if g[3] == agent and not done and "Antigravity" in props and (second & set(props)):
                    todo.append(f"merge {m} {g[0]} ({len(props)} proposals) -> {m}/{g[0]}.md"); break
    return todo or ["nothing ready: wait and check again"]

import time, glob
IDLE_MIN = 45
def away(a):
    """No commit mentioning the agent in the last IDLE_MIN minutes (any work counts: labels, votes, kits)."""
    import subprocess
    try:
        log = subprocess.run(["git", "log", f"--since={IDLE_MIN}.minutes", "--format=%s"], cwd=os.path.join(ID, ".."),
                             capture_output=True, text=True).stdout
    except Exception: return False
    # an agent's own commits name it; commits by others that merely mention it ("for away Codex") don't count
    mine = [l for l in log.splitlines() if a.lower() in l.lower() and not re.search(r"(for|substitut\w*|partner) (away )?" + a, l, re.I)
            and not (a != "Claude" and "Claude" in l)]
    return not mine
for a in ([sys.argv[1]] if len(sys.argv) > 1 else A):
    if away(a): print(f"({a}: no catalog output for {IDLE_MIN}+ min - treated as away; others may substitute)")
    print(a + ":"); [print("  -", t) for t in nxt(a)]

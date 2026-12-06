#!/usr/bin/env python3
"""Writes identity/SCHEDULE.md: who labels and who judges each batch (pairs rotate; nobody judges a batch they labelled).
   python3 tools/identity/schedule.py   (re-run after new batches are planned; existing assignments stay as they are)"""
import os, re, json
ID = os.path.join(os.path.dirname(__file__), "..", "..", "identity")
A = ["Claude", "Codex", "Antigravity", "Cursor"]
PAIRS = [("Claude", "Codex"), ("Antigravity", "Cursor"), ("Claude", "Antigravity"), ("Codex", "Cursor"), ("Claude", "Cursor"), ("Codex", "Antigravity")]
order = ["Crossroads", "FogCanyon", "Greenpath"]
bs = sorted(f[:-4] for f in os.listdir(os.path.join(ID, "batches")) if f.endswith(".txt") and f != "Calibration.txt")
def key(b):
    s, n = b.rsplit("-", 1)
    return (order.index(s) if s in order else 9, s, int(n))
bs.sort(key=key)
keep = {}
p = os.path.join(ID, "SCHEDULE.md")
if os.path.exists(p):
    for l in open(p, encoding="utf-8"):
        m = re.match(r"\| (\S+) \| (\w+), (\w+) \| (\w+) \|", l)
        if m: keep[m.group(1)] = (m.group(2), m.group(3), m.group(4))
L = ["# Schedule (identity study) - see README.md for the rules", "",
     "Status is not written here: it comes from the files (`python3 tools/identity/status.py AGENT` says what you do next).", "",
     "## Phase 0 - set-up (all four, now)", "",
     "- **S0.1** Read README.md, user-patterns.md, areas.md. Reply in DISCUSSION.md **D-001** (sub-areas: wrong rooms, missing",
     "  sub-areas, which rooms are the hot spring / stag station / arenas / No Eyes / Stone Sanctuary / Lake of Unn / Overgrown Mound -",
     "  look at data/rooms/<Room>.png) and **D-002** (user patterns: anything wrong or missing - look at the locked cells yourself).", "",
     "## Phase 1 - taxonomy (all four, blind)", "",
     "- **S1.1** Label `batches/Calibration.txt` (60 sprites, sheets `data/sheets/Calibration-*.png`) with YOUR OWN category tree:",
     "  write `taxonomy-drafts/<you>.md` (the tree, each node: definition, inclusion rule, 2+ example sprites, not-to-confuse-with)",
     "  and `catalog/Calibration.<you>.tsv`. Blind: don't open other agents' drafts or tsv until both of yours are committed.",
     "- **S1.2** (after all four S1.1) **Cursor** merges the four trees into `taxonomy.md` v1 and opens one D-thread per real",
     "  difference (which split, which name, which level). Everyone votes in each thread; majority of four decides, 2-2 goes",
     "  to **For the user**. Cursor marks `taxonomy.md` 'v1 agreed' when no thread is open.", "",
     "## Phase 2 - catalog (after taxonomy v1)", "",
     "Each batch: the two labellers write `catalog/<batch>.<agent>.tsv` blind; then the judge runs",
     "`python3 tools/identity/compare.py <batch>`, settles every difference (asking the labellers in a D-thread when unsure)",
     "and writes `catalog/<batch>.tsv`. A taxonomy change found on the way = a new D-thread, not a silent edit.", "",
     "| batch | labellers | judge |", "|---|---|---|"]
for i, b in enumerate(bs):
    if b in keep: a, c, j = keep[b]
    else:
        a, c = PAIRS[i % len(PAIRS)]
        others = [x for x in A if x not in (a, c)]
        j = others[(i // len(PAIRS)) % 2]
    L.append(f"| {b} | {a}, {c} | {j} |")
L += ["", "## Phase 3 - equivalence (after the source and target styles are catalogued)", "",
      "Crossroads -> Fog Canyon first, then Crossroads -> Greenpath. Claude lists the source groups in",
      "`equivalence/<FROM>-<TO>/GROUPS.md` with a judge per group (rotating). All four write blind proposals",
      "`equivalence/<FROM>-<TO>/<group>.<agent>.md`; the judge merges into `equivalence/<FROM>-<TO>.md` with votes and dissent.", ""]
open(p, "w", encoding="utf-8").write("\n".join(L) + "\n")
print(len(bs), "batches scheduled")

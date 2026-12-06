#!/usr/bin/env python3
"""Differences between the blind label files of a batch:  python3 tools/identity/compare.py BATCH
Writes identity/catalog/<BATCH>.diff.md (for the judge) and prints a summary."""
import os, sys, csv, glob
ID = os.path.join(os.path.dirname(__file__), "..", "..", "identity")
b = sys.argv[1]
files = sorted(f for f in glob.glob(os.path.join(ID, "catalog", f"{b}.*.tsv")))
rows = {}
for f in files:
    agent = os.path.basename(f)[len(b) + 1:-4]
    with open(f, encoding="utf-8") as fh:
        for r in csv.DictReader(fh, delimiter="\t"): rows.setdefault(r["sprite"].strip(), {})[agent] = r
agents = [os.path.basename(f)[len(b) + 1:-4] for f in files]
cols = ["category", "function", "area"]   # decisions; material/set wording differences are not listed (judge merges them)
L = [f"# {b}: differences between {', '.join(agents)}", ""]
nd = 0
for s, by in rows.items():
    diffs = []
    for c in cols:
        vals = {a: (by[a].get(c) or "").strip() for a in by}
        norm = {a: v.lower() for a, v in vals.items()}
        if c == "category":   # same top two levels = minor
            top = {a: " > ".join(v.split(" > ")[:2]) for a, v in norm.items()}
            if len(set(norm.values())) > 1: diffs.append((c + ("" if len(set(top.values())) == 1 else " **MAJOR**"), vals))
        elif len(set(norm.values())) > 1: diffs.append((c, vals))
    missing = [a for a in agents if a not in by]
    if diffs or missing:
        nd += 1
        L.append(f"## {s}")
        if missing: L.append(f"- missing from: {', '.join(missing)}")
        for c, vals in diffs: L.append(f"- {c}: " + " | ".join(f"{a}: {v}" for a, v in vals.items()))
        for a in by: L.append(f"  - {a} identity: {by[a].get('identity', '')}")
        L.append("")
open(os.path.join(ID, "catalog", f"{b}.diff.md"), "w", encoding="utf-8").write("\n".join(L) + "\n")
print(f"{len(rows)} sprites, {nd} with differences -> identity/catalog/{b}.diff.md")

#!/usr/bin/env python3
"""Write a batch's agreed labels:  python3 tools/identity/judge.py BATCH BASE_AGENT JUDGE OVERRIDES.json
Starts from BASE_AGENT's row for every sprite (the other labeller's row fills gaps), applies the judge's overrides
{sprite: {column: value, ...}} and records the ruling in the notes column. -> identity/catalog/<BATCH>.tsv"""
import csv, json, os, sys, glob
ID = os.path.join(os.path.dirname(__file__), "..", "..", "identity")
b, base, judge, ov = sys.argv[1], sys.argv[2], sys.argv[3], json.load(open(sys.argv[4], encoding="utf-8"))
rows = {}
for f in sorted(glob.glob(os.path.join(ID, "catalog", f"{b}.*.tsv"))):
    a = os.path.basename(f)[len(b) + 1:-4]
    if a == "diff": continue
    for r in csv.DictReader(open(f, encoding="utf-8"), delimiter="\t"): rows.setdefault(r["sprite"].strip(), {})[a] = r
cols = ["sprite", "category", "identity", "function", "area", "material", "set", "evidence", "confidence", "notes"]
with open(os.path.join(ID, "catalog", f"{b}.tsv"), "w", encoding="utf-8", newline="") as fh:
    w = csv.writer(fh, delimiter="\t", lineterminator="\n"); w.writerow(cols)
    for s, by in rows.items():
        r = dict(by.get(base) or next(iter(by.values())))
        o = ov.get(s, {})
        r.update({k: v for k, v in o.items() if k != "why"})
        r["notes"] = (r.get("notes") or "").strip() + (f" | judged by {judge}: {o['why']}" if "why" in o else "")
        w.writerow([r.get(c, "") for c in cols])
print(len(rows), "rows ->", f"identity/catalog/{b}.tsv")

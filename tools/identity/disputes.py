#!/usr/bin/env python3
"""Compact view of a batch's real disputes for a judge: python3 tools/identity/disputes.py BATCH
Shows category/function disputes that the conventions (autojudge.py) don't settle, with both identities and the data."""
import json, csv, glob, os, sys
ID = os.path.join(os.path.dirname(__file__), "..", "..", "identity")
b = sys.argv[1]
c = json.load(open(os.path.join(ID, "data", "sprite-context.json"), encoding="utf-8"))
DEPTHY = {"background scenery near", "background scenery far", "foreground framing", "ceiling", "wall face", "terrain edge dressing", "ceiling face"}
d = {}
for f in glob.glob(os.path.join(ID, "catalog", f"{b}.*.tsv")):
    a = os.path.basename(f).split(".")[-2]
    for r in csv.DictReader(open(f, encoding="utf-8"), delimiter="\t"): d.setdefault(r["sprite"].strip(), {})[a] = r
for s, by in d.items():
    cats = {r["category"] for r in by.values()}; fs = {r["function"] for r in by.values()}
    fun_real = len(fs) > 1 and not fs <= DEPTHY
    if len(cats) > 1 or fun_real:
        v = c.get(s, {})
        print(f"* {s}  z{v.get('z')} size{v.get('size')} solid{v.get('solid')} par{list(v.get('parents', {}))[:3]} tags{[t for t in v.get('tags', {}) if t not in ('scenery','background','foreground')][:4]} fsm{list(v.get('fsms', {}))[:2]} rooms{list(v.get('rooms', {}))[:2]}")
        for a, r in by.items(): print(f"    {a}: [{r['category']}] [{r['function']}] {r['identity'][:90]}")

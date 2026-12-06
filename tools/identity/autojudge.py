#!/usr/bin/env python3
"""Convention overrides for a batch (README judging conventions), merged with a judge's manual overrides:
   python3 tools/identity/autojudge.py BATCH MANUAL.json OUT.json
- area disputes -> majority sub-area of the sprite's uses (else 'shared')
- function disputes between depth words / 'ceiling' / 'wall face' / 'terrain edge dressing' / 'foreground framing'
  -> median z: < -0.5 foreground framing; background (> 0.6) near (< 5) or far (>= 5); otherwise the base labeller's word
Manual entries win."""
import json, csv, glob, os, sys
ID = os.path.join(os.path.dirname(__file__), "..", "..", "identity")
b, man, out = sys.argv[1], json.load(open(sys.argv[2])) if os.path.exists(sys.argv[2]) else {}, sys.argv[3]
c = json.load(open(os.path.join(ID, "data", "sprite-context.json"), encoding="utf-8"))
DEPTHY = {"background scenery near", "background scenery far", "foreground framing", "ceiling", "wall face", "terrain edge dressing"}
def maj(k):
    a = {x: n for x, n in c[k]["areas"].items() if x != "-"}
    if not a: return "shared"
    t = max(a, key=a.get); return t if a[t] * 2 > sum(c[k]["areas"].values()) else "shared"
d = {}
for f in glob.glob(os.path.join(ID, "catalog", f"{b}.*.tsv")):
    a = os.path.basename(f).split(".")[-2]
    for r in csv.DictReader(open(f, encoding="utf-8"), delimiter="\t"): d.setdefault(r["sprite"].strip(), {})[a] = r
ov = {}
for s, by in d.items():
    if s not in c: continue
    o, why = {}, []
    if len({r["area"] for r in by.values()}) > 1: o["area"] = maj(s); why.append("area by majority")
    fs = {r["function"] for r in by.values()}
    if len(fs) > 1 and fs <= DEPTHY:
        z = c[s]["z"][1]
        if z < -0.5: o["function"] = "foreground framing"
        elif z > 0.6: o["function"] = "background scenery near" if z < 5 else "background scenery far"
        else: o["function"] = next((f for f in fs if f in ("wall face", "terrain edge dressing")), sorted(fs)[0])
        why.append(f"function by median z {z}")
    if o: o["why"] = "; ".join(why); ov[s] = o
for s, m in man.items(): ov[s] = {**ov.get(s, {}), **m, "why": "; ".join(x for x in (ov.get(s, {}).get("why"), m.get("why")) if x)}
json.dump(ov, open(out, "w"), indent=1); print(len(ov), "overrides ->", out)

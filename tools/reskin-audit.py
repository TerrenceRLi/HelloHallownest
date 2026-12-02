"""Reskin audit: what a style mapping does to every exported room, as numbers (run by tools/reskin-audit.sh).

Run with the Windows Python (it has Pillow + numpy):
    python.exe -I reskin-audit.py EXPORT_DIR FIXTURE_DIR OUT_DIR

FIXTURE_DIR holds style-map.json and fx_CR / fx_GP / fx_FC, each with the reskin.json that the editor's
--stylereskin wrote for "every room not of that style -> that style" (reskin-audit.sh makes them).

Writes OUT_DIR/reskin-audit.json and OUT_DIR/reskin-audit.md:
  1. tint conflicts  - a replacement keeps the replaced object's renderer colour (tint) unless its cell sets `tint`.
     Listed: targets whose colour in the reskinned room differs from the colour they have in their own style's rooms
     (Greenpath grass tint (0.24,0.45,0.31) turning Crossroads rubble green; Fog Canyon silhouettes (tint 0,0,0)
     shown at full brightness...).
  2. off-tone        - targets (as they really look, with that tint) whose hues fall outside the target style's range.
  3. leftovers       - visible pictures of a reskinned room that no rule replaces and that aren't in the target style.
  4. not reskinnable - non-SpriteRenderer art per room (meshes, particles, tk2d): reskin can't touch it.
"""
import json, os, sys
from collections import Counter, defaultdict
import numpy as np
from PIL import Image

EXP, FIX, OUT = sys.argv[1], sys.argv[2], sys.argv[3]
STY = {"CR": "Crossroads", "GP": "Greenpath", "FC": "Fog Canyon"}
# tone ranges of each style (hue classes of the picture as shown: raw pixels x renderer colour)
EXPECTED = {
    "CR": {"blue", "neutral", "black"},                       # dark blue / blue-grey stone
    "GP": {"green", "teal", "blue", "neutral", "black"},      # moss green, teal, blue-grey stone underneath
    "FC": {"purple", "blue", "teal", "neutral", "black"},     # lavender / lilac / pink bubbles, dark teal fronds
}

idx = json.load(open(os.path.join(EXP, "sprites", "index.json")))
byname = {}
for m in idx.values():
    if m["name"] not in byname or m["key"] == m["name"]:
        byname[m["name"]] = m

_tone = {}
def tone(name, tint=(1, 1, 1)):
    tint = tuple(round(float(x), 2) for x in tint[:3])
    if (name, tint) in _tone: return _tone[(name, tint)]
    res = None
    m = byname.get(name)
    p = m and os.path.join(EXP, "sprites", m["key"] + ".png")
    if p and os.path.exists(p):
        a = np.asarray(Image.open(p).convert("RGBA")).reshape(-1, 4).astype(np.float32) / 255
        a = a[a[:, 3] > 0.5]
        if len(a):
            rgb = a[:, :3] * np.array(tint, dtype=np.float32)
            mx, mn = rgb.max(1), rgb.min(1)
            s = np.where(mx > 0, (mx - mn) / np.maximum(mx, 1e-6), 0)
            r, g, b = rgb[:, 0], rgb[:, 1], rgb[:, 2]
            d = np.maximum(mx - mn, 1e-6)
            h = np.where(mx == r, ((g - b) / d) % 6, np.where(mx == g, (b - r) / d + 2, (r - g) / d + 4)) * 60
            col = (s > 0.18) & (mx > 0.12)
            n = len(a)
            f = lambda lo, hi: float(((h >= lo) & (h < hi) & col).sum()) / n
            res = dict(v=round(float(mx.mean()), 3), black=float(mx.mean()) < 0.06,
                       green=f(65, 165), teal=f(165, 185), blue=f(185, 255), purple=f(255, 345), warm=f(0, 65) + f(345, 361),
                       rgb=[round(float(x), 3) for x in rgb.mean(0)])
    _tone[(name, tint)] = res
    return res

def cls(t):
    if t is None: return "?"
    if t["black"]: return "black"
    c = {k: t[k] for k in ("green", "teal", "blue", "purple", "warm")}
    k = max(c, key=c.get)
    return k if c[k] >= 0.12 else "neutral"

def style_of(room, zone):
    if zone == "FOG_CANYON": return "FC"
    if room.startswith("Fungus3_"): return None
    if zone in ("MINES", "RESTING_GROUNDS") or room.startswith(("Mines_", "RestingGrounds_")): return None   # their own styles, not audited yet
    if zone in ("ROYAL_GARDENS", "CITY", "SOUL_SOCIETY", "LURIENS_TOWER", "LOVE_TOWER", "MONOMON_ARCHIVE") or room.startswith("Ruins") or room == "Room_nailsmith": return None   # no style yet
    if room in ("Room_nailmaster_02", "Room_Slug_Shrine") or room.startswith("Fungus1_") and room != "Fungus1_28": return "GP"
    return "CR"

rooms, vis, tints, native, nonsprite = {}, {}, defaultdict(Counter), defaultdict(Counter), {}
for r in sorted(os.listdir(EXP)):
    f = os.path.join(EXP, r, "scene.json")
    if not os.path.isfile(f): continue
    d = json.load(open(f, encoding="utf-8"))
    rooms[r] = style_of(r, d.get("mapZone"))
    c, ns = Counter(), Counter()
    for o in d["objects"]:
        rd = o.get("renderer")
        if not rd or not o.get("active") or not rd.get("enabled", True): continue
        color = rd.get("color") or [1, 1, 1, 1]
        if len(color) > 3 and color[3] < 0.02: continue
        if rd["kind"] == "SpriteRenderer" and rd.get("sprite"):
            c[rd["sprite"]] += 1
            t = tuple(round(x, 2) for x in color[:3])
            tints[(r, rd["sprite"])][t] += 1
            if rooms[r]: native[(rooms[r], rd["sprite"])][t] += 1
        elif rd["kind"] != "SpriteRenderer":
            ns[f'{rd["kind"]}|{o["name"].split(" (")[0]}'] += 1
    vis[r], nonsprite[r] = c, ns

sm = json.load(open(os.path.join(FIX, "style-map.json"), encoding="utf-8"))
sdef = {s["name"]: s for s in sm["styles"]}
inside = {}
for k, n in STY.items():
    s = set()
    for r, st in rooms.items():
        if st == k: s |= set(vis[r])
    s |= set(sdef[n].get("added") or []); s -= set(sdef[n].get("removed") or [])
    inside[k] = s

def native_tint(k, key):
    c = native[(k, key)]
    return c.most_common(1)[0][0] if c else (1.0, 1.0, 1.0)

report = {}
for k, n in STY.items():
    rules = json.load(open(os.path.join(FIX, "fx_" + k, "reskin.json"), encoding="utf-8"))["rules"]
    srcs = {x["from"] for x in rules}
    conflicts = defaultdict(lambda: dict(count=0, rooms=Counter(), sources=set(), tints=Counter(), shown=Counter()))
    offtone = defaultdict(lambda: dict(count=0, rooms=Counter(), sources=set(), shown=Counter()))
    for x in rules:
        targets = [(x["to"], x.get("tint"))] + [(p["to"], p.get("tint") or None) for p in x.get("parts") or []]
        for r in x["rooms"]:
            if r not in vis or x["from"] not in vis[r]: continue
            for tint, cnt in tints[(r, x["from"])].items():
                for t, own in targets:
                    shown_tint = tuple(own[:3]) if own and sum(tint[:3]) >= 0.15 else tint   # silhouettes stay black (mod: Reskin.Tinted)
                    if sum(shown_tint) < 0.05: continue      # black silhouettes stay black: fine when the source was black too
                    nt = native_tint(k, t)
                    c = cls(tone(t, shown_tint))
                    if max(abs(a - b) for a, b in zip(shown_tint, nt)) > 0.25:
                        e = conflicts[t]; e["count"] += cnt; e["rooms"][r] += cnt; e["sources"].add(x["from"])
                        e["tints"][str(shown_tint)] += cnt; e["native"] = str(nt); e["shown"][c] += cnt; e["nativeclass"] = cls(tone(t, nt))
                    if c not in EXPECTED[k]:
                        e = offtone[t]; e["count"] += cnt; e["rooms"][r] += cnt; e["sources"].add(x["from"]); e["shown"][c] += cnt
    left = defaultdict(lambda: dict(count=0, rooms=Counter(), shown=Counter()))
    for r, st in rooms.items():
        if st == k: continue
        for sp, cnt in vis[r].items():
            if sp in inside[k] or sp in srcs: continue
            for tint, c2 in tints[(r, sp)].items():
                t = tone(sp, tint)
                if sum(tint) < 0.05 or t is None or t["black"]: continue
                e = left[sp]; e["count"] += c2; e["rooms"][r] += c2; e["shown"][cls(t)] += c2
    # pictures KEPT in reskinned rooms because they belong to the target style (no rule): shown with the source room's tint
    kept = defaultdict(lambda: dict(count=0, rooms=Counter(), shown=Counter(), tints=Counter()))
    for r, st in rooms.items():
        if st == k: continue
        for sp, cnt in vis[r].items():
            if sp not in inside[k] or sp in srcs: continue
            for tint, c2 in tints[(r, sp)].items():
                if sum(tint) < 0.05: continue
                t = tone(sp, tint)
                if t is None or t["black"]: continue
                c = cls(t)
                if c in EXPECTED[k]: continue
                e = kept[sp]; e["count"] += c2; e["rooms"][r] += c2; e["shown"][c] += c2; e["tints"][str(tint)] += c2
    fix = lambda d: {key: {kk: (sorted(vv) if isinstance(vv, set) else dict(vv) if isinstance(vv, Counter) else vv) for kk, vv in v.items()} for key, v in sorted(d.items(), key=lambda kv: -kv[1]["count"])}
    report[k] = dict(rules=len(rules), tintConflicts=fix(conflicts), offTone=fix(offtone), keptOffTone=fix(kept), leftovers=fix(left))
report["notReskinnable"] = {r: dict(v) for r, v in nonsprite.items() if v}
os.makedirs(OUT, exist_ok=True)
json.dump(report, open(os.path.join(OUT, "reskin-audit.json"), "w", encoding="utf-8"), indent=1)

L = ["# Reskin audit", "", "Numbers per target style (every room not of that style reskinned to it). Details: reskin-audit.json.", ""]
for k, n in STY.items():
    R = report[k]
    L += [f"## -> {n}  ({R['rules']} rules)", "",
          f"- tint conflicts: {len(R['tintConflicts'])} target pictures, {sum(v['count'] for v in R['tintConflicts'].values())} objects",
          f"- off-tone (outside {', '.join(sorted(EXPECTED[k]))}): {len(R['offTone'])} target pictures, {sum(v['count'] for v in R['offTone'].values())} objects",
          f"- kept off-tone (target-style members left as they are, outside the range): {len(R['keptOffTone'])} pictures, {sum(v['count'] for v in R['keptOffTone'].values())} objects",
          f"- leftovers (not replaced, not {n}): {len(R['leftovers'])} pictures, {sum(v['count'] for v in R['leftovers'].values())} objects", ""]
    L += ["| target | objects | shown with tint | its tint in " + n + " | shown as | sources |", "|---|---|---|---|---|---|"]
    for t, v in list(R["tintConflicts"].items())[:25]:
        L.append(f"| `{t}` | {v['count']} | {', '.join(list(v['tints'])[:2])} | {v['native']} | {', '.join(f'{a} {b}' for a, b in v['shown'].items())} | {', '.join(v['sources'][:4])} |")
    L += ["", "Off-tone targets:", ""]
    for t, v in list(R["offTone"].items())[:25]:
        L.append(f"- `{t}` x{v['count']} shown {dict(v['shown'])} (from {', '.join(v['sources'][:4])}; rooms {', '.join(list(v['rooms'])[:4])})")
    L += ["", "Kept off-tone (members of this style left unchanged - remove from the style or give them a rule):", ""]
    for t, v in list(R["keptOffTone"].items())[:25]:
        L.append(f"- `{t}` x{v['count']} shown {dict(v['shown'])} with {', '.join(list(v['tints'])[:2])} - {', '.join(list(v['rooms'])[:5])}")
    L += ["", "Largest leftovers:", ""]
    for t, v in list(R["leftovers"].items())[:30]:
        L.append(f"- `{t}` x{v['count']} {dict(v['shown'])} - {', '.join(list(v['rooms'])[:5])}")
    L.append("")
open(os.path.join(OUT, "reskin-audit.md"), "w", encoding="utf-8").write("\n".join(L))
print(json.dumps({k: {kk: (len(vv) if isinstance(vv, dict) else vv) for kk, vv in report[k].items()} for k in STY}))

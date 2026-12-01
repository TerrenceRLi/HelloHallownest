"""Reskin geometry check: how each replacement sits compared with the object it replaces, in every reskinned room.

Run with the Windows Python (Pillow + numpy):
    python.exe -I reskin-geometry.py EXPORT_DIR FIXTURE_DIR OUT_DIR

FIXTURE_DIR is a tools/reskin-audit.sh run dir: fx_CR / fx_GP / fx_FC, each with geom.json written by the editor's
    HallownestEditor.exe --reskingeom fx_X\\geom.json --edits fx_X\\editor-edits.json
(every replaced object: its original picture and each replacement picture as pixel->world matrices, its solid colliders).

Everything is measured on the VISIBLE part of each picture (transparent margins trimmed, crop applied), in world units:
  size      - visible area / width / height of the replacement vs the original (far bigger or smaller)
  shift     - the replacement's centre moved away from the original's by more than half its size
  holes     - a dense (solid) picture replaced by a sparse one: walls/floors with see-through gaps
  hitbox    - the object has a solid collider the original covered but the replacement leaves bare (invisible wall/floor)
  outside   - replacement art reaching well outside the room where the original didn't
  loose     - a joined part that doesn't touch the rest of its cell
  missing   - a replacement picture that can't be placed (no metadata/PNG)
Plus mapping-level checks on style-map.json (a source in several rows, targets with no visible use in their style...).
Writes OUT_DIR/reskin-geometry.md + .json (per rule, then per room).
"""
import json, os, sys, math
from collections import defaultdict, Counter
import numpy as np
from PIL import Image

EXP, FIX, OUT = sys.argv[1], sys.argv[2], sys.argv[3]
STY = {"CR": "Crossroads", "GP": "Greenpath", "FC": "Fog Canyon"}
SPR = os.path.join(EXP, "sprites")

_trim = {}
def trim(file, w, h):
    """visible pixel box (x0, y0, x1, y1; y down) and density (opaque share of it)"""
    if file in _trim: return _trim[file]
    res = None
    p = file and os.path.join(SPR, file + ".png")
    if p and os.path.exists(p):
        im = Image.open(p).convert("RGBA")
        a = np.asarray(im)[:, :, 3] > 40
        H, W = a.shape
        if a.any():
            ys, xs = np.where(a)
            sx, sy = (w or W) / W, (h or H) / H   # PNG may differ from meta size
            box = (xs.min() * sx, ys.min() * sy, (xs.max() + 1) * sx, (ys.max() + 1) * sy)
            res = dict(box=box, alpha=a, scale=(sx, sy))
    _trim[file] = res
    return res

def density(file, w, h, px):
    """opaque share inside pixel box px (meta pixels)"""
    t = trim(file, w, h)
    if t is None: return 0
    a, (sx, sy) = t["alpha"], t["scale"]
    x0, y0, x1, y1 = int(px[0] / sx), int(px[1] / sy), int(math.ceil(px[2] / sx)), int(math.ceil(px[3] / sy))
    sub = a[max(0, y0):max(0, y1), max(0, x0):max(0, x1)]
    return float(sub.mean()) if sub.size else 0

def visible_px(file, w, h, crop):
    t = trim(file, w, h)
    if t is None: return None
    x0, y0, x1, y1 = t["box"]
    if crop and len(crop) == 4:
        cx0, cx1 = crop[0] * w, crop[2] * w
        cy0, cy1 = (1 - crop[3]) * h, (1 - crop[1]) * h
        x0, y0, x1, y1 = max(x0, cx0), max(y0, cy0), min(x1, cx1), min(y1, cy1)
        if x1 <= x0 or y1 <= y0: return None
    return (x0, y0, x1, y1)

def world_box(m, px):
    xs, ys = [], []
    for x, y in ((px[0], px[1]), (px[2], px[1]), (px[2], px[3]), (px[0], px[3])):
        xs.append(x * m[0] + y * m[2] + m[4]); ys.append(x * m[1] + y * m[3] + m[5])
    return (min(xs), min(ys), max(xs), max(ys))

def area(b): return max(0, b[2] - b[0]) * max(0, b[3] - b[1])
def inter(a, b): return (max(a[0], b[0]), max(a[1], b[1]), min(a[2], b[2]), min(a[3], b[3]))
def union(bs): return (min(b[0] for b in bs), min(b[1] for b in bs), max(b[2] for b in bs), max(b[3] for b in bs))
def gap(a, b): return max(0, max(a[0], b[0]) - min(a[2], b[2]), max(a[1], b[1]) - min(a[3], b[3]))

STRUCT = {"Walls", "Floors", "Platforms", "Ceilings", "Rock", "Terrain"}
def structural(cat): return cat and any(s.lower() in cat.lower() for s in STRUCT)

ANIM = {"Animator", "BasicSpriteAnimator", "tk2dSpriteAnimator", "SimpleSpriteFade", "GrassSpriteBehaviour"}
_haz = {}
def hazards(room):
    """world polygons of static hazards (DamageHero colliders, not enemies)"""
    if room not in _haz:
        f = os.path.join(EXP, room, "scene.json")
        d = json.load(open(f, encoding="utf-8")) if os.path.exists(f) else {"objects": []}
        polys = []
        for o in d["objects"]:
            c = set(o.get("components") or [])
            if "DamageHero" not in c or "HealthManager" in c or not o.get("active"): continue
            for col in o.get("colliders") or []:
                if col.get("enabled") and col.get("points") and len(col["points"]) >= 3: polys.append(col["points"])
        _haz[room] = polys
    return _haz[room]
def inside(pt, poly):
    x, y = pt; c = False
    for i in range(len(poly)):
        x1, y1 = poly[i]; x2, y2 = poly[i - 1]
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1 + 1e-12) + x1: c = not c
    return c

_comps = {}
def comps(room):
    """path -> components of the room's export (scene.json)"""
    if room not in _comps:
        f = os.path.join(EXP, room, "scene.json")
        d = json.load(open(f, encoding="utf-8")) if os.path.exists(f) else {"objects": []}
        _comps[room] = {o["path"]: set(o.get("components") or []) for o in d["objects"]}
    return _comps[room]
def hazard_cat(cat): return cat and any(w in cat.lower() for w in ("spike", "thorn", "hazard"))

flags_all = {}
for k, n in STY.items():
    f = os.path.join(FIX, "fx_" + k, "geom.json")
    if not os.path.exists(f): continue
    rooms = json.load(open(f, encoding="utf-8-sig"))
    rtint = {}   # rule (from) -> tint the rule sets (None = keeps the object's colour)
    for x in json.load(open(os.path.join(FIX, "fx_" + k, "reskin.json"), encoding="utf-8-sig"))["rules"]:
        rtint.setdefault(x["from"], x.get("tint"))
    per_rule = defaultdict(lambda: dict(count=0, flags=Counter(), rooms=Counter(), examples=[], stats=defaultdict(list)))
    per_room = defaultdict(Counter)
    inst = []   # every flagged object (for annotated renders)
    total = 0
    for R in rooms:
        room, size = R["room"], R.get("size") or [0, 0]
        rb = (0, 0, size[0], size[1]) if size and size[0] > 0 else None
        for o in R["objects"]:
            total += 1
            pics = o["pics"]
            key = (o["from"], pics[0]["to"] if pics else None)
            e = per_rule[key]; e["count"] += 1; e["rooms"][room] += 1
            e["note"] = o.get("note"); e["cats"] = (o.get("cat"), pics[0].get("cat") if pics else None)
            fl = []
            cs = comps(room).get(o["path"], set())
            if cs & ANIM: fl.append("animated")
            tcat = pics[0].get("cat") if pics else None
            if ("DamageHero" in cs or hazard_cat(o.get("cat"))) and not hazard_cat(tcat) and not (pics and pics[0]["to"] == o["from"]): fl.append("hazard")   # the same picture (toned) keeps its look   # hurts / looks dangerous -> harmless look
            if o["m"] is None or not o["file"]:
                fl.append("no-original")
            ov = visible_px(o["file"], o["w"], o["h"], None) if o["file"] else None
            ob = world_box(o["m"], ov) if ov and o["m"] else None
            nbs, missing = [], False
            for p in pics:
                if p["m"] is None or not p["file"]: missing = True; continue
                pv = visible_px(p["file"], p["w"], p["h"], p.get("crop"))
                if pv is None: missing = True; continue
                nbs.append((p, pv, world_box(p["m"], pv)))
            if missing: fl.append("missing")
            col = o.get("color") or [1, 1, 1, 1]
            t = rtint.get(o["from"])
            # (black silhouettes turned bright by a rule tint: no longer possible - the mod keeps them black since 2026-11-30;
            #  set HH_OLD_TINT=1 to count them as the older mod did)
            if os.environ.get("HH_OLD_TINT") == "1" and sum(col[:3]) < 0.15 and t and sum(t[:3]) > 1.2: fl.append("silhouette")
            if ob and "hazard" not in fl and not hazard_cat(tcat) and not (pics and pics[0]["to"] == o["from"]):
                ctr = ((ob[0] + ob[2]) / 2, (ob[1] + ob[3]) / 2)
                if any(inside(ctr, poly) for poly in hazards(room)): fl.append("on-hazard")   # art on a thorn/spike collider
            if ob and nbs:
                nb = union([b for _, _, b in nbs])
                oa, na = area(ob), area(nb)
                ow, oh, nw, nh = ob[2] - ob[0], ob[3] - ob[1], nb[2] - nb[0], nb[3] - nb[1]
                r_area = na / max(oa, 1e-6)
                e["stats"]["area"].append(r_area)
                big = max(ow, oh) > 0.6   # ignore specks
                if big and (r_area > 3 or r_area < 0.3): fl.append("size")
                elif big and (nw / max(ow, 1e-6) > 2.2 or nw / max(ow, 1e-6) < 0.4 or nh / max(oh, 1e-6) > 2.2 or nh / max(oh, 1e-6) < 0.4): fl.append("shape")
                ocx, ocy, ncx, ncy = (ob[0] + ob[2]) / 2, (ob[1] + ob[3]) / 2, (nb[0] + nb[2]) / 2, (nb[1] + nb[3]) / 2
                d = math.hypot(ncx - ocx, ncy - ocy)
                e["stats"]["shift"].append(d)
                if d > 1.0 and d > 0.5 * max(ow, oh): fl.append("shift")
                # density: solid picture -> see-through replacement (only sizeable objects)
                od = density(o["file"], o["w"], o["h"], ov)
                ndens = sum(density(p["file"], p["w"], p["h"], pv) * area(b) for p, pv, b in nbs) / max(sum(area(b) for _, _, b in nbs), 1e-6)
                e["stats"]["dens"].append((od, ndens))
                if oa > 4 and od > 0.75 and ndens < 0.45: fl.append("holes")
                # solid colliders: covered before, bare after
                for pts in o.get("cols") or []:
                    if len(pts) < 2: continue
                    cb = (min(p[0] for p in pts), min(p[1] for p in pts), max(p[0] for p in pts), max(p[1] for p in pts))
                    ca = area(cb)
                    if ca < 0.25:   # edge collider (a line): use its length as a thin box
                        cb = (cb[0] - 0.1, cb[1] - 0.1, cb[2] + 0.1, cb[3] + 0.1); ca = area(cb)
                    before = area(inter(cb, ob)) / ca
                    after = max(area(inter(cb, b)) for _, _, b in nbs) / ca if nbs else 0
                    after = min(1, sum(area(inter(cb, b)) for _, _, b in nbs) / ca)
                    if before > 0.6 and after < 0.3: fl.append("hitbox"); break
                if rb:
                    def out(b): return max(0, rb[0] - b[0]) + max(0, b[2] - rb[2]) + max(0, rb[1] - b[1]) + max(0, b[3] - rb[3])
                    if out(nb) > 3 and out(nb) > out(ob) + 3: fl.append("outside")
                if len(nbs) > 1:
                    main = nbs[0][2]
                    rest = [b for _, _, b in nbs[1:]]
                    for i, b in enumerate(rest):
                        others = [main] + rest[:i] + rest[i + 1:]
                        if min(gap(b, x) for x in others) > 0.4: fl.append("loose"); break
            for x in fl:
                e["flags"][x] += 1; per_room[room][x] += 1
            if fl:
                inst.append(dict(room=room, path=o["path"], src=o["from"], dst=pics[0]["to"] if pics else None, flags=fl,
                                 orig=[round(v, 2) for v in ob] if ob else None,
                                 new=[round(v, 2) for v in union([b for _, _, b in nbs])] if nbs else None))
            if fl and len(e["examples"]) < 6:
                e["examples"].append(dict(room=room, path=o["path"], flags=fl,
                                          orig=[round(v, 2) for v in ob] if ob else None,
                                          new=[round(v, 2) for v in union([b for _, _, b in nbs])] if nbs else None))
    rules = []
    for (src, dst), e in per_rule.items():
        if not e["flags"]: continue
        a = e["stats"]["area"]
        rules.append(dict(src=src, dst=dst, row=e.get("note"), cats=e["cats"], count=e["count"], flags=dict(e["flags"]),
                          rooms=dict(e["rooms"].most_common(6)), area_ratio=round(float(np.median(a)), 2) if a else None,
                          shift=round(float(np.median(e["stats"]["shift"])), 2) if e["stats"]["shift"] else None,
                          examples=e["examples"]))
    weight = {"silhouette": 4, "hazard": 6, "on-hazard": 2, "animated": 1, "missing": 5, "hitbox": 4, "holes": 3, "outside": 3, "size": 2, "shift": 2, "loose": 2, "shape": 1, "no-original": 0}
    rules.sort(key=lambda r: -sum(weight.get(f, 1) * c for f, c in r["flags"].items()))
    flags_all[k] = dict(objects=total, rules=rules, rooms={r: dict(c) for r, c in per_room.items()}, flagged=inst)

# mapping-level checks
sm = json.load(open(os.path.join(FIX, "style-map.json"), encoding="utf-8"))
mapping = {}
for k, n in STY.items():
    seen = defaultdict(list)
    for row in sm["rows"]:
        if n not in row["cells"]: continue
        for st, c in row["cells"].items():
            if st != n: seen[(st, c["key"])].append(row["name"])
    dup = {f"{st}:{key}": rows for (st, key), rows in seen.items() if len(rows) > 1}
    mapping[k] = dict(sourceInSeveralRows=dup)
flags_all["mapping"] = mapping

os.makedirs(OUT, exist_ok=True)
json.dump(flags_all, open(os.path.join(OUT, "reskin-geometry.json"), "w", encoding="utf-8"), indent=1)

DESC = {"silhouette": "a black silhouette (renderer colour 0,0,0; often foreground) shown bright because the rule sets its own tint", "on-hazard": "art centred on a thorn/spike/acid collider replaced by harmless-looking art (check: may hide the danger)", "hazard": "it hurts (DamageHero) or is a spike/thorn picture, but the replacement isn't a spike/thorn picture", "animated": "has an animation component that may put its own picture back (check in game)", "size": "visible area x3+ or under 0.3x", "shape": "width or height x2.2+ / under 0.4x", "shift": "moved by over half its size (>1 unit)",
        "holes": "solid picture -> see-through one", "hitbox": "solid collider no longer covered", "outside": "reaches 3+ units outside the room",
        "loose": "joined part not touching the rest", "missing": "replacement picture can't be placed"}
L = ["# Reskin geometry check", "",
     "Every replaced object in every reskinned room, measured on the visible part of each picture (made by `tools/reskin-geometry.py`).",
     "Flags: " + "; ".join(f"**{k}** = {v}" for k, v in DESC.items()), ""]
for k, n in STY.items():
    if k not in flags_all: continue
    F = flags_all[k]
    tot = Counter()
    for r in F["rules"]:
        tot.update(r["flags"])
    L += [f"## -> {n}", "", f"{F['objects']} replaced objects; {len(F['rules'])} rules with at least one flag. Flagged objects: " +
          ", ".join(f"{f} {c}" for f, c in tot.most_common()), "",
          "| source -> target (row) | objects | flags | median area ratio | rooms |", "|---|---|---|---|---|"]
    for r in F["rules"][:60]:
        L.append(f"| `{r['src']}` -> `{r['dst']}` ({r['row']}) | {r['count']} | {', '.join(f'{f} {c}' for f, c in r['flags'].items())} | {r['area_ratio']} | {', '.join(list(r['rooms'])[:4])} |")
    L += ["", "Rooms with the most flagged objects:", ""]
    for room, c in sorted(F["rooms"].items(), key=lambda kv: -sum(kv[1].values()))[:20]:
        L.append(f"- {room}: " + ", ".join(f"{f} {x}" for f, x in sorted(c.items(), key=lambda kv: -kv[1])))
    dup = flags_all["mapping"][k]["sourceInSeveralRows"]
    L += ["", f"Sources in several rows that have a {n} picture (only the first row is used): {len(dup)}", ""]
    for s, rows in list(dup.items())[:20]:
        L.append(f"- `{s}`: {', '.join(rows)}")
    L.append("")
open(os.path.join(OUT, "reskin-geometry.md"), "w", encoding="utf-8").write("\n".join(L))
print(json.dumps({k: {"objects": v["objects"], "flaggedRules": len(v["rules"])} for k, v in flags_all.items() if k in STY}))

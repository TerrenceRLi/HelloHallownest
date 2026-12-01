"""Before/after pictures of a reskinned room with the flagged objects of tools/reskin-geometry.py outlined.

Windows Python (Pillow):
    python.exe -I reskin-annotate.py EXE FIXTURE_DIR GEOMETRY_JSON OUT_DIR STYLE ROOM [ROOM...]
STYLE = CR | GP | FC. FIXTURE_DIR is the reskin-audit run dir (fx_orig, fx_CR, ...). Writes OUT_DIR/STYLE_ROOM.png:
top = original (red = where a flagged object's picture was), bottom = reskinned (yellow = its replacement),
each box numbered; the legend lists number, flags and source -> target.
"""
import json, os, subprocess, sys
from PIL import Image, ImageDraw, ImageFont

EXE, FIX, GEO, OUT, K = sys.argv[1:6]
ROOMS = sys.argv[6:]
W, H = 2000, 1100
geo = json.load(open(GEO, encoding="utf-8"))[K]
sizes = {}
for r in json.load(open(os.path.join(FIX, "fx_" + K, "geom.json"), encoding="utf-8-sig")):
    sizes[r["room"]] = r.get("size")
os.makedirs(OUT, exist_ok=True)
try: font = ImageFont.truetype("arial.ttf", 15); small = ImageFont.truetype("arial.ttf", 13)
except Exception: font = small = ImageFont.load_default()

def snap(fx, room, path, cx, cy, z):
    # the audit's own renders (reskin-audit.sh --render: FitRoom = this same view) when they exist
    done = os.path.join(FIX, "orig" if fx == "fx_orig" else fx[3:], room + ".png")
    if os.path.exists(done): return Image.open(done).convert("RGB")
    if not os.path.exists(path):
        subprocess.run([EXE, "--snapshot", room, path, "--size", str(W), str(H), "--view", f"{cx}", f"{cy}", f"{z}",
                        "--edits", os.path.join(FIX, fx, "editor-edits.json")], timeout=300, stdin=subprocess.DEVNULL)
    return Image.open(path).convert("RGB")

for room in ROOMS:
    size = sizes.get(room) or [100, 50]
    cx, cy = size[0] / 2, size[1] / 2
    z = min(W / (size[0] + 6), H / (size[1] + 6))
    tmp = os.path.join(OUT, "raw"); os.makedirs(tmp, exist_ok=True)
    a = snap("fx_orig", room, os.path.join(tmp, f"orig_{room}.png"), cx, cy, z)
    b = snap("fx_" + K, room, os.path.join(tmp, f"{K}_{room}.png"), cx, cy, z)
    P = lambda x, y: (W / 2 + (x - cx) * z, H / 2 - (y - cy) * z)
    items = [i for i in geo["flagged"] if i["room"] == room and set(i["flags"]) - {"animated"}]   # animation-only flags: listed in the report, not drawn
    da, db = ImageDraw.Draw(a), ImageDraw.Draw(b)
    # one number per rule (source -> target), so a room with many copies stays readable
    rules = {}
    for i in items:
        k2 = (i["src"], i["dst"])
        r = rules.setdefault(k2, dict(n=len(rules) + 1, count=0, flags=set()))
        r["count"] += 1; r["flags"].update(i["flags"])
        for d, box, col in ((da, i["orig"], (255, 60, 60)), (db, i["new"], (255, 220, 40))):
            if not box: continue
            x0, y1 = P(box[0], box[1]); x1, y0 = P(box[2], box[3])
            d.rectangle([x0, y0, x1, y1], outline=col, width=2)
            d.text((x0 + 2, y0 + 1), str(r["n"]), fill=col, font=small)
    legend = [f"{r['n']}. {src} -> {dst}  x{r['count']}  [{', '.join(sorted(r['flags']))}]" for (src, dst), r in rules.items()]
    cols = 2
    rows = (len(legend) + cols - 1) // cols
    leg = Image.new("RGB", (W, 30 + 18 * rows), (20, 20, 28))
    dl = ImageDraw.Draw(leg)
    dl.text((8, 6), f"{room} -> {K}: {len(items)} flagged objects (red = original, yellow = replacement)", fill=(255, 255, 255), font=font)
    for j, t in enumerate(legend):
        dl.text((8 + (j // rows) * (W // cols), 28 + (j % rows) * 18), t[:100], fill=(220, 220, 230), font=small)
    out = Image.new("RGB", (W, 2 * H + leg.height), (0, 0, 0))
    out.paste(a, (0, 0)); out.paste(b, (0, H)); out.paste(leg, (0, 2 * H))
    out.save(os.path.join(OUT, f"{K}_{room}.png"))
    print(room, len(items))

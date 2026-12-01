"""Whole-room comparison of reskin renders (tools/reskin-audit.sh --render): what each room loses or gains.

Windows Python (Pillow + numpy):
    python.exe -I reskin-roomdiff.py RUN_DIR OUT_DIR
RUN_DIR has orig/ROOM.png and CR/ GP/ FC/ ROOM.png (same view). Per room and direction, inside the room's art:
  lost    - share of the original's visible art (luminance > 0.10) that turned near-black (< 0.035): walls/floors gone dark
  new     - share of near-black pixels of the original that now show art (> 0.10): art in empty space / over openings
  light   - mean brightness after / before
Writes OUT_DIR/reskin-roomdiff.json + .md (worst rooms first) and a contact sheet of the worst 12 per direction.
"""
import json, os, sys
import numpy as np
from PIL import Image

RUN, OUT = sys.argv[1], sys.argv[2]
os.makedirs(OUT, exist_ok=True)

def lum(p):
    a = np.asarray(Image.open(p).convert("RGB")).astype(np.float32) / 255
    return a @ np.array([0.299, 0.587, 0.114], dtype=np.float32)

res = {}
for k in ("CR", "GP", "FC"):
    d = os.path.join(RUN, k)
    if not os.path.isdir(d): continue
    rows = []
    for f in sorted(os.listdir(d)):
        o = os.path.join(RUN, "orig", f)
        if not f.endswith(".png") or not os.path.exists(o): continue
        a, b = lum(o), lum(os.path.join(d, f))
        if a.shape != b.shape: continue
        art = a > 0.10
        dark = a < 0.035
        lost = float((art & (b < 0.035)).sum()) / max(1, art.sum())
        new = float((dark & (b > 0.10)).sum()) / max(1, dark.sum())
        light = float(b.mean()) / max(1e-6, float(a.mean()))
        rows.append(dict(room=f[:-4], lost=round(lost, 3), new=round(new, 3), light=round(light, 2)))
    rows.sort(key=lambda r: -(r["lost"] + r["new"] + abs(1 - r["light"]) / 2))
    res[k] = rows
json.dump(res, open(os.path.join(OUT, "reskin-roomdiff.json"), "w"), indent=1)

names = {"CR": "Crossroads", "GP": "Greenpath", "FC": "Fog Canyon"}
L = ["# Reskin room comparison", "", "Per room: **lost** = share of the original's visible art that went near-black; **new** = share of the "
     "original's near-black area that now shows art; **light** = brightness after / before. Worst first.", ""]
for k, rows in res.items():
    L += [f"## -> {names[k]} ({len(rows)} rooms)", "", "| room | lost | new | light |", "|---|---|---|---|"]
    L += [f"| {r['room']} | {r['lost']:.0%} | {r['new']:.0%} | {r['light']} |" for r in rows]
    L.append("")
    # contact sheet: worst 12, original | reskinned
    worst = rows[:12]
    if worst:
        tw, th = 640, 352
        sheet = Image.new("RGB", (2 * tw, th * len(worst)), (0, 0, 0))
        for i, r in enumerate(worst):
            for j, p in enumerate((os.path.join(RUN, "orig", r["room"] + ".png"), os.path.join(RUN, k, r["room"] + ".png"))):
                sheet.paste(Image.open(p).convert("RGB").resize((tw, th)), (j * tw, i * th))
        sheet.save(os.path.join(OUT, f"worst_{k}.png"))
open(os.path.join(OUT, "reskin-roomdiff.md"), "w", encoding="utf-8").write("\n".join(L))
print({k: len(v) for k, v in res.items()})

# sheet.py STYLE NAMES OUTDIR TAG  (Windows Python with Pillow)
# For each name: original sprite (export/sprites) | generated-v2/STYLE drawing, same scale, with IoU and a recolour score
# (luminance correlation of the two on their shared alpha; >= 0.6 = probably a recolour). Writes TAG-N.png sheets and TAG-score.json.
import sys, os, json
from PIL import Image, ImageDraw, ImageOps
import numpy as np
EXP = os.path.join(os.environ['USERPROFILE'], 'AppData', 'LocalLow', 'Team Cherry', 'Hollow Knight', 'HelloHallownest_export', 'sprites')
REPO = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')
style, names, outdir, tag = sys.argv[1], [n for n in sys.argv[2].split(',') if n], sys.argv[3], sys.argv[4]
GEN = os.path.join(REPO, 'editor', 'assets', 'generated-v2', style)
W, H = 760, 200; tiles, scores = [], {}
for n in names:
    try: a = Image.open(os.path.join(EXP, n + '.png')).convert('RGBA'); b = Image.open(os.path.join(GEN, n + '.png')).convert('RGBA')
    except Exception as e: print('skip', n, e); continue
    size_ok = a.size == b.size
    bb = b.resize(a.size)
    A, B = np.asarray(a, float), np.asarray(bb, float)
    ma, mb = A[..., 3] > 32, B[..., 3] > 32
    iou = (ma & mb).sum() / max(1, (ma | mb).sum())
    both = ma & mb
    la = (A[..., :3] @ [.299, .587, .114])[both]; lb = (B[..., :3] @ [.299, .587, .114])[both]
    corr = float(np.corrcoef(la, lb)[0, 1]) if both.sum() > 50 and la.std() > 1 and lb.std() > 1 else 0.0
    scores[n] = {"score": round(corr, 3), "iou": round(float(iou), 2), "size_ok": size_ok}
    t = Image.new('RGBA', (W, H), (150, 150, 165, 255)); s = min((W // 2 - 20) / a.width, (H - 24) / a.height)
    for i, im in enumerate((a, bb)):
        r = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s)))); t.alpha_composite(r, (i * (W // 2) + 4, 20))
    ImageDraw.Draw(t).text((4, 3), f"{n}  IoU {iou:.2f}  recolour {corr:.2f}  {'same size' if size_ok else 'SIZE DIFFERS'}", fill=(0, 0, 0, 255))
    tiles.append(t)
json.dump(scores, open(os.path.join(outdir, tag + '-score.json'), 'w'), indent=1)
per = 12
for k in range(0, len(tiles), per):
    part = tiles[k:k + per]; o = Image.new('RGB', (W, H * len(part)))
    for i, t in enumerate(part): o.paste(t.convert('RGB'), (0, i * H))
    o.save(os.path.join(outdir, f'{tag}-{k // per}.png'))
flag = {k: v for k, v in scores.items() if v['score'] >= 0.6 or not v['size_ok']}
print(len(scores), 'measured;', (len(tiles) + per - 1) // per, 'sheets; flagged:', flag)

# catsheet.py LISTFILE OUTDIR TAG [PER]  (Windows Python): numbered contact sheets of export sprites for categorizing by eye
import sys, os, json
from PIL import Image, ImageDraw
E = os.path.join(os.environ['USERPROFILE'], 'AppData', 'LocalLow', 'Team Cherry', 'Hollow Knight', 'HelloHallownest_export', 'sprites')
names = [n for n in open(sys.argv[1], encoding='utf-8').read().split('\n') if n]
out, tag = sys.argv[2], sys.argv[3]; per = int(sys.argv[4]) if len(sys.argv) > 4 else 48
C, T = 8, 170
for k in range(0, len(names), per):
    part = names[k:k + per]; rows = (len(part) + C - 1) // C
    o = Image.new('RGB', (C * T, rows * T), (150, 150, 165)); d = ImageDraw.Draw(o)
    for i, n in enumerate(part):
        x, y = (i % C) * T, (i // C) * T
        try:
            im = Image.open(os.path.join(E, n + '.png')).convert('RGBA'); s = min((T - 8) / im.width, (T - 24) / im.height)
            r = im.resize((max(1, int(im.width * s)), max(1, int(im.height * s)))); o.paste(r, (x + 4, y + 20), r)
        except Exception: pass
        d.rectangle([x, y, x + T - 1, y + T - 1], outline=(90, 90, 105)); d.text((x + 3, y + 3), f"{k + i} {n[:22]}", fill=(0, 0, 0))
    o.save(os.path.join(out, f'{tag}-{k // per:02d}.png'))
json.dump(names, open(os.path.join(out, tag + '-names.json'), 'w'))
print((len(names) + per - 1) // per, 'sheets')

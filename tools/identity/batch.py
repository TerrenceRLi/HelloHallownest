# Identity-study batches and evidence sheets (Windows Python with Pillow: py.exe tools/identity/batch.py ...).
#   py.exe tools/identity/batch.py plan STYLE [N=40]   -> identity/batches/<Style>-NN.txt (sprites mostly used in STYLE,
#        ordered by parent object then name so sets/variants sit together; already planned sprites are skipped)
#   py.exe tools/identity/batch.py sheets BATCH        -> identity/data/sheets/<BATCH>-k.png (10 tiles a sheet):
#        tile = number + name + facts | the sprite itself | up to 2 crops of rooms where it is used (red box = it)
# Room crops come from identity/data/rooms/<Room>.png (tools/identity/render-rooms.sh: the editor's render, no blur or
# lighting - check the real look in identity/shots/ when it matters).
import sys, os, json, re, collections
from PIL import Image, ImageDraw, ImageFont
EXP = os.path.join(os.environ['USERPROFILE'], 'AppData', 'LocalLow', 'Team Cherry', 'Hollow Knight', 'HelloHallownest_export')
REPO = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
ID = os.path.join(REPO, 'identity'); DATA = os.path.join(ID, 'data')
ctx = json.load(open(os.path.join(DATA, 'sprite-context.json'), encoding='utf-8'))
rooms = json.load(open(os.path.join(DATA, 'rooms.json'), encoding='utf-8'))
try: font = ImageFont.truetype('arial.ttf', 15); small = ImageFont.truetype('arial.ttf', 13)
except Exception: font = small = ImageFont.load_default()

def name_of(line):   # sprite names can contain spaces; the animation note follows two spaces
    return re.sub(r'\s+\(animation: \d+ frames\)$', '', line.rstrip('\n'))

def plan(style, n=40):
    bd = os.path.join(ID, 'batches'); os.makedirs(bd, exist_ok=True)
    done = set()
    for f in os.listdir(bd):
        if f.endswith('.txt'): done |= {name_of(l) for l in open(os.path.join(bd, f), encoding='utf-8') if l.strip() and not l.startswith('#')}
    names = [k for k, v in ctx.items() if v['styles'] and max(v['styles'], key=v['styles'].get) == style and k not in done
             and v['uses'] > v['hiddenUses']]
    def parent(k):
        ps = [p for p in ctx[k]['parents'] if p not in ('_Scenery', '_Props', '_Transition Gates', '_Managers') and p != k]
        return ps[0].lower() if ps else '~'
    # animation frames (name0000, name0001...) are one object: keep the first frame, note the count
    frames = collections.defaultdict(list)
    for k in names:
        m = re.match(r'^(.*?)(\d{4})$', k)
        frames[m.group(1) if m else k].append(k)
    names = [sorted(v)[0] for v in frames.values()]
    nfr = {sorted(v)[0]: len(v) for v in frames.values()}
    names.sort(key=lambda k: (parent(k), re.sub(r'\d+', '', k.lower()), k.lower()))
    slug = re.sub(r'[^A-Za-z]+', '', style)
    start = 1 + sum(1 for f in os.listdir(bd) if f.startswith(slug + '-'))
    for i in range(0, len(names), n):
        p = os.path.join(bd, f'{slug}-{start + i // n:02d}.txt')
        with open(p, 'w', encoding='utf-8') as f:
            f.write(f'# {style}: {len(names[i:i+n])} sprites (planned by tools/identity/batch.py)\n')
            for k in names[i:i + n]: f.write(k + (f'  (animation: {nfr[k]} frames)' if nfr[k] > 1 else '') + '\n')
    print(len(names), 'sprites ->', (len(names) + n - 1) // n, 'batches from', slug, start)

ppu = {}
def room_img(room):
    if not ppu and os.path.exists(os.path.join(DATA, 'rooms', 'ppu.txt')):
        for l in open(os.path.join(DATA, 'rooms', 'ppu.txt')): a = l.split(); ppu[a[0]] = float(a[1])
    p = os.path.join(DATA, 'rooms', room + '.png')
    return (Image.open(p).convert('RGB'), ppu.get(room, 24)) if os.path.exists(p) else (None, 0)

def crop(room, rc, W, H):
    im, P = room_img(room)
    if im is None: return None
    hh = rooms[room]['size'][1]
    x0, y0, x1, y1 = rc[0] * P, (hh - rc[3]) * P, rc[2] * P, (hh - rc[1]) * P
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    span = max((x1 - x0) * 2.2, (y1 - y0) * 2.2 * W / H, 12 * P)   # show surroundings (at least 12 units wide)
    sw, sh = span, span * H / W
    box = (int(cx - sw / 2), int(cy - sh / 2), int(cx + sw / 2), int(cy + sh / 2))
    c = Image.new('RGB', (box[2] - box[0], box[3] - box[1]), (0, 0, 0)); c.paste(im.crop(box), (0, 0))
    d = ImageDraw.Draw(c); d.rectangle((x0 - box[0], y0 - box[1], x1 - box[0], y1 - box[1]), outline=(255, 40, 40), width=max(2, int(sw / W * 2)))
    c = c.resize((W, H)); ImageDraw.Draw(c).text((4, H - 18), room, fill=(255, 230, 80), font=small)
    return c

def facts(k):
    v = ctx[k]
    t = [f"{v['uses']} uses / {v['nRooms']} rooms", v['depth'], f"size {v['size'][0]}x{v['size'][1]}" if v['size'] else '']
    if v['solid']: t.append('SOLID')
    if v['trigger']: t.append('trigger')
    tags = [x for x in v['tags'] if x not in ('scenery', 'background', 'foreground')]
    if tags: t.append(','.join(tags))
    ps = [p for p in v['parents'] if p not in ('_Scenery', '_Props')][:3]
    return t, 'in: ' + ', '.join(ps), 'styles: ' + ', '.join(f'{s} {c}' for s, c in list(v['styles'].items())[:3])

def sheets(batch):
    names = [name_of(l) for l in open(os.path.join(ID, 'batches', batch + '.txt'), encoding='utf-8') if l.strip() and not l.startswith('#')]
    od = os.path.join(DATA, 'sheets'); os.makedirs(od, exist_ok=True)
    TW, TH, PER = 1240, 240, 10
    for s in range(0, len(names), PER):
        sh = Image.new('RGB', (TW, TH * len(names[s:s + PER])), (40, 40, 48)); d = ImageDraw.Draw(sh)
        for j, k in enumerate(names[s:s + PER]):
            y = j * TH; n = s + j + 1
            d.rectangle((0, y, TW, y + TH - 2), fill=(28, 28, 34))
            d.text((6, y + 4), f'{n}. {k}', fill=(255, 255, 255), font=font)
            t, ps, st = facts(k)
            d.text((6, y + 24), ' | '.join(x for x in t if x), fill=(200, 200, 200), font=small)
            d.text((6, y + 42), ps[:60], fill=(170, 200, 255), font=small); d.text((6, y + 58), st[:60], fill=(170, 255, 190), font=small)
            try:
                sp = Image.open(os.path.join(EXP, 'sprites', k + '.png')).convert('RGBA'); sp.thumbnail((220, 150))
                bg = Image.new('RGBA', (220, 150), (90, 90, 100, 255))
                for cx in range(0, 220, 10):
                    for cy in range(0, 150, 10):
                        if (cx + cy) // 10 % 2: ImageDraw.Draw(bg).rectangle((cx, cy, cx + 9, cy + 9), fill=(110, 110, 120, 255))
                bg.alpha_composite(sp, ((220 - sp.width) // 2, (150 - sp.height) // 2)); sh.paste(bg.convert('RGB'), (6, y + 80))
            except Exception: d.text((6, y + 120), '(no sprite png)', fill=(255, 120, 120), font=small)
            seen = []
            for room, rc in ctx[k].get('examples', []):
                if room in seen: continue
                c = crop(room, rc, 380, TH - 8)
                if c: sh.paste(c, (240 + 400 * len(seen), y + 4)); seen.append(room)
                if len(seen) == 2: break
        p = os.path.join(od, f'{batch}-{s // PER + 1}.png'); sh.save(p); print(p)

if sys.argv[1] == 'plan': plan(sys.argv[2], int(sys.argv[3]) if len(sys.argv) > 3 else 40)
elif sys.argv[1] == 'sheets': sheets(sys.argv[2])

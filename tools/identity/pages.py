# py.exe tools/identity/pages.py : identity/data/categories.html + mappings.html (local, git-ignored), with sprite thumbnails
import os, re, csv, glob, json, html, collections
from PIL import Image
R = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
ID = os.path.join(R, 'identity'); OUT = os.path.join(ID, 'data'); TH = os.path.join(OUT, 'thumbs')
SP = r'C:\Users\ma\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_export\sprites'
IMP = os.path.join(R, 'editor', 'assets')
def thumb(name, size=96):
    fn = re.sub(r'[^A-Za-z0-9_.-]', '_', name) + '.png'; dst = os.path.join(TH, fn)
    if os.path.exists(dst): return 'thumbs/' + fn
    src = os.path.join(IMP, name + '.png') if name.startswith('imported/') else os.path.join(SP, name + '.png')
    if not os.path.exists(src): return None
    try:
        im = Image.open(src).convert('RGBA'); im.thumbnail((size, size)); im.save(dst); return 'thumbs/' + fn
    except Exception: return None
CSS = '''<style>body{background:#15161a;color:#ddd;font:14px/1.45 system-ui;margin:24px;max-width:1500px}
h1{font-weight:600}h2{border-bottom:1px solid #444;padding-top:16px}h3{margin:18px 0 4px}a{color:#8bd}
.d{color:#bbb;max-width:1100px}.s{color:#888;font-size:12px}.g{display:flex;flex-wrap:wrap;gap:6px;margin:6px 0 12px}
.t{width:104px;font-size:10px;color:#999;text-align:center;overflow:hidden}.t img,.ci,.noimg{background:repeating-conic-gradient(#8a8d96 0 25%,#9a9da6 0 50%) 0/12px 12px;border:1px solid #444}.noimg{width:96px;height:96px;display:flex;align-items:center;justify-content:center;color:#333;font-size:11px}
.t img{width:96px;height:96px;object-fit:contain}.ci{height:40px;vertical-align:middle;margin:0 3px;max-width:120px;object-fit:contain}
.rec{background:#1c1d22;border:1px solid #2e2f36;border-radius:6px;padding:4px 16px 10px;margin:12px 0}code{color:#e9c46a}
details summary{cursor:pointer;color:#8bd}.bar{background:#333;height:10px;border-radius:5px;width:400px;display:inline-block;vertical-align:middle}
.bar i{display:block;height:10px;border-radius:5px;background:#5a9}</style>'''
EDIT_CSS = """<style>#side{position:fixed;left:0;top:0;bottom:0;width:250px;overflow:auto;background:#1b1c21;border-right:1px solid #333;padding:10px;font-size:12px}
main{margin-left:270px}.dz{padding:2px 4px;border-radius:4px}.dz.over,.g.over{background:#2c4a3a;outline:1px dashed #5a9}
.t{cursor:grab}.t.sug{outline:2px dashed #6ab0ff}.ar{color:#d9a066;font-size:10px}.lb{display:inline-block;background:#3a5f8a;color:#fff;border-radius:8px;padding:0 5px;font-size:10px;cursor:pointer;margin-top:2px}.t.hl{outline:3px solid #6ab0ff;background:#1e2a38}.pr{font-size:11px;margin:3px 0}.t.sug::after{content:attr(data-sug);display:block;color:#6ab0ff;font-size:10px}.t.sel{outline:2px solid #e9c46a;background:#2b2a20}.t.moved{outline:2px solid #5a9}#msg{margin-top:8px;color:#9c9}
#warn{background:#5a2a2a;padding:8px;border-radius:6px;display:none}</style>"""
EDIT_JS = """<script>
const live = location.protocol.startsWith('http');
if (!live) {   // opened as a file: jump to the editor server if it runs, else say how to start it
  fetch('http://127.0.0.1:8765/categories.html', {mode: 'no-cors'}).then(() => location.replace('http://127.0.0.1:8765/categories.html' + location.hash))
    .catch(() => { const w = '<div id=warn style=display:block>Opened as a file, so moves cannot be saved. Start the editor: double-click tools/identity/category-editor.cmd</div>';
      document.body.insertAdjacentHTML('afterbegin', w); document.getElementById('side').insertAdjacentHTML('afterbegin', w); });
}
let drag = [];
document.addEventListener('click', e => { const t = e.target.closest('.t'); if (t && !e.ctrlKey) {} if (t) { t.classList.toggle('sel'); e.preventDefault(); } });
document.addEventListener('dragstart', e => { const t = e.target.closest('.t'); if (!t) return;
  if (!t.classList.contains('sel')) { document.querySelectorAll('.t.sel').forEach(x=>x.classList.remove('sel')); t.classList.add('sel'); }
  drag = [...document.querySelectorAll('.t.sel')]; e.dataTransfer.setData('text/plain', drag.map(x=>x.dataset.s).join('\\n')); });
function zone(e){ return e.target.closest('.dz, .g'); }
document.addEventListener('dragover', e => { const z = zone(e); if (z) { e.preventDefault(); z.classList.add('over'); } });
document.addEventListener('dragleave', e => { const z = zone(e); if (z) z.classList.remove('over'); });
function recount(){ const n = {}; document.querySelectorAll('.g').forEach(g => n[g.dataset.c] = (n[g.dataset.c]||0) + g.querySelectorAll('.t').length);
  for (const [c,k] of Object.entries(n)) { document.querySelectorAll(`[data-n="${CSS.escape(c)}"]`).forEach(x=>x.textContent=`(${k} sprites)`); document.querySelectorAll(`[data-n2="${CSS.escape(c)}"]`).forEach(x=>x.textContent=k); } }
async function post(url, body){ const r = await fetch(url, {method:'POST', headers:{'Content-Type':'application/json'}, body:JSON.stringify(body)}); return r.json(); }
document.addEventListener('drop', async e => { const z = zone(e); if (!z) return; e.preventDefault(); z.classList.remove('over');
  const to = z.dataset.c, items = drag.filter(t => t.closest('.g').dataset.c !== to); if (!items.length) return;
  if (!live) { document.getElementById('msg').textContent = 'not saved: open the page through the editor server'; return; }
  const res = await post('/move', {sprites: items.map(t=>t.dataset.s), to});
  if (!res.ok) { document.getElementById('msg').textContent = 'error: ' + res.error; return; }
  const g = document.querySelector(`.g[data-c="${CSS.escape(to)}"]`); items.forEach(t => { t.classList.remove('sel'); t.classList.add('moved'); g.prepend(t); });
  recount(); badge(); document.getElementById('msg').textContent = `moved ${items.length} -> ${to.split(' > ').pop()} (saved)`; });
const bri = document.getElementById('bri'); const setB = () => document.querySelectorAll('.t img').forEach(i => i.style.filter = `brightness(${bri.value})`);
bri.oninput = setB; setB(); new MutationObserver(setB).observe(document.querySelector('main'), {childList: true, subtree: true});
let LINKS = [];
function badge(){ document.querySelectorAll('.lb').forEach(b=>b.remove()); const by = {};
  LINKS.forEach(L => L.members.forEach(m => by[m] = L));
  document.querySelectorAll('.t').forEach(t => { const L = by[t.dataset.s]; if (!L) return;
    const b = document.createElement('div'); b.className = 'lb'; b.textContent = 'link ' + L.id + ': ' + L.kind; b.title = L.members.join(', ');
    b.onclick = e => { e.stopPropagation(); document.querySelectorAll('.t.sel').forEach(x=>x.classList.remove('sel'));
      L.members.forEach(m => document.querySelectorAll(`.t[data-s="${CSS.escape(m)}"]`).forEach(x=>x.classList.add('sel'))); document.getElementById('msg').textContent = 'link ' + L.id + ' selected: ' + L.members.join(', '); };
    t.appendChild(b);
    t.onmouseenter = () => L.members.forEach(m => document.querySelectorAll(`.t[data-s="${CSS.escape(m)}"]`).forEach(x=>x.classList.add('hl')));
    t.onmouseleave = () => document.querySelectorAll('.t.hl').forEach(x=>x.classList.remove('hl')); });
  const linked = new Set(Object.keys(by));
  document.getElementById('pairs').innerHTML = PAIRS.filter(p => !(linked.has(p[1]) && linked.has(p[2]))).map((p,i) =>
    `<div class=pr>${p[1]} + ${p[2]} <select data-i=${i}>${['intact + broken','states of one object','mirror pair','parts of one object','building + door'].map(k=>`<option ${k==p[0]?'selected':''}>${k}</option>`).join('')}</select> <button data-i=${i}>Link</button></div>`).join('') || '<div class=s>all linked</div>';
  document.querySelectorAll('#pairs button').forEach(b => b.onclick = async () => { const p = PAIRS[b.dataset.i];
    const k = document.querySelector(`#pairs select[data-i="${b.dataset.i}"]`).value; await doLink([p[1], p[2]], k); }); }
async function doLink(members, kind){ if (!live) return; const r = await post('/link', {members, kind});
  document.getElementById('msg').textContent = r.ok ? `linked ${members.length} as ${kind} (saved)` : 'error: ' + r.error; if (r.ok) { LINKS = r.links; badge(); } }
document.getElementById('link').onclick = () => doLink([...new Set([...document.querySelectorAll('.t.sel')].map(t=>t.dataset.s))], document.getElementById('lkind').value);
document.getElementById('unlink').onclick = async () => { if (!live) return; const members = [...document.querySelectorAll('.t.sel')].map(t=>t.dataset.s);
  const r = await post('/unlink', {members}); if (r.ok) { LINKS = r.links; badge(); document.getElementById('msg').textContent = 'unlinked ' + members.length; } };
if (live) fetch('/links').then(r=>r.json()).then(d => { LINKS = d.links || []; badge(); }); else badge();
document.getElementById('undo').onclick = async () => { if (!live) return; const r = await post('/undo', {});
  document.getElementById('msg').textContent = r.ok ? `undone: ${r.sprites.length} back to their categories (reload to see)` : 'nothing to undo'; };
</script>"""
# ---------- categories ----------
cat = {}
for f in glob.glob(os.path.join(ID, 'catalog', '*.tsv')):
    if re.search(r'\.[A-Za-z]+\.tsv$', f): continue
    for r in csv.DictReader(open(f, encoding='utf-8'), delimiter='\t'): cat[r['sprite'].strip()] = r
by = collections.defaultdict(list)
for s, r in cat.items(): by[r['category']].append(s)
SUG = {}
sp = os.path.join(OUT, 'entrance-suggestions.json')
if os.path.exists(sp):
    j = json.load(open(sp, encoding='utf-8'))
    for k in j['entrance']: SUG[k] = 'Entrances?'
    for k in j['background']: SUG[k] = 'Entrance backgrounds?'
bp = os.path.join(OUT, 'backdrop-suggestions.json')
if os.path.exists(bp):
    for lab, ks in json.load(open(bp, encoding='utf-8')).items():
        for k in ks: SUG[k] = lab if lab.startswith(('Interior foreground', 'Built ceilings', 'Building doors')) else SUG.get(k, lab)
tx = open(os.path.join(ID, 'taxonomy.md'), encoding='utf-8').read()
nodes = re.findall(r'^### (.+?)\n(.*?)(?=^### |\Z)', tx, re.M | re.S)
o = ['<!DOCTYPE html><meta charset=utf-8><title>Object categories</title>', CSS,
     f'<h1>Object categories (taxonomy v1 + D-threads)</h1><p class=d>{len(nodes)} categories; {len(cat)} judged sprites from Crossroads, Fog Canyon and Greenpath. Each category: its definition from taxonomy.md, how many judged sprites use it, and examples (hover for the agreed identity). Leaves with many sprites show 24; open "all" for the rest.</p>']
top = None
for name, body in nodes:
    t = name.split(' > ')[0]
    if t != top: o.append(f'<h2>{html.escape(t)}</h2>'); top = t
    ss = sorted(by.get(name, []))
    desc = ' '.join(html.escape(l) for l in body.strip().splitlines() if l.strip())
    desc = re.sub(r'`([^`]+)`', r'<code>\1</code>', desc)
    o.append(f'<h3 id="{html.escape(name)}">{html.escape(name)} <span class=s data-n="{html.escape(name)}">({len(ss)} sprites)</span></h3><div class=d>{desc}</div>')
    def tile(s):
        p = thumb(s); r = cat[s]
        sug = SUG.get(s) if not r['category'].startswith(('Architecture > Openings > Entrance', 'Terrain > Backdrops', 'Terrain > Frames', 'Terrain > Ceilings > Built ceilings', 'Architecture > Openings > Building doors')) else None
        cls = 't sug' if sug else 't'; sg = sug or ''
        return f'<div class="{cls}" draggable=true data-s="{html.escape(s)}" data-sug="{sg}" title="{html.escape(r["identity"])} | {html.escape(r["function"])} | {html.escape(r["area"])}">' + (f'<img src="{p}" loading=lazy>' if p else '<div class=noimg>no picture</div>') + f'<br>{html.escape(s[:30])}' + (f'<br><span class=ar>{html.escape(r["area"])}</span>' if r['area'] not in ('Forgotten Crossroads', "King's Pass", 'shared', 'wild Greenpath', 'wild Fog Canyon') else '') + '</div>'
    o.append(f'<div class=g data-c="{html.escape(name)}">' + ''.join(tile(s) for s in ss) + '</div>')
side = ['<nav id=side><b>Drop on a category</b><div class=s>click sprites to select several; drag one of them here or onto a category section</div>']
for name, body in nodes: side.append(f'<div class=dz data-c="{html.escape(name)}"><a href="#{html.escape(name)}">{html.escape(name.split(" > ", 1)[-1])}</a> <span class=s data-n2="{html.escape(name)}">{len(by.get(name, []))}</span></div>')
import re as _re
PAIRS = []
for _s in cat:
    for _suf, _k in (('_base', 'intact + broken'), ('_broken', 'intact + broken'), ('_lit', 'states of one object'), ('_l', 'mirror pair')):
        if _s.endswith(_suf) and _s[:-len(_suf)] in cat: PAIRS.append([_k, _s[:-len(_suf)], _s])
side.append('<div style="margin-top:12px;border-top:1px solid #333;padding-top:8px"><b>Link sprites</b><div class=s>select 2+ sprites, choose what they are, Link</div>'
            '<select id=lkind><option>building + door</option><option>intact + broken</option><option>parts of one object</option><option>states of one object</option><option>mirror pair</option></select> '
            '<button id=link>Link</button> <button id=unlink>Unlink</button><div class=s style="margin-top:4px">click a link badge to select its members</div>'
            '<details style="margin-top:6px"><summary>Suggested pairs (by name)</summary><div id=pairs></div></details></div>')
side.append('<div style="margin-top:8px"><button id=undo>Undo last move</button></div><div id=msg class=s></div>'
            '<div style="margin-top:8px;color:#6ab0ff">Blue dashed outline = a suggestion: the label under the picture names the category it may belong to (Entrances D-030, back walls D-032). Drag it there if you agree.</div>'
            '<div style="margin-top:10px">Brighten pictures <input id=bri type=range min=1 max=4 step=0.25 value=1.75></div></nav>')
o.insert(2, EDIT_CSS + '\n'.join(side) + '<main>')
o.append('</main><script>const PAIRS = ' + json.dumps(PAIRS) + ';</script>' + EDIT_JS)
open(os.path.join(OUT, 'categories.html'), 'w', encoding='utf-8').write('\n'.join(o))
# ---------- mappings ----------
def md(t):
    out = []; inlist = False
    for l in t.splitlines():
        s = html.escape(l)
        s = re.sub(r'\*\*(.+?)\*\*', r'<b>\1</b>', s)
        def cs(m):
            n = html.unescape(m.group(1)); p = thumb(n.split(' ')[0]) if re.fullmatch(r'[A-Za-z0-9_./ -]+', n) and len(n) < 80 else None
            return (f'<img class=ci src="{p}" title="{html.escape(n)}">' if p else '') + f'<code>{m.group(1)}</code>'
        s = re.sub(r'`([^`]+)`', cs, s)
        if l.startswith('## '): out.append(f'<h3>{s[3:]}</h3>'); continue
        m = re.match(r'^(\s*)- (.*)', s)
        if m: out.append(f'<div style="margin-left:{12+len(m.group(1))*8}px">• {m.group(2)}</div>'); continue
        out.append(f'<p>{s}</p>' if s.strip() else '')
    return '\n'.join(out)
o = ['<!DOCTYPE html><meta charset=utf-8><title>Mappings (merged)</title>', CSS, '<h1>Merged equivalence records</h1><p class=d>Agreed per-group decisions (identity/equivalence/). Small pictures next to sprite names are the game sprites (or the user\'s imported drawings). These are decisions, not yet applied to the mapping, except where a record says "Applied".</p>']
for d in ['Crossroads-FogCanyon', 'Crossroads-Greenpath']:
    D = os.path.join(ID, 'equivalence', d)
    rows = re.findall(r'^\| (G\d+) \| (.+?) \| (.+?) \| (\d+) \| (\w+) \|', open(os.path.join(D, 'GROUPS.md'), encoding='utf-8').read(), re.M)
    done = [r for r in rows if os.path.exists(os.path.join(D, r[0] + '.md'))]
    ts = sum(int(r[3]) for r in rows); ms = sum(int(r[3]) for r in done)
    o.append(f'<h2 id="{d}">{d.replace("-", " → ")}</h2><p>{len(done)}/{len(rows)} groups merged, {ms}/{ts} sprites <span class=bar><i style="width:{100*ms/max(ts,1):.0f}%"></i></span></p>')
    area = None
    for r in sorted(done, key=lambda r: (r[1], r[2])):
        if r[1] != area: o.append(f'<h3 style="color:#9c9">{html.escape(r[1])}</h3>'); area = r[1]
        t = open(os.path.join(D, r[0] + '.md'), encoding='utf-8').read()
        o.append(f'<details class=rec><summary><b>{r[0]}</b> {html.escape(r[2])} <span class=s>({r[3]} sprites)</span></summary>{md(t)}</details>')
    left = [r for r in rows if r not in done]
    if left: o.append('<p class=s>Not merged yet: ' + ', '.join(f'{r[0]} {html.escape(r[1])} &gt; {html.escape(r[2])}' for r in left) + '</p>')
open(os.path.join(OUT, 'mappings.html'), 'w', encoding='utf-8').write('\n'.join(o))
print('ok', len(os.listdir(TH)), 'thumbs')

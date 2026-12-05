# queue_tick.py - drawing-queue state for Claude's review/import loop (run with WSL python3 from anywhere).
# Writes editor/snap/: inbox-pending.json + q-new.txt (passed Greenpath drawings not yet imported/current),
# q-unreviewed.txt (drawn Greenpath entries without a verdict, or redrawn after a REDO), and the same for Fog Canyon
# (inbox-pending-fc.json, q-unreviewed-fc.txt). Verdicts: table rows "| `name` | ... | **PASS** |" / "**REDO**" in the
# review files, latest row wins.
import json, re, os
os.chdir(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..'))
q = json.load(open('draw-queue.json')); d = json.load(open('style-map.json', encoding='utf-8'))
mapped = {c['key'] for r in d['rows'] for c in r['cells'].values()}

def verdicts(files):
    v = {}
    for f in files:
        if not os.path.exists(f): continue
        for line in open(f, encoding='utf-8'):
            m = re.match(r'\|\s*`([^`]+)`\s*\|', line)
            if m and ('**PASS**' in line or '**REDO**' in line):
                p = line.find('**PASS**'); r = line.find('**REDO**')
                v[m.group(1)] = 'PASS' if p >= 0 and (r < 0 or p < r) else 'REDO'
    return v

def run(style, prefix, files, out_items, out_new, out_unrev):
    v = verdicts(files); items, unrev = [], []
    for e in q:
        if e['style'] != style or e.get('status') != 'drawn': continue
        s = e['sprite']; g = f'editor/assets/generated-v2/{style}/{s}.png'; im = f'editor/assets/imported/{prefix}{s}.png'
        if not os.path.exists(g): continue
        if v.get(s) != 'PASS': unrev.append(s); continue
        fresh = f'imported/{prefix}{s}' not in mapped or not os.path.exists(im) or open(g, 'rb').read() != open(im, 'rb').read()
        if fresh: items.append({"file": g, "sprite": s, "prefix": prefix, "group": f"Imported · {style}", "style": style,
                                "from": e['from'], "row": e['row'], "queue": True})
    json.dump(items, open(out_items, 'w'), indent=1)
    open(out_new, 'w').write(','.join(i['sprite'] for i in items))
    open(out_unrev, 'w').write(','.join(dict.fromkeys(unrev)))
    print(f'{style}: {len(items)} passed & ready, {len(set(unrev))} drawn waiting for review')

run('Greenpath', 'gp_', ['reviews/T-063-queue-greenpath.md', 'reviews/T-065-queue.md', 'reviews/T-067-temple-qg.md', 'reviews/T-065-claude.md'],
    'editor/snap/inbox-pending.json', 'editor/snap/q-new.txt', 'editor/snap/q-unreviewed.txt')
run('Fog Canyon', 'fc_', ['reviews/T-071-fogcanyon-claude.md'],
    'editor/snap/inbox-pending-fc.json', 'editor/snap/q-new-fc.txt', 'editor/snap/q-unreviewed-fc.txt')
st = {(e['style'], e.get('status')) for e in q}
print('queue:', {f'{s}/{k}': sum(1 for e in q if e['style'] == s and e.get('status') == k) for s, k in sorted(st)})

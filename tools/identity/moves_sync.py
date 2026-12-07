#!/usr/bin/env python3
"""After the user's category moves (identity/user-moves.jsonl): regroup every mapping and add a note to each merged
record whose group a moved sprite left or joined. Re-runnable: only moves newer than the last sync are noted.
python3 tools/identity/moves_sync.py"""
import json, os, re, subprocess, collections
R = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..')); ID = os.path.join(R, 'identity')
L = [json.loads(l) for l in open(os.path.join(ID, 'user-moves.jsonl'), encoding='utf-8') if l.strip()]
st = os.path.join(ID, 'data', 'moves-synced.txt'); done = int(open(st).read()) if os.path.exists(st) else 0
new = L[done:]
# net effect per sprite (a sprite moved twice keeps only first-from and last-to)
net = {}
for m in new: net[m['sprite']] = (net.get(m['sprite'], (m['from'], None))[0], m['to'], m['time'])
net = {s: v for s, v in net.items() if v[0] != v[1]}
pairs = [('Crossroads', 'Fog Canyon'), ('Crossroads', 'Greenpath')]
for a, b in pairs:
    subprocess.run(['python3', os.path.join(R, 'tools', 'identity', 'groups.py'), a, b], capture_output=True)
    D = os.path.join(ID, 'equivalence', f"{a}-{b.replace(' ', '')}")
    G = open(os.path.join(D, 'GROUPS.md'), encoding='utf-8').read()
    rows = re.findall(r'^\| (G\d+) \| (.+?) \| (.+?) \| \d+ \|.*$', G, re.M)
    def gid_of(sprite):
        for g, ar, leaf in rows:
            line = [l for l in G.splitlines() if l.startswith(f'| {g} ')][0]
            if f'`{sprite}`' in line: return g, leaf
        return None, None
    notes = collections.defaultdict(list)
    leaf_gid = collections.defaultdict(set)
    for g, ar, leaf in rows: leaf_gid[leaf].add(g)
    for s, (f, t, when) in net.items():
        g_new, _ = gid_of(s)
        for g in leaf_gid.get(f, ()):      # records of the old leaf that may have listed it
            if os.path.exists(os.path.join(D, g + '.md')) and s in open(os.path.join(D, g + '.md'), encoding='utf-8').read():
                notes[g].append(f"- `{s}` moved by the user to **{t}** ({when}): it now follows " + (f"{g_new}" if g_new else "the group of that category") + ", not this record.")
        if g_new and os.path.exists(os.path.join(D, g_new + '.md')):
            notes[g_new].append(f"- `{s}` joined this group (the user moved it from {f}, {when}); it follows this record's rule. Check it fits at apply time.")
    for g, ls in notes.items():
        open(os.path.join(D, g + '.md'), 'a', encoding='utf-8').write('\n**User category moves:**\n' + '\n'.join(sorted(set(ls))) + '\n')
    print(b, 'records annotated:', len(notes))
open(st, 'w').write(str(len(L)))
print('moves synced:', len(new), 'net sprites:', len(net))

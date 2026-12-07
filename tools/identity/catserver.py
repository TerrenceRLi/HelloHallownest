"""The user's category editor: py.exe tools/identity/catserver.py  ->  http://127.0.0.1:8765/categories.html
Serves identity/data/ and saves drag-and-drop moves straight into the judged catalog (identity/catalog/<batch>.tsv):
the sprite's category becomes the user's choice and its notes record "user moved from X (date)". Every move is also
appended to identity/user-moves.jsonl (ground truth for the agents; undo reverts the last one). Local only."""
import csv, glob, json, os, re, time, http.server, socketserver
ID = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'identity'))
LOG = os.path.join(ID, 'user-moves.jsonl')
LINKS = os.path.join(ID, 'links.json')   # the user's links between sprites: building + door, intact + broken pole, ...
def links_load(): return json.load(open(LINKS, encoding='utf-8')) if os.path.exists(LINKS) else {'links': []}
def links_save(d): json.dump(d, open(LINKS, 'w', encoding='utf-8'), indent=1)
def rows_of(f): return list(csv.DictReader(open(f, encoding='utf-8'), delimiter='\t'))
def write(f, rows):
    with open(f, 'w', encoding='utf-8', newline='') as h:
        w = csv.DictWriter(h, fieldnames=list(rows[0].keys()), delimiter='\t', lineterminator='\n'); w.writeheader(); w.writerows(rows)
def setcat(changes):   # changes: {sprite: (new_category, note or None)} -> {sprite: old_category}
    old = {}
    for f in glob.glob(os.path.join(ID, 'catalog', '*.tsv')):
        if os.path.basename(f).count('.') > 1: continue      # <batch>.<agent>.tsv are blind labels, not the catalog
        rows = rows_of(f); hit = False
        for r in rows:
            s = r['sprite'].strip()
            if s in changes and s not in old:
                old[s] = r['category']; r['category'] = changes[s][0]; hit = True
                if changes[s][1]: r['notes'] = (r['notes'] + ' | ' + changes[s][1]).strip(' |')
        if hit: write(f, rows)
    return old
class H(http.server.SimpleHTTPRequestHandler):
    def __init__(s, *a, **k): super().__init__(*a, directory=os.path.join(ID, 'data'), **k)
    def log_message(s, *a): pass
    def reply(s, obj):
        b = json.dumps(obj).encode(); s.send_response(200); s.send_header('Content-Type', 'application/json'); s.send_header('Content-Length', str(len(b))); s.end_headers(); s.wfile.write(b)
    def do_GET(s):
        if s.path.startswith('/links'): return s.reply(links_load())
        return super().do_GET()
    def do_POST(s):
        body = json.loads(s.rfile.read(int(s.headers.get('Content-Length', 0))) or b'{}')
        try:
            if s.path == '/move':
                to = body['to']; day = time.strftime('%Y-%m-%d %H:%M')
                old = setcat({sp: (to, None) for sp in body['sprites']})
                setcat({sp: (to, f'user moved from {old[sp]} ({day})') for sp in old})  # second pass only adds the note
                for sp, o in old.items():
                    open(LOG, 'a', encoding='utf-8').write(json.dumps({'time': day, 'sprite': sp, 'from': o, 'to': to}) + '\n')
                s.reply({'ok': True, 'moved': len(old)})
            elif s.path == '/undo':
                if not os.path.exists(LOG): return s.reply({'ok': False})
                L = [json.loads(l) for l in open(LOG, encoding='utf-8') if l.strip()]
                if not L: return s.reply({'ok': False})
                last = [m for m in L if m['time'] == L[-1]['time'] and m['to'] == L[-1]['to']]
                setcat({m['sprite']: (m['from'], f"user undid move to {m['to']}") for m in last})
                open(LOG, 'w', encoding='utf-8').write(''.join(json.dumps(m) + '\n' for m in L[:len(L) - len(last)]))
                s.reply({'ok': True, 'sprites': [m['sprite'] for m in last]})
            elif s.path == '/link':
                d = links_load(); mem = list(dict.fromkeys(body['members']))
                if len(mem) < 2: return s.reply({'ok': False, 'error': 'select at least two sprites'})
                for L in d['links']: L['members'] = [m for m in L['members'] if m not in mem]   # a sprite is in one link
                d['links'] = [L for L in d['links'] if len(L['members']) >= 2]
                nid = max([L['id'] for L in d['links']] or [0]) + 1
                d['links'].append({'id': nid, 'kind': body.get('kind', 'parts of one object'), 'members': mem, 'time': time.strftime('%Y-%m-%d %H:%M')})
                links_save(d); s.reply({'ok': True, 'id': nid, 'links': d['links']})
            elif s.path == '/unlink':
                d = links_load(); mem = set(body['members'])
                for L in d['links']: L['members'] = [m for m in L['members'] if m not in mem]
                d['links'] = [L for L in d['links'] if len(L['members']) >= 2]; links_save(d); s.reply({'ok': True, 'links': d['links']})
            else: s.reply({'ok': False, 'error': 'unknown'})
        except Exception as e: s.reply({'ok': False, 'error': str(e)})
socketserver.ThreadingTCPServer.allow_reuse_address = False   # on Windows True lets several servers share the port
socketserver.ThreadingTCPServer.daemon_threads = True
with socketserver.ThreadingTCPServer(('127.0.0.1', 8765), H) as srv:   # threaded: the page loads ~1800 pictures
    print('category editor: http://127.0.0.1:8765/categories.html'); srv.serve_forever()

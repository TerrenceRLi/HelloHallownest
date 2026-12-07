#!/usr/bin/env python3
"""In-game screenshots of rooms as the game draws them (blur, light, fog), WITHOUT the user's edits or reskin, for the
identity study:  python3 tools/identity/shots.py ROOM [ROOM ...]   (or  --areas "Crossroads,Fog Canyon,Greenpath")
-> identity/shots/<Room>.png: a free-look survey contact sheet over the whole room (rows top->bottom = high->low y).

Safety (HANDOFF rules): takes the `game` and `mod-build` locks, fingerprints the saves and editor-edits.json before and
after, runs with the dev bridge (DevSafety on: no saving), points edits + reskin at an empty fixture
(`editortest FIXTURE keep`: the user's files are not read or changed), and always stops the game at the end."""
import json, os, subprocess, sys, time, hashlib, shutil, glob

REPO = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
EXP = "/mnt/c/Users/ma/AppData/LocalLow/Team Cherry/Hollow Knight/HelloHallownest_export"
SAVES = "/mnt/c/Users/ma/AppData/LocalLow/Team Cherry/Hollow Knight"
BRIDGE = os.path.join(SAVES, "HelloHallownest_bridge")
FIX = os.path.join(REPO, "editor", "snap", "identity", "vanilla")
FIX_WIN = r"C:\Users\ma\source\repos\HelloHallownest\editor\snap\identity\vanilla\editor-edits.json"
OUT = os.path.join(REPO, "identity", "shots")

def sh(*a, timeout=None, check=False):
    r = subprocess.run(list(a), cwd=REPO, capture_output=True, text=True, timeout=timeout)
    if check and r.returncode: raise RuntimeError(f"{a}: {r.stdout}{r.stderr}")
    return r.stdout + r.stderr

def hk(*cmds, t=20):
    env = dict(os.environ, TIMEOUT=str(t))
    return subprocess.run(["tools/hk.sh", *cmds], cwd=REPO, capture_output=True, text=True, env=env).stdout

def fingerprints():
    fs = sorted(glob.glob(os.path.join(SAVES, "user*.dat"))) + [os.path.join(REPO, "editor-edits.json"), os.path.join(REPO, "style-map.json")]
    return {os.path.basename(f): hashlib.sha256(open(f, "rb").read()).hexdigest() for f in fs if os.path.exists(f)}

def gate(room):
    d = json.load(open(os.path.join(EXP, room, "scene.json"), encoding="utf-8"))
    gs = [o["name"] for o in d["objects"] if any("TransitionPoint" in c for c in o.get("components", []))]
    g = next((p for p in ("left1", "right1", "bot1", "top1", "door1") if p in gs), gs[0] if gs else None)
    return g, d.get("sceneSize")

def survey_args(size):
    W, H = size
    # camera centres: the view is ~30 x 17 units at zoom 1; keep inside the camera's limits (14.6 / 8.3 from the edges)
    x0, x1 = 14.6, max(14.6, W - 14.6); y0, y1 = 8.3, max(8.3, H - 8.3)
    step = max(14.0, max(x1 - x0, y1 - y0) / 4)
    return x0, y0, x1, y1, round(step, 1)

def main():
    global FIX, FIX_WIN, OUT
    rooms = sys.argv[1:]
    # --fixture DIR_WSL OUTDIR: shoot with that fixture's edits + reskin (e.g. a proposed mapping) instead of vanilla
    if rooms and rooms[0] == "--fixture":
        FIX = os.path.abspath(rooms[1]); OUT = os.path.abspath(rooms[2]); rooms = rooms[3:]
        FIX_WIN = subprocess.run(["wslpath", "-w", os.path.join(FIX, "editor-edits.json")], capture_output=True, text=True).stdout.strip()
    if rooms and rooms[0] == "--areas":
        styles = rooms[1].split(","); rooms = []
        for a in json.load(open(os.path.join(REPO, "identity", "areas.json")))["areas"]:
            if a["style"] in styles: rooms += a["rooms"]
    rooms = [r for r in rooms if not os.path.exists(os.path.join(OUT, r + ".png"))]
    if not rooms: print("nothing to do"); return
    os.makedirs(OUT, exist_ok=True); os.makedirs(FIX, exist_ok=True)
    if not os.path.exists(os.path.join(FIX, "editor-edits.json")): open(os.path.join(FIX, "editor-edits.json"), "w").write("{}")
    if "took" not in sh("tools/lock.sh", "take", "game", "Claude", "identity shots"): print("game lock busy"); return
    if "took" not in sh("tools/lock.sh", "take", "mod-build", "Claude", "identity shots"):
        sh("tools/lock.sh", "release", "game", "Claude"); print("mod-build lock busy"); return
    before = fingerprints(); done = []
    try:
        print(subprocess.run(["tools/hk-start.sh"], cwd=REPO, capture_output=True, text=True, timeout=600, env=dict(os.environ, HITBOXES="0")).stdout[-400:])
        sh("tools/lock.sh", "release", "mod-build", "Claude")
        print(hk(f"editortest {FIX_WIN} keep", "hud off", "invincible on"))
        for room in rooms:
            gname, size = gate(room)
            if not gname: print(room, "no gate"); continue
            hk(f"goto {room} {gname}")
            ok = False
            for _ in range(40):
                time.sleep(0.5)
                if f'"scene":"{room}"' in hk("pos", t=5): ok = True; break
            if not ok: print(room, "did not load"); continue
            time.sleep(2.5)
            hk(f"editortest {FIX_WIN} keep", "hud off")
            time.sleep(0.5)
            x0, y0, x1, y1, step = survey_args(size)
            r = hk(f"survey id_{room} {x0} {y0} {x1} {y1} {step} 1 follow", t=240)
            src = os.path.join(BRIDGE, f"id_{room}.png")
            if os.path.exists(src): shutil.copy(src, os.path.join(OUT, room + ".png")); done.append(room); print(room, "ok")
            else: print(room, "survey failed:", r[-300:])
    finally:
        print(sh("tools/hk-stop.sh", timeout=120)[-200:])
        sh("tools/lock.sh", "release", "mod-build", "Claude"); sh("tools/lock.sh", "release", "game", "Claude")
        after = fingerprints()
        changed = [k for k in before if before[k] != after.get(k)]
        print("fingerprints:", "unchanged" if not changed else f"CHANGED: {changed}")
    print(len(done), "rooms shot")

main()

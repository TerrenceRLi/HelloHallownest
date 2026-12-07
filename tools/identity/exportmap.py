#!/usr/bin/env python3
"""Export the game's painted world map (mod dev command `exportmap`) -> HelloHallownest_export/map/{map.png,map.json}.
Same safety as shots.py: game + mod-build locks, DevSafety on (bridge), fingerprints of saves/edits before and after,
the game always stopped at the end. python3 tools/identity/exportmap.py"""
import os, subprocess, sys, time, json, glob, hashlib
REPO = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", ".."))
SAVES = "/mnt/c/Users/ma/AppData/LocalLow/Team Cherry/Hollow Knight"
def sh(*a, timeout=None): r = subprocess.run(list(a), cwd=REPO, capture_output=True, text=True, timeout=timeout); return r.stdout + r.stderr
def hk(*cmds, t=20): return subprocess.run(["tools/hk.sh", *cmds], cwd=REPO, capture_output=True, text=True, env=dict(os.environ, TIMEOUT=str(t))).stdout
def fp():
    fs = sorted(glob.glob(os.path.join(SAVES, "user*.dat"))) + [os.path.join(REPO, "editor-edits.json")]
    return {os.path.basename(f): hashlib.sha256(open(f, "rb").read()).hexdigest() for f in fs if os.path.exists(f)}
if "took" not in sh("tools/lock.sh", "take", "game", "Claude", "export map"): sys.exit("game lock busy")
if "took" not in sh("tools/lock.sh", "take", "mod-build", "Claude", "export map"): sh("tools/lock.sh", "release", "game", "Claude"); sys.exit("mod-build lock busy")
before = fp()
try:
    print(subprocess.run(["tools/hk-start.sh"], cwd=REPO, capture_output=True, text=True, timeout=600, env=dict(os.environ, HITBOXES="0")).stdout[-300:])
    sh("tools/lock.sh", "release", "mod-build", "Claude")
    time.sleep(3)
    print(hk("exportmap", t=180)[-1500:])
finally:
    print(sh("tools/hk-stop.sh", timeout=120)[-200:])
    sh("tools/lock.sh", "release", "mod-build", "Claude"); sh("tools/lock.sh", "release", "game", "Claude")
    after = fp(); ch = [k for k in before if before[k] != after.get(k)]
    print("fingerprints:", "unchanged" if not ch else f"CHANGED: {ch}")

#!/usr/bin/env bash
# Build a new room as a real Unity scene, in the background, from the editor's data:
#   tools/build-room.sh NAME [EDITS_FILE]
# Reads customRooms[NAME] (size) and the room's "solid" ops (rock) from editor-edits.json (or EDITS_FILE),
# runs Unity 2020.2.2f1 headless (unity/HHRooms, RoomBuilder.Build) and copies NAME.room into the mod's
# Rooms folder. The game must be closed (it holds the bundle open). Log: tools/build-room.log
set -euo pipefail
cd "$(dirname "$0")/.."
NAME=$1; EDITS=${2:-editor-edits.json}
# Unity 2020.2.2f1 (the game's version) can't be licensed any more (see tools/unity-licensing.sh), so 2020.3 LTS
# builds the rooms; override with UNITY=... if needed.
UNITY=${UNITY:-"/mnt/c/Program Files/Unity/Hub/Editor/2020.3.48f1/Editor/Unity.exe"}
MODDIR="/mnt/c/Program Files (x86)/Steam/steamapps/common/Hollow Knight/hollow_knight_Data/Managed/Mods/HelloHallownest/Rooms"
OUT=unity/build; mkdir -p "$OUT"
python3 -I - "$NAME" "$EDITS" "$OUT/$NAME.spec.json" <<'PY'
import json, sys
name, edits, out = sys.argv[1:4]
d = json.load(open(edits, encoding='utf-8'))
room = (d.get('customRooms') or {}).get(name) or sys.exit(f"no customRooms entry for {name}")
ops = ((d.get('rooms') or {}).get(name) or {}).get('edits') or []
rocks = [{k: o[k] for k in ('x0', 'y0', 'x1', 'y1')} for o in ops if o.get('op') == 'solid']
json.dump({'name': name, 'width': room['width'], 'height': room['height'], 'rocks': rocks}, open(out, 'w'))
print(f"{name}: {room['width']} x {room['height']}, {len(rocks)} rocks")
PY
if tasklist.exe 2>/dev/null | grep -qi hollow_knight; then echo "Hollow Knight is running - close it first (it keeps the room bundle open)." >&2; exit 1; fi
# Windows paths, worked out here (not after the cd below, where relative paths would point elsewhere)
PROJECT=$(wslpath -w "$PWD/unity/HHRooms"); SPEC=$(wslpath -w "$PWD/$OUT/$NAME.spec.json"); OUTW=$(wslpath -w "$PWD/$OUT"); LOG=$(wslpath -w "$PWD/tools")\\build-room.log
# Unity 2020.2's own licensing helper is too old for today's licences, and the Microsoft Store Hub's helper is
# rejected (signature check fails in WindowsApps). A copy of Hub's helper in a normal folder, listening on the
# channel Unity 2020.2 looks for, works (tools/unity-licensing.sh).
if [[ "${LICENSING_HELPER:-0}" == 1 ]]; then "$(dirname "$0")/unity-licensing.sh" start; trap '"$(dirname "$0")/unity-licensing.sh" stop' EXIT; fi
(cd /mnt/c && "$UNITY" -batchmode -nographics -quit -projectPath "$PROJECT" -executeMethod RoomBuilder.Build \
   -spec "$SPEC" -out "$OUTW" -logFile "$LOG") || { echo "Unity failed - see tools/build-room.log" >&2; grep -iE "error|exception|licen" tools/build-room.log | head -15 >&2; exit 1; }
BUNDLE="$OUT/$(echo "$NAME" | tr 'A-Z' 'a-z').room"
python3 -I "$(dirname "$0")/bundle-downgrade.py" "$BUNDLE"   # 2020.3 writes a header the game's Unity 2020.2 can't read
mkdir -p "$MODDIR"; cp "$BUNDLE" "$MODDIR/"
echo "built $(ls -l "$BUNDLE" | awk '{print $5}') bytes -> Mods/HelloHallownest/Rooms/"

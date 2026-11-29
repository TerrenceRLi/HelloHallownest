#!/usr/bin/env bash
# Build a new room as a real Unity scene, in the background, from the editor's data:
#   tools/build-room.sh NAME [EDITS_FILE]
# Reads customRooms[NAME] (size) and the room's "solid" ops (rock) from editor-edits.json (or EDITS_FILE),
# runs Unity 2020.2.2f1 headless (unity/HHRooms, RoomBuilder.Build) and copies NAME.room into the mod's
# Rooms folder. The game must be closed (it holds the bundle open). Log: tools/build-room.log
set -euo pipefail
cd "$(dirname "$0")/.."
NAME=$1; EDITS=${2:-editor-edits.json}
UNITY="/mnt/c/Program Files/Unity/Editor/Unity.exe"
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
WIN() { wslpath -w "$1"; }
(cd /mnt/c && "$UNITY" -batchmode -nographics -quit -projectPath "$(WIN unity/HHRooms)" -executeMethod RoomBuilder.Build \
   -spec "$(WIN "$OUT/$NAME.spec.json")" -out "$(WIN "$OUT")" -logFile "$(WIN tools/build-room.log)") || { echo "Unity failed - see tools/build-room.log" >&2; grep -iE "error|exception|licen" tools/build-room.log | head -15 >&2; exit 1; }
BUNDLE="$OUT/$(echo "$NAME" | tr 'A-Z' 'a-z').room"
mkdir -p "$MODDIR"; cp "$BUNDLE" "$MODDIR/"
echo "built $(ls -l "$BUNDLE" | awk '{print $5}') bytes -> Mods/HelloHallownest/Rooms/"

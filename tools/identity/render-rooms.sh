#!/usr/bin/env bash
# Renders every exported room as the game has it (no edits, no reskin) for the identity study:
#   identity/data/rooms/<Room>.png at PPU px per unit (default 24; very big rooms are scaled to fit 6000 px).
#   After stopping workers mid-run: rm -rf identity/data/rooms/.claim-* for rooms without a PNG, then restart.
# The editor's render has no camera blur/lighting: judge the real look with in-game shots (identity/shots/).
cd "$(dirname "$0")/../.."
# ONLY=regex: render only matching rooms (e.g. a second worker for priority rooms); workers claim rooms, so several can run
PPU="${PPU:-24}"; ONLY="${ONLY:-.}"; out=identity/data/rooms; mkdir -p "$out"
[ -f editor/snap/identity/empty-edits.json ] || { mkdir -p editor/snap/identity; echo '{}' > editor/snap/identity/empty-edits.json; }
python3 - "$PPU" <<'PY' | while IFS=' ' read -r room w h cx cy ppu; do
import json,sys
P=float(sys.argv[1])
for room,v in sorted(json.load(open('identity/data/rooms.json')).items()):
    if not v.get('size'): continue
    W,H=v['size']; p=min(P, 6000/max(W,H))
    print(room, int(W*p), int(H*p), W/2, H/2, round(p,3))
PY
  [[ "$room" =~ $ONLY ]] || continue
  [ -f "$out/$room.png" ] && continue
  mkdir "$out/.claim-$room" 2>/dev/null || continue   # another worker has it
  ( cd editor && ./dist/HallownestEditor.exe --edits 'snap\identity\empty-edits.json' --snapshot "$room" "..\\identity\\data\\rooms\\$room.png" --view "$cx" "$cy" "$ppu" --size "$w" "$h" </dev/null )
  echo "$room $ppu" >> "$out/ppu.txt"
done
echo done; ls "$out"/*.png | wc -l

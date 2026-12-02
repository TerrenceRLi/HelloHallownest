#!/usr/bin/env bash
# Reskin audit of a style mapping, without touching the user's files.
#   tools/reskin-audit.sh [STYLE_MAP_JSON] [OUT_DIR] [--render]
# Copies STYLE_MAP_JSON (default: the repo's style-map.json) and editor-edits.json into OUT_DIR
# (default editor/snap/reskin-audit-run, git-ignored), writes one fixture per target style (fx_CR, fx_GP, fx_FC:
# every room not of that style reskinned to it) with the editor's --stylereskin, then runs tools/reskin-audit.py
# (tint conflicts, off-tone targets, leftovers -> OUT_DIR/report/reskin-audit.md + .json).
# --render also snapshots every room (orig/ and CR/ GP/ FC/ folders) - about 20 minutes. The snapshots draw
# replacements as the game does (tone + tint), with the editor built from this repo.
set -euo pipefail
REPO="$(cd "$(dirname "$0")/.." && pwd)"
SM="${1:-$REPO/style-map.json}"; OUT="${2:-$REPO/editor/snap/reskin-audit-run}"; RENDER="${3:-}"
EXE="$REPO/editor/HallownestEditor/bin/Release/net9.0-windows/HallownestEditor.exe"
[ -f "$EXE" ] || EXE="$REPO/editor/dist/HallownestEditor.exe"
PY="/mnt/c/Users/ma/AppData/Local/Programs/Python/Python311/python.exe"
EXPORT="/mnt/c/Users/ma/AppData/LocalLow/Team Cherry/Hollow Knight/HelloHallownest_export"
mkdir -p "$OUT"
cp "$SM" "$OUT/style-map.json"
w() { wslpath -w "$1"; }
python3 - "$EXPORT" "$OUT" <<'EOF'
import json, os, shutil, sys
exp, out = sys.argv[1], sys.argv[2]
def style(r):
    try: z = json.load(open(os.path.join(exp, r, "scene.json"), encoding="utf-8")).get("mapZone")
    except Exception: return None
    if z == "FOG_CANYON": return "FC"
    if r.startswith("Fungus3_"): return None
    if z in ("MINES", "RESTING_GROUNDS") or r.startswith(("Mines_", "RestingGrounds_")): return None   # their own styles, not audited yet
    if z in ("ROYAL_GARDENS", "CITY", "SOUL_SOCIETY", "LURIENS_TOWER", "LOVE_TOWER", "MONOMON_ARCHIVE") or r.startswith("Ruins") or r == "Room_nailsmith": return None   # no style yet
    if r in ("Room_nailmaster_02", "Room_Slug_Shrine") or r.startswith("Fungus1_") and r != "Fungus1_28": return "GP"
    return "CR"
rooms = {r: style(r) for r in sorted(os.listdir(exp)) if os.path.isfile(os.path.join(exp, r, "scene.json"))}
json.dump(rooms, open(os.path.join(out, "rooms.json"), "w"), indent=0)
names = {"CR": "Crossroads", "GP": "Greenpath", "FC": "Fog Canyon"}
sm = json.load(open(os.path.join(out, "style-map.json"), encoding="utf-8"))
for k, n in names.items():
    d = os.path.join(out, "fx_" + k); os.makedirs(d, exist_ok=True)
    sm["apply"] = [{"style": n, "rooms": [r for r, s in rooms.items() if s != k]}]
    json.dump(sm, open(os.path.join(d, "style-map.json"), "w", encoding="utf-8"))
EOF
for k in CR GP FC; do
  cp "$REPO/editor-edits.json" "$OUT/fx_$k/editor-edits.json"
  # imported pictures (generated art) live next to the edits file: the fixture needs its own copy
  if [ -d "$REPO/editor/assets/imported" ]; then mkdir -p "$OUT/fx_$k/editor/assets"; cp -r "$REPO/editor/assets/imported" "$OUT/fx_$k/editor/assets/"; fi
  "$EXE" --stylereskin "$(w "$OUT/fx_$k")\\stylereskin.txt" --edits "$(w "$OUT/fx_$k/editor-edits.json")" </dev/null
  head -1 "$OUT/fx_$k/stylereskin.txt"
done
"$PY" -I "$(w "$REPO/tools/reskin-audit.py")" "$(w "$EXPORT")" "$(w "$OUT")" "$(w "$OUT/report")" </dev/null
echo "report: $OUT/report/reskin-audit.md"
if [ "$RENDER" = "--render" ]; then
  mkdir -p "$OUT/fx_orig"; cp "$REPO/editor-edits.json" "$OUT/fx_orig/"
  snap() { local fx="$1" room="$2" dir="$3"; [ -f "$OUT/$dir/$room.png" ] || timeout 200 "$EXE" --snapshot "$room" "$(w "$OUT/$dir")\\$room.png" --edits "$(w "$OUT/$fx/editor-edits.json")" --size 2000 1100 </dev/null >/dev/null 2>&1 || true; }
  for dir in orig CR GP FC; do mkdir -p "$OUT/$dir"; done
  python3 -c "import json;[print(r, s or '-') for r, s in json.load(open('$OUT/rooms.json')).items()]" | while read room st; do
    snap fx_orig "$room" orig &
    for k in CR GP FC; do [ "$st" = "$k" ] || snap "fx_$k" "$room" "$k" & done
    wait
  done
  echo "snapshots: $OUT/{orig,CR,GP,FC}/ROOM.png"
fi

#!/usr/bin/env bash
# Exports every room of an area for the room editor, walking its transitions.
# Usage: tools/export-area.sh PREFIX START_SCENE START_GATE      e.g. Crossroads_ Crossroads_01 top1
# Starts the game (dev bridge, safety on), goes to START_SCENE through START_GATE, exports it, then
# follows each exported room's transitions to rooms whose name starts with PREFIX. Already exported
# rooms are skipped (FORCE=1 re-exports). FRESH=1 exports each room as in a new game (nothing
# broken/opened/collected yet). Progress: tools/export-area.log. Quits the game at the end.
set -uo pipefail
source "$(dirname "$0")/hk-common.sh"
PREFIX="$1"; START="$2"; GATE="$3"
EXPORT="$SAVE_DIR/HelloHallownest_export"
LOG="$(dirname "$0")/export-area.log"
: > "$LOG"
say() { echo "$(date +%H:%M:%S) $*" | tee -a "$LOG"; }
nap() { python3 -I -c "import time,sys; time.sleep(float(sys.argv[1]))" "$1"; }
scene_now() { "$(dirname "$0")/hk.sh" "state" 2>/dev/null | grep -o '"scene":"[^"]*"' | cut -d'"' -f4; }

HITBOXES=0 "$(dirname "$0")/hk-start.sh" >> "$LOG" 2>&1 || { say "game did not start"; exit 1; }
declare -A done_rooms queued
queue=("$START $GATE")
queued[$START]=1
while ((${#queue[@]})); do
    item="${queue[0]}"; queue=("${queue[@]:1}")
    room="${item% *}"; gate="${item#* }"
    if [[ -z "${FORCE:-}" && -f "$EXPORT/$room/scene.json" ]]; then
        say "skip $room (already exported)"
    else
        "$(dirname "$0")/hk.sh" "goto $room $gate" >> "$LOG" 2>&1
        ok=""
        for _ in $(seq 1 40); do nap 1; [[ "$(scene_now)" == "$room" ]] && { ok=1; break; }; done
        if [[ -z "$ok" ]]; then say "FAILED to reach $room via $gate"; continue; fi
        nap 4
        res=$(TIMEOUT=600 "$(dirname "$0")/hk.sh" "export${FRESH:+ fresh}" 2>&1 | head -c 300)
        say "exported $room: $res"
    fi
    done_rooms[$room]=1
    [[ -f "$EXPORT/$room/scene.json" ]] || continue
    # queue this room's transitions into the area
    while read -r target entry; do
        [[ -n "$target" && -z "${queued[$target]:-}" ]] || continue
        queued[$target]=1
        queue+=("$target $entry")
    done < <(python3 -I - "$EXPORT/$room/scene.json" "$PREFIX" <<'PY'
import json, sys
d = json.load(open(sys.argv[1], encoding="utf-8"))
for o in d["objects"]:
    g = o.get("gate")
    if g and g.get("targetScene", "").startswith(sys.argv[2]) and g.get("entryPoint") and not g.get("door"):
        print(g["targetScene"], g["entryPoint"])
for o in d["objects"]:
    g = o.get("gate")
    if g and g.get("targetScene", "").startswith(sys.argv[2]) and g.get("entryPoint") and g.get("door"):
        print(g["targetScene"], g["entryPoint"])
PY
)
done
say "done: ${#done_rooms[@]} rooms"
"$(dirname "$0")/hk-stop.sh" >> "$LOG" 2>&1
say "game closed"

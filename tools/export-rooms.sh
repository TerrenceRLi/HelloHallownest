#!/usr/bin/env bash
# Exports a fixed list of rooms for the room editor in one game session (export-area.sh follows
# transitions by name prefix; this one is for areas whose rooms have mixed names, e.g. Dirtmouth's houses).
# Usage: tools/export-rooms.sh ROOM:GATE[,GATE2...] ...     e.g. Room_shop:left1 Room_Bretta:right1
# The first gate that brings the game into ROOM is used. Already exported rooms are skipped (FORCE=1
# re-exports). SPRITES=1 also saves the sprites of rooms exported now (SPRITES=all: of skipped rooms too) for the
# editor's Library. FOLLOW=REGEX walks on through transitions to rooms whose names match. FRESH=1 = as in a new game (or ROOM+fresh:GATE for one room). Progress: tools/export-rooms.log. Quits the game at the end.
set -uo pipefail
source "$(dirname "$0")/hk-common.sh"
EXPORT="$SAVE_DIR/HelloHallownest_export"
LOG="$(dirname "$0")/export-rooms.log"
: > "$LOG"
say() { echo "$(date +%H:%M:%S) $*" | tee -a "$LOG"; }
nap() { python3 -I -c "import time,sys; time.sleep(float(sys.argv[1]))" "$1"; }
scene_now() { "$(dirname "$0")/hk.sh" "state" 2>/dev/null | grep -o '"scene":"[^"]*"' | cut -d'"' -f4; }

# FOLLOW=REGEX: also queue the rooms this room's transitions lead to whose names match (e.g. '^Fungus1_')
# FOLLOW_ZONE=ZONE: only walk on from rooms whose map zone (SceneManager.mapZone, in scene.json) is ZONE
follow() {
    [[ -n "${FOLLOW:-}" && -f "$EXPORT/$1/scene.json" ]] || return 0
    if [[ -n "${FOLLOW_ZONE:-}" ]]; then
        local zone; zone=$(python3 -I -c 'import json,sys; print(json.load(open(sys.argv[1], encoding="utf-8")).get("mapZone") or "")' "$EXPORT/$1/scene.json")
        if [[ "$zone" != "$FOLLOW_ZONE" ]]; then say "not following $1's exits (zone ${zone:-unknown})"; return 0; fi
    fi
    local target entry
    while read -r target entry; do
        [[ -n "$target" && -z "${seen[$target]:-}" ]] || continue
        seen[$target]=1; queue+=("$target:$entry")
    done < <(python3 -I - "$EXPORT/$1/scene.json" "$FOLLOW" <<'PY'
import json, re, sys
d = json.load(open(sys.argv[1], encoding="utf-8"))
gates = [o["gate"] for o in d["objects"] if o.get("gate") and o["gate"].get("targetScene") and o["gate"].get("entryPoint")]
for g in sorted(gates, key=lambda g: g.get("door", False)):   # walk-through gates first, doors last
    if re.search(sys.argv[2], g["targetScene"]): print(g["targetScene"], g["entryPoint"])
PY
)
}

HITBOXES=0 "$(dirname "$0")/hk-start.sh" >> "$LOG" 2>&1 || { say "game did not start"; exit 1; }
trap '"$(dirname "$0")/hk-stop.sh" >> "$LOG" 2>&1; say "game closed"' EXIT
n=0
queue=("$@")
declare -A seen
for item in "${queue[@]}"; do r="${item%%:*}"; seen[${r%+fresh}]=1; done
while ((${#queue[@]})); do
    item="${queue[0]}"; queue=("${queue[@]:1}")
    room="${item%%:*}"; gates="${item#*:}"
    fresh="${FRESH:-}"; [[ "$room" == *+fresh ]] && { room="${room%+fresh}"; fresh=1; }
    skip=""; [[ -z "${FORCE:-}" && -f "$EXPORT/$room/scene.json" ]] && skip=1
    if [[ -n "$skip" && "${SPRITES:-}" != all ]]; then say "skip $room (already exported)"; follow "$room"; continue; fi
    ok=""
    for gate in ${gates//,/ }; do
        "$(dirname "$0")/hk.sh" "goto $room $gate" >> "$LOG" 2>&1
        for _ in $(seq 1 40); do nap 1; [[ "$(scene_now)" == "$room" ]] && { ok=$gate; break; }; done
        [[ -n "$ok" ]] && break
        say "could not reach $room via $gate"
    done
    if [[ -z "$ok" ]]; then say "FAILED $room"; continue; fi
    nap 4
    # the Knight can fall or walk into another room while waiting: the export would then go to that room's folder
    now="$(scene_now)"
    if [[ "$now" != "$room" ]]; then say "FAILED $room: the game moved on to $now before the export"; continue; fi
    if [[ -z "$skip" ]]; then
        res=$(TIMEOUT=600 "$(dirname "$0")/hk.sh" "export${fresh:+ fresh}" 2>&1 | head -c 300)
        if [[ "$res" != *"\"scene\":\"$room\""* ]]; then say "WARNING $room: export reported another room (that room's export was overwritten): $res"; continue; fi
        say "exported $room via $ok: $res"
        n=$((n+1))
    fi
    if [[ "${SPRITES:-}" == all || ( -n "${SPRITES:-}" && -z "$skip" ) ]]; then
        res=$(TIMEOUT=600 "$(dirname "$0")/hk.sh" "sprites" 2>&1 | tail -c 200)
        say "sprites $room: $res"
    fi
    follow "$room"
done
say "done: $n rooms exported"

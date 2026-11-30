#!/usr/bin/env bash
# Exports a fixed list of rooms for the room editor in one game session (export-area.sh follows
# transitions by name prefix; this one is for areas whose rooms have mixed names, e.g. Dirtmouth's houses).
# Usage: tools/export-rooms.sh ROOM:GATE[,GATE2...] ...     e.g. Room_shop:left1 Room_Bretta:right1
# The first gate that brings the game into ROOM is used. Already exported rooms are skipped (FORCE=1
# re-exports). SPRITES=1 also saves the room's sprites for the editor's Library (visits skipped rooms too). FRESH=1 = as in a new game (or ROOM+fresh:GATE for one room). Progress: tools/export-rooms.log. Quits the game at the end.
set -uo pipefail
source "$(dirname "$0")/hk-common.sh"
EXPORT="$SAVE_DIR/HelloHallownest_export"
LOG="$(dirname "$0")/export-rooms.log"
: > "$LOG"
say() { echo "$(date +%H:%M:%S) $*" | tee -a "$LOG"; }
nap() { python3 -I -c "import time,sys; time.sleep(float(sys.argv[1]))" "$1"; }
scene_now() { "$(dirname "$0")/hk.sh" "state" 2>/dev/null | grep -o '"scene":"[^"]*"' | cut -d'"' -f4; }

HITBOXES=0 "$(dirname "$0")/hk-start.sh" >> "$LOG" 2>&1 || { say "game did not start"; exit 1; }
trap '"$(dirname "$0")/hk-stop.sh" >> "$LOG" 2>&1; say "game closed"' EXIT
n=0
for item in "$@"; do
    room="${item%%:*}"; gates="${item#*:}"
    fresh="${FRESH:-}"; [[ "$room" == *+fresh ]] && { room="${room%+fresh}"; fresh=1; }
    skip=""; [[ -z "${FORCE:-}" && -f "$EXPORT/$room/scene.json" ]] && skip=1
    if [[ -n "$skip" && -z "${SPRITES:-}" ]]; then say "skip $room (already exported)"; continue; fi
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
    if [[ -n "${SPRITES:-}" ]]; then
        res=$(TIMEOUT=600 "$(dirname "$0")/hk.sh" "sprites" 2>&1 | tail -c 200)
        say "sprites $room: $res"
    fi
done
say "done: $n rooms exported"

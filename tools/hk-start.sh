#!/usr/bin/env bash
# Build the mod, launch Hollow Knight with the dev bridge on, auto-load a save, and wait until the
# Knight is in a room. Then use tools/hk.sh to send commands and tools/hk-stop.sh to quit.
# Usage: tools/hk-start.sh            (SLOT=1 by default)
set -euo pipefail
source "$(dirname "$0")/hk-common.sh"
SLOT="${SLOT:-1}"

if running; then echo "Hollow Knight is already running - use tools/hk.sh, or tools/hk-stop.sh first." >&2; exit 1; fi
echo "== build"; build || { echo "build failed" >&2; exit 1; }

mkdir -p "$BRIDGE"
rm -f "$BRIDGE"/ready.json "$BRIDGE"/out-*.json "$BRIDGE"/cmd-*.txt
cp "$SETTINGS" "$BACKUP"
set_options "DevBridge=true" "AutoLoadSlot=$SLOT" "PhotoTour=false" "QuitAfterTour=false" \
            "LayoutPath=$(python3 -I -c 'import json,sys;print(json.dumps(sys.argv[1]))' "${LAYOUT_WIN:-$REPO_WIN\\layout.json}")"   # LAYOUT_WIN = a fixture's layout.json (its editor-edits.json is read at startup)

echo "== launching Hollow Knight"
(cd /mnt/c && "$STEAM" -applaunch 367520 >/dev/null 2>&1 &)
for _ in $(seq 1 90); do running && break; sleep 1; done
running || { echo "game did not start within 90s" >&2; exit 1; }

for _ in $(seq 1 120); do [[ -f "$BRIDGE/ready.json" ]] && break; sleep 1; done
[[ -f "$BRIDGE/ready.json" ]] || { echo "no room loaded within 120s (is the bridge on? check ModLog)" >&2; exit 1; }
echo "== ready"; cat "$BRIDGE/ready.json"; echo

# DebugMod helpers for testing: invincibility, and hitbox outlines in screenshots (HITBOXES=0 to skip).
"$(dirname "$0")/hk.sh" "invincible on" "hitboxes ${HITBOXES:-1}" || true

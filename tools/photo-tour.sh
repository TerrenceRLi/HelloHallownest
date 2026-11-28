#!/usr/bin/env bash
# Unattended visual check (run from WSL):
#   1. builds the mod (the build copies it into the game's Mods folder)
#   2. turns on the dev options: auto-load save slot, photo tour, quit after tour
#   3. launches Hollow Knight through Steam and waits for the tour to quit the game
#   4. restores the previous settings and prints the tour report + any errors
# Screenshots end up in "$TOUR" (see below).
#
# Usage: tools/photo-tour.sh            (SLOT=1 TIMEOUT=300 by default)
set -euo pipefail

SAVE_DIR="/mnt/c/Users/ma/AppData/LocalLow/Team Cherry/Hollow Knight"
SETTINGS="$SAVE_DIR/HelloHallownest.GlobalSettings.json"
TOUR="$SAVE_DIR/HelloHallownest_tour"
MODLOG="$SAVE_DIR/ModLog.txt"
DOTNET="/mnt/c/Program Files/dotnet/dotnet.exe"
SLOT="${SLOT:-1}"
TIMEOUT="${TIMEOUT:-300}"

# Read tasklist's whole output first: `tasklist | grep -q` + pipefail reports failure on a match
# (grep -q exits early, tasklist gets SIGPIPE), which made the game look like it never started.
running() { local out; out="$(tasklist.exe /FI "IMAGENAME eq ${1:-hollow_knight.exe}" 2>/dev/null || true)"; [[ "${out,,}" == *"${1:-hollow_knight.exe}"* ]]; }

if running; then
    echo "Hollow Knight is already running - close it first." >&2
    exit 1
fi

cd "$(dirname "$0")/.."
echo "== build"
BUILD_OUT="$("$DOTNET" build -nologo 2>&1 || true)"
echo "$BUILD_OUT" | grep -E "error|warn|Installed|Build succeeded" | sort -u || true
[[ "$BUILD_OUT" == *"Build succeeded"* ]] || { echo "build failed" >&2; exit 1; }

echo "== settings: tour on (backup kept)"
BACKUP="$(mktemp)"
cp "$SETTINGS" "$BACKUP"
python3 -I - "$SETTINGS" "$SLOT" <<'EOF'
import json, sys
p, slot = sys.argv[1], int(sys.argv[2])
d = json.load(open(p, encoding="utf-8-sig"))
d.update({"PhotoTour": True, "AutoLoadSlot": slot, "QuitAfterTour": True})
json.dump(d, open(p, "w", encoding="utf-8"), indent=2)
EOF

restore() {
    # The game rewrites the settings file on quit, so restore only the dev options.
    python3 -I - "$SETTINGS" "$BACKUP" <<'EOF'
import json, sys
p, b = sys.argv[1], sys.argv[2]
d = json.load(open(p, encoding="utf-8-sig"))
old = json.load(open(b, encoding="utf-8-sig"))
for k in ("PhotoTour", "AutoLoadSlot", "QuitAfterTour"):
    d[k] = old.get(k, d.get(k))
json.dump(d, open(p, "w", encoding="utf-8"), indent=2)
EOF
    rm -f "$BACKUP"
}
trap restore EXIT

rm -f "$TOUR"/* 2>/dev/null || true

echo "== launching Hollow Knight via Steam"
STEAM="/mnt/c/Program Files (x86)/Steam/steam.exe"
(cd /mnt/c && "$STEAM" -applaunch 367520 >/dev/null 2>&1 &)   # uses the selected 1.5.78 beta branch

# Wait for the game to start (Steam can take a while), then for the tour to quit it.
for _ in $(seq 1 90); do running && break; sleep 1; done
running || { echo "game did not start within 90s" >&2; exit 1; }
start=$SECONDS
while running; do
    if (( SECONDS - start > TIMEOUT )); then
        echo "timeout after ${TIMEOUT}s - closing the game" >&2
        taskkill.exe /IM hollow_knight.exe /F >/dev/null 2>&1 || true
        break
    fi
    sleep 2
done
echo "== game closed after $((SECONDS - start))s"

echo "== tour report"
cat "$TOUR/tour.txt" 2>/dev/null || echo "(no tour.txt - the tour did not finish)"
ls "$TOUR" 2>/dev/null | grep -c png | xargs echo "screenshots:"
echo "== errors in ModLog (known harmless lines filtered)"
grep -E "ERROR|Exception|WARN" "$MODLOG" | grep -v -E "Finished preloading|could not load 'Crossroads_04" || echo "(none)"
echo "== crash: $(grep -c 'Crash!!!' "$SAVE_DIR/Player.log" || true)"

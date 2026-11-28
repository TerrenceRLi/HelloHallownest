#!/usr/bin/env bash
# Quit the game (without saving) and restore the settings hk-start.sh changed.
set -euo pipefail
source "$(dirname "$0")/hk-common.sh"
if running; then
    "$(dirname "$0")/hk.sh" quit >/dev/null 2>&1 || taskkill.exe /IM hollow_knight.exe >/dev/null 2>&1 || true
    for _ in $(seq 1 30); do running || break; sleep 1; done
    running && { taskkill.exe /IM hollow_knight.exe /F >/dev/null 2>&1 || true; sleep 2; }
fi
[[ -f "$BACKUP" ]] || echo '{}' > "$BACKUP"   # no backup: fall back to the defaults below (all dev options off)
if [[ -f "$BACKUP" ]]; then
    # The game rewrites the settings on quit: restore only the keys hk-start.sh changed.
    python3 -I - "$SETTINGS" "$BACKUP" <<'PY'
import json, sys
p, b = sys.argv[1], sys.argv[2]
d = json.load(open(p, encoding="utf-8-sig")); old = json.load(open(b, encoding="utf-8-sig"))
defaults = {"DevBridge": False, "AutoLoadSlot": 0, "PhotoTour": False, "QuitAfterTour": False, "LayoutPath": ""}
for k, default in defaults.items():
    d[k] = old.get(k, default)
json.dump(d, open(p, "w", encoding="utf-8"), indent=2)
PY
    rm -f "$BACKUP"
fi
echo "stopped; settings restored"

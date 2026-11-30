#!/usr/bin/env bash
# Quit the game (without saving) and restore the settings hk-start.sh changed.
set -euo pipefail
source "$(dirname "$0")/hk-common.sh"
# Only stop what hk-start.sh started: it leaves the settings backup behind. Without it (hk-start.sh refused to run,
# e.g. because the user's own game was open, or this already ran) neither the game nor the settings are touched -
# restoring "defaults" here once emptied the user's LayoutPath and pointed their editor at the Mods folder.
if [[ ! -f "$BACKUP" ]]; then echo "no dev session of ours to stop (no settings backup): game and settings left alone"; exit 0; fi
if running; then
    "$(dirname "$0")/hk.sh" quit >/dev/null 2>&1 || taskkill.exe /IM hollow_knight.exe >/dev/null 2>&1 || true
    for _ in $(seq 1 30); do running || break; sleep 1; done
    running && { taskkill.exe /IM hollow_knight.exe /F >/dev/null 2>&1 || true; sleep 2; }
fi
if [[ -f "$BACKUP" ]]; then
    # The game rewrites the settings on quit: restore only the keys hk-start.sh changed.
    python3 -I - "$SETTINGS" "$BACKUP" <<'PY'
import json, sys
p, b = sys.argv[1], sys.argv[2]
d = json.load(open(p, encoding="utf-8-sig")); old = json.load(open(b, encoding="utf-8-sig"))
defaults = {"DevBridge": False, "AutoLoadSlot": 0, "PhotoTour": False, "QuitAfterTour": False}
for k, default in defaults.items():
    d[k] = old.get(k, default)
if "LayoutPath" in old: d["LayoutPath"] = old["LayoutPath"]   # never invent one: the editor finds the user's files through it
json.dump(d, open(p, "w", encoding="utf-8"), indent=2)
PY
    rm -f "$BACKUP"
fi
echo "stopped; settings restored"

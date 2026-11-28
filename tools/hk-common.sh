# Shared settings for the dev tools (sourced, not run).
SAVE_DIR="/mnt/c/Users/ma/AppData/LocalLow/Team Cherry/Hollow Knight"
SETTINGS="$SAVE_DIR/HelloHallownest.GlobalSettings.json"
BRIDGE="$SAVE_DIR/HelloHallownest_bridge"
MODLOG="$SAVE_DIR/ModLog.txt"
DOTNET="/mnt/c/Program Files/dotnet/dotnet.exe"
STEAM="/mnt/c/Program Files (x86)/Steam/steam.exe"
REPO="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
REPO_WIN="$(wslpath -w "$REPO")"
BACKUP="$SAVE_DIR/HelloHallownest.dev-settings-backup.json"   # outside the bridge folder (the bridge clears that)

# Read tasklist's whole output first (`tasklist | grep -q` + pipefail reports failure on a match).
running() { local out; out="$(tasklist.exe /FI "IMAGENAME eq ${1:-hollow_knight.exe}" 2>/dev/null || true)"; [[ "${out,,}" == *"${1:-hollow_knight.exe}"* ]]; }

build() {
    local out; out="$(cd "$REPO" && "$DOTNET" build -nologo 2>&1 || true)"
    echo "$out" | grep -E "error|warn|Installed|Build succeeded" | sort -u || true
    [[ "$out" == *"Build succeeded"* ]]
}

# set_options KEY=VALUE ... (JSON literals: true, 1, "text")
set_options() {
    python3 -I - "$SETTINGS" "$@" <<'PY'
import json, sys
p, pairs = sys.argv[1], sys.argv[2:]
d = json.load(open(p, encoding="utf-8-sig"))
for kv in pairs:
    k, v = kv.split("=", 1)
    d[k] = json.loads(v)
json.dump(d, open(p, "w", encoding="utf-8"), indent=2)
PY
}

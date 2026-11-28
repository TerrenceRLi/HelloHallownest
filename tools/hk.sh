#!/usr/bin/env bash
# Send commands to the running game through the dev bridge; prints the JSON results.
# Each argument is one command, e.g.:  tools/hk.sh state "find 3 11" "shot cave"
# Run `tools/hk.sh help` for the command list. TIMEOUT (seconds, default 15).
set -euo pipefail
source "$(dirname "$0")/hk-common.sh"
[[ $# -gt 0 ]] || { echo "usage: tools/hk.sh COMMAND [COMMAND ...]" >&2; exit 2; }
running || { echo "Hollow Knight is not running (tools/hk-start.sh)" >&2; exit 1; }

id="$(date +%s%N)"
printf '%s\n' "$@" > "$BRIDGE/cmd-$id.tmp"
mv "$BRIDGE/cmd-$id.tmp" "$BRIDGE/cmd-$id.txt"      # appear atomically
out="$BRIDGE/out-$id.json"
for _ in $(seq 1 $(( ${TIMEOUT:-15} * 10 ))); do
    if [[ -f "$out" ]]; then
        python3 -I - "$out" <<'PY'
import json, sys
for r in json.load(open(sys.argv[1], encoding="utf-8-sig")):
    res = r["result"] if isinstance(r["result"], dict) else {"result": r["result"]}
    items = res.pop("items", None)
    print(f"> {r['cmd']}: " + json.dumps(res, separators=(",", ":")))
    for it in items or []:
        print("   " + json.dumps(it, separators=(",", ":")))
PY
        rm -f "$out"
        exit 0
    fi
    sleep 0.1
done
rm -f "$BRIDGE/cmd-$id.txt"
echo "no reply within ${TIMEOUT:-15}s (game paused on a menu? bridge off?)" >&2
exit 1

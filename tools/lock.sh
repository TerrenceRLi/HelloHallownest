#!/usr/bin/env bash
# Shared-resource locks for agents working at the same time (see COORDINATION.md).
#   tools/lock.sh take NAME AGENT "why"   -> exit 0 = you hold it, 1 = someone else does (prints who)
#   tools/lock.sh release NAME AGENT      -> only the holder releases (exit 1 otherwise)
#   tools/lock.sh list                    -> who holds what
#   tools/lock.sh steal NAME AGENT "why"  -> take a lock older than STALE_HOURS (default 3): its holder crashed/left
# A lock is the folder locks/NAME (mkdir is atomic: two agents can't both create it) with holder.txt inside.
# Names: style-map, editor-edits, game, editor-publish, git, mod-build (add more in COORDINATION.md).
set -u
cd "$(dirname "$0")/.."
cmd="${1:-list}"; name="${2:-}"; agent="${3:-}"; why="${4:-}"
STALE_HOURS="${STALE_HOURS:-3}"
d="locks/$name"
info() { [ -f "$d/holder.txt" ] && cat "$d/holder.txt" || echo "(no holder.txt)"; }
case "$cmd" in
  take)
    [ -n "$name" ] && [ -n "$agent" ] || { echo "usage: take NAME AGENT why"; exit 2; }
    if mkdir "$d" 2>/dev/null; then
      printf 'holder: %s\nsince: %s\nepoch: %s\nwhy: %s\n' "$agent" "$(date '+%Y-%m-%d %H:%M:%S')" "$(date +%s)" "$why" > "$d/holder.txt"
      echo "took $name"; exit 0
    fi
    echo "BUSY $name:"; info; exit 1 ;;
  release)
    [ -d "$d" ] || { echo "$name isn't locked"; exit 0; }
    grep -q "^holder: $agent\$" "$d/holder.txt" 2>/dev/null || { echo "not yours:"; info; exit 1; }
    rm -rf "$d"; echo "released $name"; exit 0 ;;
  steal)
    [ -d "$d" ] || exec "$0" take "$name" "$agent" "$why"
    e=$(grep '^epoch:' "$d/holder.txt" 2>/dev/null | cut -d' ' -f2); now=$(date +%s)
    if [ -n "$e" ] && [ $(( now - e )) -lt $(( STALE_HOURS * 3600 )) ]; then echo "not stale yet:"; info; exit 1; fi
    echo "stealing stale $name from:"; info; rm -rf "$d"; exec "$0" take "$name" "$agent" "$why (stolen, stale)" ;;
  list)
    found=0; for x in locks/*/; do [ -d "$x" ] || continue; found=1; echo "== $(basename "$x")"; cat "$x/holder.txt" 2>/dev/null; done
    [ $found = 1 ] || echo "no locks held" ;;
  *) echo "commands: take | release | list | steal"; exit 2 ;;
esac

#!/usr/bin/env bash
# Copies the agent skill from this repo (the main version) to where each agent reads it,
# in the Hollow Knight game folder: Claude Code, Codex and Antigravity.
set -euo pipefail
REPO="$(cd "$(dirname "$0")/.." && pwd)"
GAME="/mnt/c/Program Files (x86)/Steam/steamapps/common/Hollow Knight"
SRC="$REPO/skill/hollow-knight-modding"
for dir in .claude/skills .agents/skills .codex/skills; do
    dest="$GAME/$dir/hollow-knight-modding"
    rm -rf "$dest"
    mkdir -p "$GAME/$dir"
    cp -r "$SRC" "$dest"
    echo "synced -> $dir/hollow-knight-modding"
done

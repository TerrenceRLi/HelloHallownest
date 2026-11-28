#!/usr/bin/env bash
# Survey a rectangle with the free-look camera; the game tiles the views into one contact sheet
# (HUD hidden). Rows go from high y (top) to low y; columns from low x to high x.
# Usage: tools/hk-survey.sh NAME X0 Y0 X1 Y1 [STEP=6] [ZOOM=1]   -> prints the sheet's path
set -euo pipefail
[[ $# -ge 5 ]] || { echo "usage: tools/hk-survey.sh NAME X0 Y0 X1 Y1 [STEP] [ZOOM]" >&2; exit 2; }
TIMEOUT="${TIMEOUT:-120}" "$(dirname "$0")/hk.sh" "survey $*"

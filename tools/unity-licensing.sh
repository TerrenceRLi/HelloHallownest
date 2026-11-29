#!/usr/bin/env bash
# tools/unity-licensing.sh start|stop
# Runs a copy of Unity Hub's licensing helper (1.19) on the named pipe Unity 2020.2.2 asks for, so batch builds
# are licensed. Needed because Unity 2020.2's bundled helper (1.6.1) can't use current licences and the
# Microsoft Store Hub's helper fails Unity's signature check from its WindowsApps folder.
set -euo pipefail
DIR=/mnt/c/Users/ma/AppData/Local/HHUnityLicensing
PIPE="Unity-LicenseClient-$(cmd.exe /c 'echo %USERNAME%' 2>/dev/null | tr -d '\r')-2020.2.2"
PIDFILE="$DIR/pid"
case "${1:-}" in
  start)
    if [[ ! -f "$DIR/Unity.Licensing.Client.exe" ]]; then
      SRC=$(ls -d "/mnt/c/Program Files/WindowsApps/"UnityTechnologies.UnityHub_*/app/UnityLicensingClient_V1 2>/dev/null | tail -1)
      [[ -n "$SRC" ]] || { echo "Unity Hub's licensing helper not found" >&2; exit 1; }
      mkdir -p "$DIR"; cp -r "$SRC"/. "$DIR"/
    fi
    EXE=$(wslpath -w "$DIR/Unity.Licensing.Client.exe")
    pid=$(cd /mnt/c && powershell.exe -NoProfile -Command "(Start-Process -FilePath '$EXE' -ArgumentList '--namedPipe','$PIPE','--disable-auto-shutdown' -WindowStyle Hidden -PassThru).Id" | tr -d '\r')
    echo "$pid" > "$PIDFILE"
    python3 -I -c "import time; time.sleep(3)"
    echo "licensing helper $pid on $PIPE" ;;
  stop)
    [[ -f "$PIDFILE" ]] && { taskkill.exe /PID "$(cat "$PIDFILE")" /F >/dev/null 2>&1 || true; rm -f "$PIDFILE"; } ;;
  *) echo "usage: $0 start|stop" >&2; exit 2 ;;
esac

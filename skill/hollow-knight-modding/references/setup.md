# Setup, versions, logs and saves

## Game version (most common crash)

| Build | Unity | Modding API |
|---|---|---|
| 1.5.12620 (Steam default since 2025) | 6000.0.61 | not supported (only open PRs on hk-modding/api) |
| 1.5.78.11833 (Steam beta branch) | 2020.2.2 | v77 (current) |

Symptom of the mismatch: crash right after `Begin MonoManager ReloadAssembly` in `Player.log`, no
`ModLog.txt`. Check: `strings -el Managed/Assembly-CSharp.dll.v | grep -m1 '^1\.5\.'` and the engine line
in `Player.log`. Fix: Steam > Hollow Knight > Properties > Betas > `1.5.78.11833`, then reinstall the API in
Lumafly. If Lumafly's vanilla backup `Assembly-CSharp.dll.v` is from the other version, move it aside
first so Lumafly makes a fresh one.

## Paths (this machine)

- Game: `C:\Program Files (x86)\Steam\steamapps\common\Hollow Knight\` (WSL: `/mnt/c/Program Files (x86)/...`)
- Managed DLLs + mods: `hollow_knight_Data\Managed\` and `...\Managed\Mods\<ModName>\`
- Disabled mods: `Managed\Mods\Disabled\` (Lumafly's toggle moves folders here)
- Lumafly: `C:\Users\ma\OneDrive\Desktop\Lumafly.exe`; data in `%APPDATA%\HKModInstaller\`
  (`Modlinks.xml` = full catalog, `InstalledMods.json`, `ModInstaller.log`)
- Logs: `%USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\ModLog.txt` (mods) and `Player.log`
  (Unity; crashes, exceptions). Crash dumps: `%LOCALAPPDATA%\Temp\Team Cherry\Hollow Knight\Crashes\`.
- Mod settings: `<ModClassName>.GlobalSettings.json` in the same LocalLow folder. Edit only while the
  game is closed - the game rewrites them on quit.

## Modding API (via Lumafly)

Lumafly's Mods tab, bottom of the left sidebar: "Toggle API" installs it (label becomes "Disable API").
The API replaces `Assembly-CSharp.dll`, `mscorlib.dll` and adds `MMHOOK_*.dll`, `MonoMod.*`. Verify against
the release zip's SHA256 (also listed in Lumafly's `ApiLinks.xml`).

## Project template (net472, SDK-style)

- Build with the Windows SDK from WSL: `"/mnt/c/Program Files/dotnet/dotnet.exe" build` (no dotnet in WSL).
- Reference game DLLs with `<Private>false</Private>` from `$(HollowKnightRefs)` = the Managed folder:
  `Assembly-CSharp`, `MMHOOK_Assembly-CSharp`, `PlayMaker`, `UnityEngine`, `UnityEngine.CoreModule`, and
  per feature `UnityEngine.UI`, `UIModule`, `TextRenderingModule`, `InputLegacyModule`, `Physics2DModule`,
  `SpriteMaskModule`, `ImageConversionModule` (EncodeToPNG), `ScreenCaptureModule`, `Newtonsoft.Json`,
  `MonoMod.RuntimeDetour`/`MonoMod.Utils`/`Mono.Cecil` (IL hooks), and mod DLLs from `Mods\<Mod>\`.
  A "type has been forwarded to assembly X" error names the module DLL to add.
- `Microsoft.NETFramework.ReferenceAssemblies` package so net472 builds without the developer pack.
- Post-build target copying `$(TargetPath)` + `.pdb` (+ data files) into `Mods\<Name>\`.
- Name clashes: the game has global `SceneManager`, `Bounds` (PlayMaker actions) etc. Alias:
  `using USceneManager = UnityEngine.SceneManagement.SceneManager;`. Avoid `using System;` next to
  `UnityEngine` (`Object` becomes ambiguous) - write `System.Math` etc.

## Launching from WSL

`"/mnt/c/Program Files (x86)/Steam/steam.exe" -applaunch 367520` (uses the selected beta branch).
`cmd.exe /c start steam://...` did not work reliably. Detect the process with
`out=$(tasklist.exe /FI "IMAGENAME eq hollow_knight.exe")` then match - never `tasklist | grep -q` under
`set -o pipefail` (grep exits early -> SIGPIPE -> reports "not running").

## Saves

`user1.dat` (slot 1) + `user1_1.5.78.11833.dat` (same content) + `.bak1` (previous save) and
`user1.modded.json` (mod save data). Format: .NET BinaryFormatter string record -> base64 -> AES-ECB with
key `UKu52ePUBwetZ9wNX88o54dnfKRu0T1l`, PKCS7 -> JSON (`playerData.geo`, `health`, `soulLimited`,
`sceneData.persistentBoolItems`...). Python `cryptography` is available in WSL; decoder: find bytes
`06 01 00 00 00`, read the 7-bit length prefix, base64-decode, AES-ECB decrypt, strip padding.
Restore = copy a good copy over both `.dat` files with the game closed (keep the bad ones renamed).

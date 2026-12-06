#!/usr/bin/env python3
"""Per-sprite context from the room exports, for the identity study (identity/README.md).
   python3 tools/identity/context.py  ->  identity/data/sprite-context.json, identity/data/rooms.json
For every sprite: how often and where it is used (room, style, sub-area), depth (z: <0 foreground, ~0 play layer,
>0 background), whether it has solid colliders / triggers, FSMs (breakables, levers...), the names of its parent objects
(prefab names like 'mines_rocks_06', 'Black Egg Temple'), drawn size in world units, rotations, tints.
Styles follow Library.StyleOf in the editor; sub-areas come from identity/areas.json (agreed in identity/DISCUSSION.md)."""
import json, os, re, collections, statistics
E = "/mnt/c/Users/ma/AppData/LocalLow/Team Cherry/Hollow Knight/HelloHallownest_export"
REPO = os.path.join(os.path.dirname(__file__), "..", "..")
OUT = os.path.join(REPO, "identity", "data")

MANTIS = {"Fungus2_14", "Fungus2_15", "Fungus2_31"}
ISMA = {"Waterways_13", "Waterways_14"}
ABYSS = {"Abyss_06_Core", "Abyss_08", "Abyss_09", "Abyss_10", "Abyss_12", "Abyss_15", "Abyss_16", "Abyss_Lighthouse_room"}
CITY = {"CITY", "SOUL_SOCIETY", "LURIENS_TOWER", "LOVE_TOWER", "MAGE_TOWER", "KINGS_STATION"}
RIGHT_CITY = {"Ruins2_01", "Ruins2_01_b", "Ruins2_Watcher_Room", "Ruins2_03", "Ruins2_03b", "Ruins_Bathhouse", "Ruins2_04", "Ruins_Elevator",
              "Ruins2_10b", "Ruins_House_01", "Ruins_House_02", "Ruins_House_03", "Ruins2_05", "Ruins2_06", "Ruins2_07", "Ruins2_08", "Ruins2_09", "Ruins2_11", "Ruins2_11_b"}
OTHER = {"ROYAL_GARDENS", "ROYAL_QUARTER", "MONOMON_ARCHIVE", "WASTES", "QUEENS_STATION", "DEEPNEST", "DEEPNEST_EAST", "BEASTS_DEN", "WATERWAYS",
         "ACID_LAKE", "ABYSS", "HIVE", "BONE_FOREST", "COLOSSEUM", "OUTSKIRTS", "WHITE_PALACE", "GODS_GLORY", "GODSEEKER_WASTE", "DREAM_WORLD"} | CITY

def style_of(room, zone):  # port of Library.StyleOf (editor) - keep in step
    z = zone or ""
    if z in ("FOG_CANYON", "MONOMON_ARCHIVE") or room.startswith("Fungus3_archive"): return "Fog Canyon"
    if z == "MINES" or room.startswith("Mines_"): return "Crystal Peak"
    if z == "RESTING_GROUNDS" or room.startswith("RestingGrounds_"): return "Resting Grounds"
    if z == "ROYAL_GARDENS" or room == "Room_Queen": return "Greenpath"
    if z in CITY or room.startswith("Ruins") or room == "Room_nailsmith":
        return "Right City" if room in RIGHT_CITY or room.startswith("Ruins2_") or room.startswith("Ruins_House") else "Left City"
    if room in MANTIS: return "Mantis Village"
    if z in ("WASTES", "QUEENS_STATION") or room.startswith("Fungus2_") and z != "DEEPNEST": return "Fungal Wastes"
    if room in ISMA: return "Isma's Grove"
    if room in ("Abyss_01", "Abyss_02"): return "Ancient Basin"
    if z in ("WATERWAYS", "ACID_LAKE") or room.startswith("Waterways_") or room == "GG_Pipeway": return "Royal Waterways"
    if z in ("OUTSKIRTS", "DEEPNEST_EAST", "COLOSSEUM") or room.startswith("Deepnest_East") or room in ("Room_Wyrm", "Room_nailmaster_03", "Room_Colosseum_01"): return "Kingdom's Edge"
    if z == "HIVE" or room.startswith("Hive_"): return "The Hive"
    if z in ("DEEPNEST", "BEASTS_DEN") or room.startswith("Deepnest_") and z != "ROYAL_GARDENS" or room in ("Room_Mask_Maker", "Room_spider_small"): return "Deepnest"
    if room in ABYSS: return "Abyss"
    if z == "ABYSS" or room.startswith("Abyss_"): return "Ancient Basin"
    if room.startswith("Fungus3_"): return None
    if z in OTHER or room.startswith("Ruins") or room == "Room_nailsmith": return None
    if room in ("Room_nailmaster_02", "Room_Slug_Shrine") or room.startswith("Fungus1_") and room != "Fungus1_28": return "Greenpath"
    if room.startswith(("Crossroads", "Cliffs", "Tutorial", "Room_", "Grimm_")) or room in ("Town", "Fungus1_28"): return "Crossroads"
    return None

def main():
    os.makedirs(OUT, exist_ok=True)
    areas = {}
    ap = os.path.join(REPO, "identity", "areas.json")
    if os.path.exists(ap):
        for a in json.load(open(ap))["areas"]:
            for r in a["rooms"]: areas[r] = a["name"]
    S = collections.defaultdict(lambda: {"uses": 0, "rooms": collections.Counter(), "styles": collections.Counter(), "areas": collections.Counter(),
                                         "z": [], "size": [], "rot": set(), "parents": collections.Counter(), "solid": 0, "trigger": 0,
                                         "fsms": collections.Counter(), "tags": collections.Counter(), "layers": collections.Counter(),
                                         "tinted": 0, "hidden": 0, "flip": 0, "ex": []})
    rooms = {}
    for room in sorted(os.listdir(E)):
        p = os.path.join(E, room, "scene.json")
        if not os.path.exists(p): continue
        d = json.load(open(p, encoding="utf-8"))
        zone = d.get("mapZone"); st = style_of(room, zone); area = areas.get(room)
        rooms[room] = {"zone": zone, "style": st, "area": area, "size": d.get("sceneSize")}
        byPath = {o["path"]: o for o in d["objects"]}
        for o in d["objects"]:
            r = o.get("renderer") or {}
            sp = r.get("sprite")
            if not sp or r.get("kind") != "SpriteRenderer": continue
            s = S[sp]; s["uses"] += 1; s["rooms"][room] += 1; s["styles"][st or "-"] += 1; s["areas"][area or "-"] += 1
            s["z"].append(r.get("z", o["pos"][2]))
            rc = r.get("rect")
            if rc: s["size"].append((round(rc[2] - rc[0], 2), round(rc[3] - rc[1], 2)))
            if rc and o.get("active", True) and r.get("enabled", True) and len(s["ex"]) < 40 and all(e[0] != room for e in s["ex"][-1:]):
                s["ex"].append((room, [round(v, 2) for v in rc]))
            s["rot"].add(round(o.get("rot", 0)) % 360)
            if o["scale"][0] < 0 or o["scale"][1] < 0: s["flip"] += 1
            # parent chain names without "(1)" copy numbers - prefab / group names say what the object is
            parts = o["path"].split("/")[:-1]
            for q in parts[-3:]:
                s["parents"][re.sub(r"\s*\(\d+\)$", "", q)] += 1
            for c in o.get("colliders", []):
                if c.get("isTrigger"): s["trigger"] += 1
                else: s["solid"] += 1
            # FSMs on the object or its parents (breakables, levers, doors)
            chain = ["/".join(o["path"].split("/")[:i]) for i in range(len(o["path"].split("/")), 0, -1)]
            for cp in chain[:3]:
                for f in (byPath.get(cp) or {}).get("fsms", []):
                    s["fsms"][f if isinstance(f, str) else f.get("name", "?")] += 1
            for t in o.get("tags", []): s["tags"][t] += 1
            s["layers"][r.get("sortingLayer", "?")] += 1
            col = r.get("color") or [1, 1, 1, 1]
            if any(abs(c - 1) > 0.02 for c in col[:3]): s["tinted"] += 1
            if not o.get("active", True) or not r.get("enabled", True) or col[3] < 0.02: s["hidden"] += 1
    out = {}
    for sp, s in S.items():
        z = s["z"]; sz = s["size"]
        out[sp] = {"uses": s["uses"], "styles": dict(s["styles"].most_common()), "areas": dict(s["areas"].most_common()),
                   "rooms": dict(s["rooms"].most_common(12)), "nRooms": len(s["rooms"]),
                   "z": [round(min(z), 2), round(statistics.median(z), 2), round(max(z), 2)],
                   "depth": "foreground" if statistics.median(z) < -0.5 else "play layer" if statistics.median(z) <= 0.6 else "background",
                   "size": [round(statistics.median(a for a, b in sz), 2), round(statistics.median(b for a, b in sz), 2)] if sz else None,
                   "rotations": len(s["rot"]), "flipped": s["flip"], "parents": dict(s["parents"].most_common(8)),
                   "solid": s["solid"], "trigger": s["trigger"], "fsms": dict(s["fsms"].most_common(6)), "tags": dict(s["tags"].most_common(5)),
                   "sortingLayers": dict(s["layers"]), "tinted": s["tinted"], "hiddenUses": s["hidden"], "examples": s["ex"][:6]}
    json.dump(out, open(os.path.join(OUT, "sprite-context.json"), "w"), indent=0, sort_keys=True)
    json.dump(rooms, open(os.path.join(OUT, "rooms.json"), "w"), indent=1, sort_keys=True)
    print(len(out), "sprites,", len(rooms), "rooms")
main()

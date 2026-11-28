using System.Collections.Generic;
using System.Linq;
using Modding;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace HelloHallownest
{
    // A door on the big King's Pass platform that leads to an empty copy of Sly's shop.
    //
    // There is no real "new room": we reuse Sly's room (Room_shop) and change it only when the
    // player arrives through our door.
    //  - Door: a copy of Salubra's charm shop door (always open, unlike the Dirtmouth doors, which
    //    are locked until you rescue Sly / open the town buildings).
    //  - Going in:  the copied door asks to go to Salubra's shop; we redirect it to Room_shop[left1].
    //  - In the room: remove Sly and his shop.
    //  - Going out: Room_shop's exit normally leads to Town[door_sly]; we redirect it back to our door.
    // Redirects use GameManager.BeginSceneTransition, the same hook ItemChanger uses for transition
    // overrides. Gate names from RandomizerMod's transitions.json.
    public class SecretRoom
    {
        public const string DoorScene = "Tutorial_01";
        public const string DoorName = "door_hellohallownest";   // our gate's name (used as the return entry point)

        public const string RoomScene = "Room_shop";
        public const string RoomEntryGate = "left1";

        private const string DoorSourceScene = "Crossroads_04";
        private const string DoorOrigTarget = "Room_Charm_Shop";   // where Salubra's door normally leads
        private const string RoomOrigExitTarget = "Town";          // where Sly's room normally leads

        // Gates are sometimes at the scene root and sometimes under "_Transition Gates";
        // ask for both, the API just warns about the one that doesn't exist.
        private static readonly string[] DoorSourcePaths = { "door_charmshop", "_Transition Gates/door_charmshop" };

        // "_NPCs" holds Sly and his "SHOP" interaction; "Shop Menu" is the shop UI.
        // (Removing only "Sly Shop" left the SHOP prompt behind.)
        private static readonly string[] ObjectsToRemove = { "_NPCs", "Shop Menu", "Sly", "Sly Shop" };

        public static IEnumerable<(string, string)> PreloadNames => DoorSourcePaths.Select(p => (DoorSourceScene, p));

        private readonly GameObject doorTemplate;
        private readonly Loggable log;
        private readonly Sprite doorSprite;

        // True from the moment the player uses our door until they arrive anywhere other than the room.
        public bool InSecretRoom { get; private set; }

        public bool Ready => doorTemplate != null;

        public SecretRoom(Dictionary<string, Dictionary<string, GameObject>> preloaded, Loggable log)
        {
            this.log = log;
            if (preloaded.TryGetValue(DoorSourceScene, out var objects))
                foreach (var path in DoorSourcePaths)
                    if (objects.TryGetValue(path, out var go) && go != null) { doorTemplate = go; log.Log($"Door template: {DoorSourceScene}/{path}"); break; }

            if (doorTemplate == null)
            {
                log.LogWarn($"Door not found in {DoorSourceScene}; secret room disabled");
                return;
            }

            LogDoorDiagnostics(doorTemplate);
            doorSprite = MakeDoorSprite();
        }

        // ---------- King's Pass side ----------

        // Places the door standing on top of `platformTop` (world y), centered at `x`.
        public void PlaceDoor(float x, float platformTop)
        {
            if (!Ready) return;

            GameObject door = Object.Instantiate(doorTemplate);
            door.name = DoorName;   // must be set before activation: the entry point is found by name
            door.SetActive(true);

            // Stand the door's trigger area on the platform.
            Physics2D.SyncTransforms();
            float bottomOffset = 0f;
            var col = door.GetComponentInChildren<Collider2D>();
            if (col != null)
                bottomOffset = door.transform.position.y - col.bounds.min.y;
            door.transform.position = new Vector3(x, platformTop + bottomOffset, door.transform.position.z);

            // Simple visible doorway behind the (invisible) door trigger: 2 x 3 units.
            var visual = new GameObject("HelloHallownest Door Visual");   // new objects go into the active room
            visual.transform.position = new Vector3(x, platformTop + 1.5f, 0.1f);
            visual.AddComponent<SpriteRenderer>().sprite = doorSprite;

            log.Log($"Placed door at ({x:F1}, {platformTop:F1}); trigger={(col ? col.bounds.size.ToString() : "none")}");
        }

        // ---------- Transitions ----------

        // Call from an On.GameManager.BeginSceneTransition hook, before orig.
        public void RedirectTransition(string fromScene, GameManager.SceneLoadInfo info)
        {
            if (!Ready) return;

            if (fromScene == DoorScene && info.SceneName == DoorOrigTarget)
            {
                log.Log($"Door used: {info.SceneName}[{info.EntryGateName}] -> {RoomScene}[{RoomEntryGate}]");
                info.SceneName = RoomScene;
                info.EntryGateName = RoomEntryGate;
                InSecretRoom = true;
            }
            else if (InSecretRoom && fromScene == RoomScene && info.SceneName == RoomOrigExitTarget)
            {
                log.Log($"Leaving secret room: {info.SceneName}[{info.EntryGateName}] -> {DoorScene}[{DoorName}]");
                info.SceneName = DoorScene;
                info.EntryGateName = DoorName;
            }
        }

        // Call from activeSceneChanged.
        public void OnSceneChanged(Scene to)
        {
            if (to.name != RoomScene)
            {
                InSecretRoom = false;   // arrived anywhere else: back to normal
                return;
            }
            if (!InSecretRoom)
                return;                 // the real Sly's shop, entered from Dirtmouth: leave it alone

            // Empty the room. Search inactive objects too (Sly may be hidden depending on save progress).
            var roots = to.GetRootGameObjects();
            log.Log("Secret room objects: " + string.Join(", ", roots.Select(r => r.name)));
            foreach (var group in roots.Where(r => r.name == "_NPCs"))
                log.Log("_NPCs contains: " + string.Join(", ", group.GetComponentsInChildren<Transform>(true)
                                                                  .Where(t => t != group.transform).Select(t => t.name)));
            foreach (var name in ObjectsToRemove)
            {
                var found = roots.SelectMany(r => r.GetComponentsInChildren<Transform>(true))
                                 .Where(t => t.name == name).Select(t => t.gameObject).ToList();
                foreach (var go in found)
                    Object.Destroy(go);
                log.Log(found.Count > 0 ? $"Removed '{name}' x{found.Count}" : $"'{name}' not found");
            }
        }

        // ---------- Helpers ----------

        private void LogDoorDiagnostics(GameObject door)
        {
            var comps = door.GetComponentsInChildren<Component>(true).Select(c => c.GetType().Name).Distinct();
            log.Log("Door components: " + string.Join(", ", comps));
            foreach (var fsm in door.GetComponentsInChildren<PlayMakerFSM>(true))
                log.Log($"Door FSM '{fsm.FsmName}' states: " + string.Join(", ", fsm.FsmStates.Select(s => s.Name)));
            var tp = door.GetComponentInChildren<TransitionPoint>(true);
            if (tp != null)
                log.Log($"Door TransitionPoint: isADoor={tp.isADoor}, target={tp.targetScene}[{tp.entryPoint}]");
        }

        // A 2x3-unit doorway: dark arched opening inside a lighter frame.
        private static Sprite MakeDoorSprite()
        {
            const int w = 40, h = 60, ppu = 20, frame = 4;
            var tex = new Texture2D(w, h) { filterMode = FilterMode.Point };
            var clear = new Color(0, 0, 0, 0);
            var frameCol = new Color(0.85f, 0.78f, 0.62f);   // light frame: readable against dark rock
            var inside = new Color(0.12f, 0.10f, 0.09f);
            float cx = (w - 1) / 2f, archY = h - w / 2f;   // semicircle top of radius w/2

            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float r = y > archY ? Mathf.Sqrt((x - cx) * (x - cx) + (y - archY) * (y - archY)) : Mathf.Abs(x - cx);
                float outer = w / 2f, inner = outer - frame;
                tex.SetPixel(x, y, r > outer ? clear : r > inner ? frameCol : inside);
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
        }
    }
}

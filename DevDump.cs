using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;
using USceneManager = UnityEngine.SceneManagement.SceneManager;

namespace HelloHallownest
{
    // Developer tool: while the API preloads at startup, inspects whole rooms and writes what it
    // finds (object paths, positions, colliders, camera zones, component fields) to
    //   %USERPROFILE%\AppData\LocalLow\Team Cherry\Hollow Knight\HelloHallownest_dump.txt
    // Used to plan room edits without guessing. Off unless Enabled is true (it slows startup,
    // because whole rooms are loaded instead of single objects).
    internal static class DevDump
    {
        public static bool Enabled = false;   // set true and rebuild to re-scan
        public static bool SecondPass = true;   // geometry pass for the hidden cave (King's Pass only)

        // King's Pass region of interest: around the start (Knight arrives at ~(35.5, 11.4)) and to its left.
        private static readonly Rect Region = new(0f, 0f, 48f, 32f);

        private static string[] Scenes => SecondPass ? new[] { "Tutorial_01" } : new[] { "Tutorial_01", "Cliffs_01", "Crossroads_21" };

        private static readonly StringBuilder Out = new();

        public static (string, Func<IEnumerator>)[] Hooks =>
            Enabled ? Scenes.Select(s => (s, (Func<IEnumerator>)(() => DumpScene(s)))).ToArray()
                    : Array.Empty<(string, Func<IEnumerator>)>();

        private static IEnumerator DumpScene(string sceneName)
        {
            yield return null;   // let the scene finish Awake/Start
            try
            {
                var scene = USceneManager.GetSceneByName(sceneName);
                var all = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).ToList();
                Out.AppendLine($"################ {sceneName}: {all.Count} objects");
                Out.AppendLine("Roots: " + string.Join(", ", scene.GetRootGameObjects().Select(r => r.name)));

                if (sceneName == "Tutorial_01")
                    DumpKingsPass(all);
                else
                    DumpBreakables(all);
            }
            catch (Exception e)
            {
                Out.AppendLine($"!! dump of {sceneName} failed: {e}");
            }
            Write();
        }

        // Second pass: geometry from transforms (objects are inactive while preloading, so
        // Collider2D.bounds are empty). Left edge of King's Pass, around the geo-rock room.
        private static readonly Rect LeftRegion = new(-12f, 0f, 30f, 26f);

        private static void DumpKingsPassGeometry(List<Transform> all)
        {
            Out.AppendLine("== [geometry] all colliders with points/rect in x[-12..18] y[0..26]");
            foreach (var c in all.SelectMany(t => t.GetComponents<Collider2D>()))
            {
                var pts = WorldPoints(c);
                if (pts == null || !pts.Any(p => LeftRegion.Contains(p))) continue;
                Out.AppendLine($"  {Path(c.transform)} {c.GetType().Name} layer={LayerMask.LayerToName(c.gameObject.layer)} trigger={c.isTrigger} enabled={c.enabled}");
                Out.AppendLine($"    ({pts.Length} pts) " + string.Join(" ", pts.Take(120).Select(p => $"({p.x:F1},{p.y:F1})")) + (pts.Length > 120 ? " ..." : ""));
            }

            Out.AppendLine("== [geometry] TileMap children");
            foreach (var t in all.Where(t => t.parent != null && (t.parent.name == "TileMap" || Path(t).StartsWith("TileMap/"))).Take(60))
                Out.AppendLine($"  {Path(t)} @ {V(t.position)} [{Comps(t)}]");

            foreach (var name in new[] { "black_wall", "roof colliders", "_Props/Chest", "_Props/Geo Rock 3", "mask_container", "Secret Sound Region", "Secret Sound Region (1)" })
            {
                var root = all.FirstOrDefault(t => Path(t) == name);
                Out.AppendLine($"== [object] {name}: {(root == null ? "NOT FOUND" : "")}");
                if (root == null) continue;
                foreach (var d in root.GetComponentsInChildren<Transform>(true))
                {
                    Out.AppendLine($"  {Path(d)} @ {V(d.position)} scale={V(d.lossyScale)} activeSelf={d.gameObject.activeSelf} [{Comps(d)}]");
                    foreach (var r in d.GetComponents<SpriteRenderer>())
                        Out.AppendLine($"     sprite={(r.sprite ? r.sprite.name : "none")} color={r.color} bounds={B(r.bounds)} sort={r.sortingLayerName}/{r.sortingOrder}");
                    foreach (var f in d.GetComponents<PlayMakerFSM>())
                    {
                        Out.AppendLine($"     FSM '{f.FsmName}'");
                        foreach (var s in f.FsmStates)
                            Out.AppendLine($"       {s.Name}: " + string.Join(", ", s.Actions.Select(a => a.GetType().Name)) +
                                           " -> " + string.Join(", ", s.Transitions.Select(tr => $"{tr.EventName}=>{tr.ToState}")));
                        Out.AppendLine("       vars: " + string.Join(", ", f.FsmVariables.GetAllNamedVariables().Select(v => $"{v.Name}={v.RawValue}")));
                    }
                    var pbi = d.GetComponent("PersistentBoolItem");
                    if (pbi != null) Out.AppendLine("     PBI " + Fields(pbi));
                }
            }
        }

        private static Vector2[] WorldPoints(Collider2D c)
        {
            var t = c.transform;
            switch (c)
            {
                case PolygonCollider2D p:
                    return Enumerable.Range(0, p.pathCount).SelectMany(i => p.GetPath(i)).Select(v => (Vector2)t.TransformPoint(v + p.offset)).ToArray();
                case EdgeCollider2D e:
                    return e.points.Select(v => (Vector2)t.TransformPoint(v + e.offset)).ToArray();
                case BoxCollider2D b:
                    var h = b.size / 2;
                    return new[] { new Vector2(-h.x, -h.y), new Vector2(h.x, -h.y), new Vector2(h.x, h.y), new Vector2(-h.x, h.y) }
                           .Select(v => (Vector2)t.TransformPoint(v + b.offset)).ToArray();
                default:
                    return null;
            }
        }

        private static void DumpKingsPass(List<Transform> all)
        {
            if (SecondPass) { DumpKingsPassGeometry(all); return; }

            Out.AppendLine("== _Props and anything named Geo/Chest/Rock/Wall/Mask/Secret/Break (in region)");
            foreach (var t in all.Where(t => Path(t).StartsWith("_Props/") ||
                                             new[] { "Geo", "Chest", "Wall", "Mask", "Secret", "Break" }.Any(k => t.name.Contains(k))))
                if (In(t.position)) Out.AppendLine($"  {Path(t)} @ {V(t.position)} active={t.gameObject.activeInHierarchy} comps=[{Comps(t)}]");

            Out.AppendLine("== Camera lock areas");
            foreach (var t in all.Where(t => t.GetComponent("CameraLockArea") != null))
            {
                var c = t.GetComponent<Collider2D>();
                Out.AppendLine($"  {Path(t)} @ {V(t.position)} trigger={(c ? B(c.bounds) : "none")}");
                Out.AppendLine("    " + Fields(t.GetComponent("CameraLockArea")));
            }

            Out.AppendLine("== Terrain colliders overlapping region");
            foreach (var c in all.SelectMany(t => t.GetComponents<Collider2D>()))
            {
                if (LayerMask.LayerToName(c.gameObject.layer) != "Terrain" || !Overlaps(c.bounds)) continue;
                Out.AppendLine($"  {Path(c.transform)} {c.GetType().Name} trigger={c.isTrigger} bounds={B(c.bounds)}");
                if (c is PolygonCollider2D poly)
                    for (int i = 0; i < poly.pathCount; i++)
                        Out.AppendLine($"    path{i} ({poly.GetPath(i).Length} pts): " + Pts(poly.transform, poly.offset, poly.GetPath(i)));
                else if (c is EdgeCollider2D edge)
                    Out.AppendLine($"    edge ({edge.points.Length} pts): " + Pts(edge.transform, edge.offset, edge.points));
            }

            Out.AppendLine("== Other colliders in region (non-terrain)");
            foreach (var c in all.SelectMany(t => t.GetComponents<Collider2D>()))
                if (LayerMask.LayerToName(c.gameObject.layer) != "Terrain" && Overlaps(c.bounds))
                    Out.AppendLine($"  {Path(c.transform)} {c.GetType().Name} layer={LayerMask.LayerToName(c.gameObject.layer)} trigger={c.isTrigger} bounds={B(c.bounds)}");

            Out.AppendLine("== Sprites overlapping region (scenery art)");
            foreach (var r in all.SelectMany(t => t.GetComponents<Renderer>()))
                if (Overlaps(r.bounds))
                    Out.AppendLine($"  {Path(r.transform)} {r.GetType().Name} z={r.transform.position.z:F2} bounds={B(r.bounds)} layer={r.sortingLayerName}/{r.sortingOrder}");

            Out.AppendLine("== Tilemap / scene size");
            foreach (var t in all.Where(t => t.GetComponent("tk2dTileMap") != null))
                Out.AppendLine("  " + Path(t) + ": " + Fields(t.GetComponent("tk2dTileMap"), "width", "height", "partitionSizeX", "partitionSizeY"));
            foreach (var t in all.Where(t => t.GetComponent("SceneManager") != null).Take(1))
                Out.AppendLine("  SceneManager: " + Fields(t.GetComponent("SceneManager")));
        }

        private static void DumpBreakables(List<Transform> all)
        {
            foreach (var t in all.Where(t => t.name.StartsWith("Breakable Wall") || t.name.StartsWith("Secret Mask")))
            {
                Out.AppendLine($"-- {Path(t)} @ {V(t.position)} scale={V(t.lossyScale)} active={t.gameObject.activeSelf}");
                foreach (var d in t.GetComponentsInChildren<Transform>(true))
                {
                    Out.AppendLine($"   {(d == t ? "." : Path(d).Substring(Path(t).Length + 1))}: [{Comps(d)}]");
                    foreach (var c in d.GetComponents<Collider2D>())
                        Out.AppendLine($"      {c.GetType().Name} layer={LayerMask.LayerToName(c.gameObject.layer)} trigger={c.isTrigger} bounds={B(c.bounds)}");
                    foreach (var r in d.GetComponents<Renderer>())
                        Out.AppendLine($"      {r.GetType().Name} bounds={B(r.bounds)}");
                    foreach (var f in d.GetComponents<PlayMakerFSM>())
                        Out.AppendLine($"      FSM '{f.FsmName}': " + string.Join(", ", f.FsmStates.Select(s => s.Name)));
                    var pbi = d.GetComponent("PersistentBoolItem");
                    if (pbi != null) Out.AppendLine("      PBI " + Fields(pbi));
                }
            }
        }

        // ---------- formatting ----------
        private static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
        private static string Comps(Transform t) => string.Join(",", t.GetComponents<Component>().Where(c => c != null).Select(c => c.GetType().Name));
        private static bool In(Vector3 p) => Region.Contains(new Vector2(p.x, p.y));
        private static bool Overlaps(Bounds b) => Region.Overlaps(new Rect(b.min.x, b.min.y, b.size.x, b.size.y));
        private static string V(Vector3 v) => $"({v.x:F2},{v.y:F2},{v.z:F2})";
        private static string B(Bounds b) => $"x[{b.min.x:F2}..{b.max.x:F2}] y[{b.min.y:F2}..{b.max.y:F2}]";
        private static string Pts(Transform t, Vector2 offset, Vector2[] pts) =>
            string.Join(" ", pts.Take(80).Select(p => { var w = t.TransformPoint(p + offset); return $"({w.x:F1},{w.y:F1})"; }))
            + (pts.Length > 80 ? " ..." : "");

        private static string Fields(Component c, params string[] only)
        {
            if (c == null) return "null";
            var fs = c.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                      .Where(f => only.Length == 0 || only.Contains(f.Name));
            return string.Join("; ", fs.Select(f =>
            {
                object v; try { v = f.GetValue(c); } catch { v = "?"; }
                if (v != null && !(v is string) && !(v is ValueType) && !(v is UnityEngine.Object) && v.GetType().IsClass)
                    v = string.Join(",", v.GetType().GetFields().Select(g => $"{g.Name}={g.GetValue(v)}"));
                return $"{f.Name}={v}";
            }));
        }

        private static void Write()
        {
            try { File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath, "HelloHallownest_dump.txt"), Out.ToString()); }
            catch (Exception e) { Modding.Logger.Log("[HelloHallownest] dump write failed: " + e); }
        }
    }
}

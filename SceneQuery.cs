using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Small helpers for finding and describing objects in the live scene.
    public static class SceneQuery
    {
        // "Root/Child/Grandchild" in the given scene, including inactive objects. A leading "@id"
        // refers to an object created by the layout file.
        // Hierarchy path in a room: "root/child/grandchild". A segment "name#k" picks the k-th (0-based)
        // sibling with that name (see UniquePath); without it, every same-named sibling is tried in order.
        // "@id/..." starts at an object spawned by layout.json or the room editor.
        public static GameObject Find(UScene scene, string path)
        {
            if (string.IsNullOrEmpty(path)) return null;
            if (path.StartsWith("@"))
            {
                int s = path.IndexOf('/');
                string id = s < 0 ? path.Substring(1) : path.Substring(1, s - 1);
                var spawned = Layout.GetSpawned(id) ?? EditorEdits.GetSpawned(id);
                if (spawned == null || s < 0) return spawned;
                return Walk(new[] { spawned.transform }, path.Substring(s + 1).Split('/'), 0)?.gameObject;
            }
            var segs = path.Split('/');
            var found = Walk(scene.GetRootGameObjects().Select(g => g.transform).ToArray(), segs, 0, roots: true);
            // Fall back to DontDestroyOnLoad objects (the Knight, our canvases, ...).
            var hero = HeroController.instance;
            if (found == null && hero != null)
                found = Walk(hero.gameObject.scene.GetRootGameObjects().Select(g => g.transform).ToArray(), segs, 0, roots: true);
            return found?.gameObject;
        }

        // candidates: the roots (roots = true, matched against segs[i]) or the single start object whose
        // children are matched against segs[i].
        private static Transform Walk(Transform[] candidates, string[] segs, int i, bool roots = false)
        {
            if (!roots)
            {
                if (i >= segs.Length) return candidates[0];
                candidates = Enumerable.Range(0, candidates[0].childCount).Select(candidates[0].GetChild).ToArray();
            }
            string seg = segs[i];
            string name = seg;
            int index = -1;
            int hash = seg.LastIndexOf('#');
            if (hash > 0 && int.TryParse(seg.Substring(hash + 1), out int k) && !candidates.Any(c => c.name == seg))
            {
                name = seg.Substring(0, hash);
                index = k;
            }
            var matches = candidates.Where(c => c.name == name).ToList();
            if (index >= 0) matches = index < matches.Count ? new List<Transform> { matches[index] } : new List<Transform>();
            foreach (var m in matches)
            {
                if (i == segs.Length - 1) return m;
                var r = Walk(new[] { m }, segs, i + 1);
                if (r != null) return r;
            }
            return null;
        }

        // A unique-path lookup inside an object (for objects outside the room, e.g. preloaded copies).
        public static Transform FindIn(Transform start, string path) => Walk(new[] { start }, path.Split('/'), 0);

        // Like PathOf, but unambiguous: the k-th same-named sibling gets "#k" (k > 0).
        public static string UniquePath(Transform t)
        {
            int k = 0;
            if (t.parent != null)
            {
                for (int i = 0; i < t.GetSiblingIndex(); i++) if (t.parent.GetChild(i).name == t.name) k++;
            }
            else
            {
                foreach (var r in t.gameObject.scene.GetRootGameObjects())
                {
                    if (r.transform == t) break;
                    if (r.name == t.name) k++;
                }
            }
            string seg = k > 0 ? $"{t.name}#{k}" : t.name;
            return t.parent == null ? seg : UniquePath(t.parent) + "/" + seg;
        }

        public static string PathOf(Transform t) => t.parent == null ? t.name : PathOf(t.parent) + "/" + t.name;

        public static IEnumerable<GameObject> All(UScene scene) =>
            scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<Transform>(true)).Select(t => t.gameObject);

        // Union of the object's (and children's) renderer bounds, ignoring particle systems.
        public static Bounds? DrawnBounds(GameObject go)
        {
            Bounds? result = null;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                if (r.GetType().Name == "ParticleSystemRenderer" || r.bounds.size == Vector3.zero) continue;
                if (result is Bounds b) { b.Encapsulate(r.bounds); result = b; }
                else result = r.bounds;
            }
            return result;
        }

        public static Vector2[] WorldPoints(Collider2D c)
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
                case CircleCollider2D ci:
                    var cc = (Vector2)t.TransformPoint(ci.offset);
                    return new[] { cc + Vector2.left * ci.radius, cc + Vector2.right * ci.radius, cc + Vector2.up * ci.radius, cc + Vector2.down * ci.radius };
                default:
                    return new Vector2[0];
            }
        }

        public static float[] Rect(Bounds b) => new[] { R(b.min.x), R(b.min.y), R(b.max.x), R(b.max.y) };
        public static float R(float v) => Mathf.Round(v * 100f) / 100f;
    }
}

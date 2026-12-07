using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Modding;
using Newtonsoft.Json;
using UnityEngine;

namespace HelloHallownest
{
    // Dev: the game's painted world map -> HelloHallownest_export/map/ (the user, 2026-12-07: the editor's Object
    // Library shows the real in-game map with the rooms an object is used in highlighted).
    //   map.png  - every area's map art (full painted room sprites, as with the map and quill), rendered in one image
    //   map.json - { width, height, rooms: [{ name, area, x0, y0, x1, y1 }] } in map.png pixels (top-left origin);
    //              `name` is the map piece's object name, which is the room's scene name for room pieces
    //   tree.json - the map's object tree (names, components, active) for inspection
    // Everything it switches on, re-sprites or re-layers is put back afterwards.
    public static class DevMap
    {
        public static string Dir => Path.Combine(DevExport.Root, "map");

        public static IEnumerator Run(Loggable log, Action<object> done)
        {
            var gm = Resources.FindObjectsOfTypeAll<GameMap>().FirstOrDefault(g => g != null && g.gameObject.scene.IsValid());
            if (gm == null) { done(new { ok = false, error = "no GameMap in the loaded scenes (load a save first)" }); yield break; }
            Directory.CreateDirectory(Dir);
            File.WriteAllText(Path.Combine(Dir, "tree.json"), JsonConvert.SerializeObject(Tree(gm.transform, 0), Formatting.Indented));

            // the area roots: GameMap's public GameObject fields named area*
            var areas = typeof(GameMap).GetFields(BindingFlags.Public | BindingFlags.Instance)
                .Where(f => f.FieldType == typeof(GameObject) && f.Name.StartsWith("area"))
                .Select(f => (name: f.Name, go: f.GetValue(gm) as GameObject)).Where(a => a.go != null).ToList();

            int spare = Enumerable.Range(8, 24).Reverse().FirstOrDefault(l => string.IsNullOrEmpty(LayerMask.LayerToName(l)));
            if (spare == 0) spare = 31;
            var restoreActive = new List<(GameObject go, bool was)>();
            var restoreLayer = new List<(GameObject go, int was)>();
            var restoreSprite = new List<(SpriteRenderer r, Sprite was, bool enabled)>();
            var pieces = new List<(string name, string area, SpriteRenderer r)>();
            try
            {
                if (!gm.gameObject.activeSelf) { restoreActive.Add((gm.gameObject, false)); gm.gameObject.SetActive(true); }
                foreach (var (an, go) in areas)
                {
                    foreach (var t in go.GetComponentsInChildren<Transform>(true))
                        if (!t.gameObject.activeSelf) { restoreActive.Add((t.gameObject, false)); t.gameObject.SetActive(true); }
                    foreach (var r in go.GetComponentsInChildren<SpriteRenderer>(true))
                    {
                        var rough = r.GetComponent<RoughMapRoom>();
                        restoreSprite.Add((r, r.sprite, r.enabled));
                        if (rough != null && rough.fullSprite != null) r.sprite = rough.fullSprite;
                        r.enabled = r.sprite != null;
                        restoreLayer.Add((r.gameObject, r.gameObject.layer)); r.gameObject.layer = spare;
                        if (r.sprite != null) pieces.Add((r.gameObject.name, an, r));
                    }
                }
            }
            catch (Exception e) { log.LogWarn("exportmap: " + e); }
            yield return null;   // let the switched-on pieces update their bounds

            object result;
            try
            {
                var shown = pieces.Where(p => p.r != null && p.r.enabled && p.r.bounds.size.x > 0).ToList();
                var b = shown[0].r.bounds;
                foreach (var p in shown) b.Encapsulate(p.r.bounds);
                int W = 6000, H = Mathf.Max(1, Mathf.RoundToInt(W * b.size.y / b.size.x));
                if (H > 6000) { W = Mathf.RoundToInt(W * 6000f / H); H = 6000; }
                var camGo = new GameObject("HelloHallownest Map Camera");
                var cam = camGo.AddComponent<Camera>();
                cam.enabled = false; cam.orthographic = true; cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0, 0, 0, 0); cam.cullingMask = 1 << spare; cam.allowHDR = false; cam.allowMSAA = false;
                cam.transform.position = new Vector3(b.center.x, b.center.y, b.min.z - 10f); cam.transform.rotation = Quaternion.identity;
                cam.nearClipPlane = 0.01f; cam.farClipPlane = b.size.z + 20f;
                cam.orthographicSize = b.size.y / 2f; cam.aspect = b.size.x / b.size.y;
                var rt = RenderTexture.GetTemporary(W, H, 24, RenderTextureFormat.ARGB32);
                cam.targetTexture = rt; cam.Render();
                var prev = RenderTexture.active; RenderTexture.active = rt;
                var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
                RenderTexture.active = prev; cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt);
                File.WriteAllBytes(Path.Combine(Dir, "map.png"), tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex); UnityEngine.Object.Destroy(camGo);
                float sx = W / b.size.x, sy = H / b.size.y;
                var rooms = shown.Select(p => new
                {
                    name = p.name, area = p.area, sprite = p.r.sprite.name,
                    x0 = Mathf.RoundToInt((p.r.bounds.min.x - b.min.x) * sx), x1 = Mathf.RoundToInt((p.r.bounds.max.x - b.min.x) * sx),
                    y0 = Mathf.RoundToInt((b.max.y - p.r.bounds.max.y) * sy), y1 = Mathf.RoundToInt((b.max.y - p.r.bounds.min.y) * sy),
                }).ToList();
                File.WriteAllText(Path.Combine(Dir, "map.json"), JsonConvert.SerializeObject(new { width = W, height = H, rooms }, Formatting.Indented));
                result = new { ok = true, width = W, height = H, pieces = rooms.Count, areas = areas.Count };
            }
            catch (Exception e) { result = new { ok = false, error = e.ToString() }; }
            finally
            {
                foreach (var (r, was, en) in restoreSprite) if (r != null) { r.sprite = was; r.enabled = en; }
                foreach (var (go, was) in restoreLayer) if (go != null) go.layer = was;
                foreach (var (go, was) in Enumerable.Reverse(restoreActive)) if (go != null) go.SetActive(was);
            }
            log.Log("exportmap: " + JsonConvert.SerializeObject(result));
            done(result);
        }

        static object Tree(Transform t, int depth) => new
        {
            name = t.name, active = t.gameObject.activeSelf,
            comps = t.GetComponents<Component>().Where(c => c != null).Select(c => c.GetType().Name).ToArray(),
            sprite = t.GetComponent<SpriteRenderer>()?.sprite?.name,
            children = depth >= 3 ? null : Enumerable.Range(0, t.childCount).Select(i => Tree(t.GetChild(i), depth + 1)).ToArray(),
        };
    }
}

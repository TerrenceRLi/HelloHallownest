using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Modding;
using Newtonsoft.Json;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Developer tool for the editor's object library: saves every sprite used in the current room once,
    // as the sprite itself (no rotation/scale/flip/tint, its own pixel size), so it can be exported,
    // edited and used as a replacement picture ("reskin").
    //
    //   HelloHallownest_export\sprites\<key>.png     the sprite drawn with its own material, white tint
    //   HelloHallownest_export\sprites\index.json    key -> name, texture, pixel size, ppu, pivot, rooms
    //
    // key = the sprite's name made file-safe. Two different sprites with one name (other texture or size)
    // get "~texture" appended; scene.json only stores the name, so the library treats the first as "the" one.
    internal static class DevSprites
    {
        public static string Dir => Path.Combine(DevExport.Root, "sprites");
        public static string IndexFile => Path.Combine(Dir, "index.json");

        public class Entry
        {
            public string key, name, texture, material;
            public int w, h;
            public float ppu;
            public float[] pivot;      // 0..1 of the picture, from bottom-left
            public List<string> rooms = new();
        }

        public static Dictionary<string, Entry> LoadIndex()
        {
            try { if (File.Exists(IndexFile)) return JsonConvert.DeserializeObject<Dictionary<string, Entry>>(File.ReadAllText(IndexFile)) ?? new(); }
            catch { }
            return new();
        }

        public static string Safe(string s) => new string(s.Select(c => char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '.' ? c : '_').ToArray());

        public static IEnumerator Run(UScene scene, Loggable log, Action<object> done)
        {
            Directory.CreateDirectory(Dir);
            var index = LoadIndex();
            int spare = Enumerable.Range(8, 24).Reverse().FirstOrDefault(l => string.IsNullOrEmpty(LayerMask.LayerToName(l)));
            if (spare == 0) spare = 31;
            var camGo = new GameObject("HelloHallownest Sprite Camera");
            var cam = camGo.AddComponent<Camera>();
            cam.enabled = false;
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0, 0, 0, 0);
            cam.cullingMask = 1 << spare;
            cam.allowHDR = false;
            cam.allowMSAA = false;
            var probe = new GameObject("HelloHallownest Sprite Probe") { layer = spare };
            probe.transform.position = new Vector3(-5000, -5000, 0);
            var pr = probe.AddComponent<SpriteRenderer>();

            int added = 0, seen = 0, count = 0;
            var renderers = scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<SpriteRenderer>(true)).Where(r => r.sprite != null && !r.sprite.name.StartsWith("HHReskin ")).ToList();
            foreach (var r in renderers)
            {
                if (r == null || r.sprite == null) continue;   // destroyed while we yielded
                var s = r.sprite;
                string key = Safe(s.name);
                if (index.TryGetValue(key, out var e) && (e.texture != (s.texture != null ? s.texture.name : null) || e.w != (int)s.rect.width || e.h != (int)s.rect.height))
                    key = Safe(s.name + "~" + (s.texture != null ? s.texture.name : "none"));
                seen++;
                if (index.TryGetValue(key, out e))
                {
                    if (!e.rooms.Contains(scene.name)) e.rooms.Add(scene.name);
                    if (File.Exists(Path.Combine(Dir, key + ".png"))) continue;
                }
                e ??= new Entry
                {
                    key = key, name = s.name, texture = s.texture != null ? s.texture.name : null,
                    material = r.sharedMaterial != null ? r.sharedMaterial.name : null,
                    w = Mathf.Max(1, (int)s.rect.width), h = Mathf.Max(1, (int)s.rect.height), ppu = s.pixelsPerUnit,
                    pivot = new[] { s.pivot.x / Mathf.Max(1f, s.rect.width), s.pivot.y / Mathf.Max(1f, s.rect.height) },
                    rooms = new List<string> { scene.name },
                };
                pr.sprite = s;
                pr.sharedMaterial = r.sharedMaterial;
                pr.color = Color.white;
                if (Capture(cam, pr, e.w, e.h, Path.Combine(Dir, key + ".png"))) { index[key] = e; added++; }
                if (++count % 20 == 0) yield return null;
            }
            UnityEngine.Object.Destroy(probe);
            UnityEngine.Object.Destroy(camGo);
            File.WriteAllText(IndexFile, JsonConvert.SerializeObject(index, Formatting.Indented));
            string msg = $"sprites: {renderers.Count} renderers, {added} new sprites, {index.Count} in the library";
            log.Log("Sprites: " + scene.name + " " + msg);
            done(new { ok = true, scene = scene.name, renderers = renderers.Count, added, total = index.Count });
        }

        private static bool Capture(Camera cam, SpriteRenderer r, int w, int h, string path)
        {
            if (w > 4096 || h > 4096) { float k = 4096f / Mathf.Max(w, h); w = Mathf.Max(1, (int)(w * k)); h = Mathf.Max(1, (int)(h * k)); }
            var b = r.bounds;
            if (b.size.x <= 0 || b.size.y <= 0) return false;
            var rt = RenderTexture.GetTemporary(w, h, 24, RenderTextureFormat.ARGB32);
            try
            {
                cam.transform.position = new Vector3(b.center.x, b.center.y, b.min.z - 1f);
                cam.transform.rotation = Quaternion.identity;
                cam.nearClipPlane = 0.01f;
                cam.farClipPlane = b.size.z + 2f;
                cam.orthographicSize = b.size.y / 2f;
                cam.aspect = b.size.x / b.size.y;
                cam.targetTexture = rt;
                cam.Render();
                var prev = RenderTexture.active;
                RenderTexture.active = rt;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                tex.Apply();
                RenderTexture.active = prev;
                File.WriteAllBytes(path, tex.EncodeToPNG());
                UnityEngine.Object.Destroy(tex);
                return true;
            }
            catch (Exception) { return false; }
            finally { cam.targetTexture = null; RenderTexture.ReleaseTemporary(rt); }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Reskin: pictures replaced by other pictures, set up in the editor's Library window.
    // The editor installs Reskin\reskin.json + the replacement PNGs next to the mod DLL (or next to the
    // test edits file for `editortest`). On every room entry (after layout/editor edits, so copies are
    // included) each SpriteRenderer whose sprite name has a rule gets the new picture; the object keeps
    // its position, rotation, scale, mirroring and material,
    // and its tint unless the rule sets one (tint). "box" fit stretches the new picture
    // into the old picture's rectangle (same maths as the editor's Reskin.ImageToWorld).
    internal static class Reskin
    {
        public class Rule
        {
            public string from, to, fit = "box", note;
            public List<string> rooms;
            public float sx = 1, sy = 1, dx, dy, rot;
            public float[] crop;        // part of the new picture: x0, y0, x1, y1 (0..1 from its bottom-left)
            public bool flipX, flipY;
            public List<Part> parts;    // more pictures joined to the replacement (style mapping): each its own edit, drawn on top in order
            public string style;        // the style mapping's target style (null = a hand-made rule)
            public float[] tint;        // renderer colour (r, g, b) for the object; null keeps its own. Hue/saturation/brightness come baked in the PNG (editor's Install)
        }
        public class Part
        {
            public string to;
            public float sx = 1, sy = 1, dx, dy, rot;
            public float[] crop;
            public float[] tint;
        }
        public class Meta
        {
            public string key, name, texture, material;
            public int w, h;
            public float ppu = 64;
            public float[] pivot = { 0.5f, 0.5f };
        }
        public class FileData
        {
            public List<Rule> rules = new();
            public Dictionary<string, Meta> sprites = new();
        }

        static string Dir => EditorEdits.OverridePath != null
            ? Path.Combine(Path.GetDirectoryName(Path.GetFullPath(EditorEdits.OverridePath)) ?? ".", "Reskin")
            : Path.Combine(Path.GetDirectoryName(typeof(Reskin).Assembly.Location) ?? ".", "Reskin");

        static FileData data;
        static string loadedFrom;
        static DateTime loadedAt;
        static readonly Dictionary<string, Sprite> cache = new();
        static readonly Dictionary<string, Texture2D> textures = new();
        // what we changed, to undo before re-applying (Layout.Revert)
        static readonly List<(SpriteRenderer r, Sprite sprite, Vector3 localPos, Vector3 localScale, Quaternion localRot, bool fx, bool fy, Color color)> changed = new();
        // the rule's tint replaces the object's colour - except on black silhouettes (colour ~0,0,0: foreground shapes drawn
        // black on purpose), which stay black whatever picture they get (same test in the editor's MapView and the audit)
        public static bool IsSilhouette(Color c) => c.r + c.g + c.b < 0.15f;
        static Color Tinted(Color c, float[] t) => t is { Length: >= 3 } && !IsSilhouette(c) ? new Color(t[0], t[1], t[2], c.a) : c;
        static readonly List<GameObject> partObjects = new();   // extra pictures of joined replacements (destroyed on revert)
        static readonly List<ReskinKeep> keepers = new();       // on animated objects: keep the replacement after the animation
        static Dictionary<string, Rule> roomRules = new();

        // An Animator (swaying grass, spikes, vines...) sets its own picture every frame and would undo the replacement.
        // LateUpdate runs after the animation, before drawing: when the animation put back one of the original's frames
        // (same name stem, e.g. grass_03_idle0007) or any picture that has a rule here, show the replacement again.
        // Other pictures (a cut stub, a break animation) are left alone.
        internal class ReskinKeep : MonoBehaviour
        {
            public SpriteRenderer sr;
            public Sprite neu, last;
            public string stem;
            void LateUpdate()
            {
                var cur = sr ? sr.sprite : null;
                if (cur == null || cur == neu || cur == last) return;
                Sprite want = null;
                if (Stem(cur.name) == stem) want = neu;
                else if (roomRules.TryGetValue(cur.name, out var r)) want = Get(r.to, r.crop) ?? neu;
                if (want != null) { sr.sprite = want; last = want; }
                else last = cur;   // not ours: leave it (checked again when it changes)
            }
        }
        // A rotated replacement under an unevenly scaled parent can't be drawn by turning the object itself: Unity scales
        // by the parent after the local rotation (the picture gets sheared / sticks out), the editor scales first. Such
        // objects keep their own picture hidden and get a companion at the scene root, placed exactly as the editor does
        // (Reskin.ImageToWorld); it shows while the object is active and goes when the object goes.
        internal class ReskinShadow : MonoBehaviour
        {
            public GameObject src;
            public SpriteRenderer srcSr;   // the object's own renderer: shows a transparent picture while the companion draws
            public Sprite blank, old;
            SpriteRenderer r;
            Vector3 srcPos0, myPos0; Quaternion srcRot0, myRot0; bool init;
            void LateUpdate()
            {
                if (!src) { Destroy(gameObject); return; }
                r ??= GetComponent<SpriteRenderer>();
                bool show = src.activeInHierarchy;
                if (srcSr && blank)
                {
                    // the game keeps control of its renderer: switched off (broken), or given another picture (broken
                    // state / opened door) -> the companion steps aside and the game's picture shows (reskinned if mapped)
                    var cur = srcSr.sprite;
                    if (cur == old) { srcSr.sprite = blank; cur = blank; }   // back to the intact picture
                    if (cur != blank && cur != null && !cur.name.StartsWith("HHReskin") && roomRules != null && roomRules.TryGetValue(cur.name, out var rr) && Get(rr.to, rr.crop) is Sprite alt)
                        srcSr.sprite = alt;
                    show = show && srcSr.enabled && srcSr.sprite == blank;
                }
                if (r) r.enabled = show;
                // follow the object when it moves or turns (moving/falling platforms), keeping the placement made at the start
                var st = src.transform;
                if (!init) { srcPos0 = st.position; srcRot0 = st.rotation; myPos0 = transform.position; myRot0 = transform.rotation; init = true; return; }
                if (st.position == srcPos0 && st.rotation == srcRot0) return;
                var dq = st.rotation * Quaternion.Inverse(srcRot0);
                transform.position = st.position + dq * (myPos0 - srcPos0);
                transform.rotation = dq * myRot0;
            }
        }
        static readonly List<SpriteRenderer> hidden = new();
        static readonly List<(SpriteRenderer r, Sprite old, Sprite blank)> blanked = new();
        static Texture2D blankTex;
        // a fully transparent picture: the object's renderer stays under the game's control (on/off, sprite swaps) but draws nothing
        static Sprite Blank(Sprite old)
        {
            if (!blankTex) { blankTex = new Texture2D(1, 1, TextureFormat.RGBA32, false); blankTex.SetPixel(0, 0, new Color(0, 0, 0, 0)); blankTex.Apply(); }
            var b = Sprite.Create(blankTex, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 100f);
            b.name = "HHReskin blank " + old.name;
            return b;
        }
        static bool UnevenParent(Transform t)
        {
            if (!t.parent) return false;
            var s = t.parent.lossyScale;
            float a = Mathf.Abs(s.x), b = Mathf.Abs(s.y);
            return Mathf.Abs(a - b) > 0.001f * Mathf.Max(a, b, 1e-4f);
        }
        // the editor's placement in world space: picture scaled (k, lossy), mirrored, turned (rule rot, then the object's
        // world rotation), offset in the object's frame
        static GameObject Companion(string name, SpriteRenderer sr, Vector3 pos, float worldRot, Vector3 lossy, Sprite old, Sprite neu,
                                    string fit, float sx, float sy, float dx, float dy, float rot, bool fx, bool fy, Color color, float dz)
        {
            Vector2 k = Vector2.one, off = Vector2.zero;
            if (fit == "box")
            {
                var ob = old.bounds; var nb = neu.bounds;
                k = new Vector2(ob.size.x / Mathf.Max(1e-4f, nb.size.x), ob.size.y / Mathf.Max(1e-4f, nb.size.y));
                off = new Vector2(ob.center.x - nb.center.x * k.x, ob.center.y - nb.center.y * k.y);
            }
            k = new Vector2(k.x * sx, k.y * sy);
            off += new Vector2(dx, dy);
            float sign = Mathf.Sign(lossy.x * lossy.y == 0 ? 1 : lossy.x * lossy.y);
            var go = new GameObject(name) { layer = sr.gameObject.layer };
            var local = new Vector3((fx ? -off.x : off.x) * lossy.x, (fy ? -off.y : off.y) * lossy.y, 0);
            go.transform.position = pos + Quaternion.Euler(0, 0, worldRot) * local + new Vector3(0, 0, dz);
            go.transform.rotation = Quaternion.Euler(0, 0, worldRot + rot * sign);
            go.transform.localScale = new Vector3(lossy.x * k.x, lossy.y * k.y, 1);
            var r = go.AddComponent<SpriteRenderer>();
            r.sprite = neu; r.flipX = fx; r.flipY = fy;
            r.sharedMaterial = sr.sharedMaterial; r.sortingLayerID = sr.sortingLayerID; r.sortingOrder = sr.sortingOrder; r.color = color;
            r.enabled = sr.gameObject.activeInHierarchy;
            go.AddComponent<ReskinShadow>().src = sr.gameObject;
            partObjects.Add(go);
            return go;
        }

        static string Stem(string n) => n == null ? null : n.TrimEnd('0', '1', '2', '3', '4', '5', '6', '7', '8', '9', ' ', '_');
        static bool Animated(GameObject g) => g.GetComponent("Animator") != null || g.GetComponents<MonoBehaviour>().Any(m => m && m.GetType().Name == "BasicSpriteAnimator");

        static void Load(Modding.Loggable log)
        {
            string f = Path.Combine(Dir, "reskin.json");
            if (!File.Exists(f)) { data = null; return; }
            var t = File.GetLastWriteTimeUtc(f);
            if (data != null && loadedFrom == f && loadedAt == t) return;
            try
            {
                data = JsonConvert.DeserializeObject<FileData>(File.ReadAllText(f)) ?? new FileData();
                loadedFrom = f; loadedAt = t;
                foreach (var s in cache.Values) if (s) UnityEngine.Object.Destroy(s);
                foreach (var tx in textures.Values) if (tx) UnityEngine.Object.Destroy(tx);
                cache.Clear(); textures.Clear();
            }
            catch (Exception e) { log.LogWarn("reskin.json: " + e.Message); data = null; }
        }

        static string FileName(string key) => key.StartsWith("imported/") ? "imported_" + M(key)?.key + ".png" : M(key)?.key + ".png";

        static Meta M(string key) => key != null && data.sprites != null && data.sprites.TryGetValue(key, out var m) ? m : null;

        static Sprite Get(string key, float[] crop)
        {
            string ck = crop is { Length: 4 } ? $"{key}|{crop[0]},{crop[1]},{crop[2]},{crop[3]}" : key;
            if (cache.TryGetValue(ck, out var s)) return s;
            s = null;
            var m = M(key);
            string f = Path.Combine(Dir, FileName(key));
            if (m != null && File.Exists(f))
            {
                // one texture per picture: every crop/edit of it is a sprite pointing into the same texture
                if (!textures.TryGetValue(key, out var tex))
                {
                    tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (tex.LoadImage(File.ReadAllBytes(f))) tex.wrapMode = TextureWrapMode.Clamp;
                    else { UnityEngine.Object.Destroy(tex); tex = null; }
                    textures[key] = tex;
                }
                if (tex != null)
                {
                    // a crop keeps the pivot where it was in the whole picture (the pivot may fall outside the cropped part)
                    var full = new Rect(0, 0, tex.width, tex.height);
                    var r = crop is { Length: 4 } ? Rect.MinMaxRect(Mathf.Clamp01(crop[0]) * tex.width, Mathf.Clamp01(crop[1]) * tex.height, Mathf.Clamp01(crop[2]) * tex.width, Mathf.Clamp01(crop[3]) * tex.height) : full;
                    if (r.width < 1 || r.height < 1) r = full;
                    var pivotPx = new Vector2(m.pivot[0] * tex.width, m.pivot[1] * tex.height);
                    var pivot = new Vector2((pivotPx.x - r.x) / r.width, (pivotPx.y - r.y) / r.height);
                    s = Sprite.Create(tex, r, pivot, m.ppu * tex.width / Mathf.Max(1, m.w), 0, SpriteMeshType.FullRect);
                    s.name = "HHReskin " + key;
                }
            }
            cache[ck] = s;
            return s;
        }

        public static string Apply(UScene scene, Modding.Loggable log)
        {
            Load(log);
            if (data == null || data.rules.Count == 0) return "reskin: none";
            var rules = new Dictionary<string, Rule>();
            foreach (var r in data.rules)
            {
                if (r.from == null || r.to == null) continue;
                bool here = r.rooms == null || r.rooms.Count == 0 || r.rooms.Contains(scene.name);
                if (!here) continue;
                if (!rules.ContainsKey(r.from) || r.rooms != null && r.rooms.Count > 0) rules[r.from] = r;   // room rules win
            }
            if (rules.Count == 0) return "reskin: none here";
            roomRules = rules;
            int kept = 0, shadowed = 0;
            int n = 0, extra = 0; var missing = new HashSet<string>();
            foreach (var sr in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<SpriteRenderer>(true)).ToList())
            {
                var old = sr.sprite;
                if (old == null || !rules.TryGetValue(old.name, out var rule)) continue;
                var neu = Get(rule.to, rule.crop);
                if (neu == null) { missing.Add(rule.to); continue; }
                var t = sr.transform;
                var orig = (pos: t.localPosition, scale: t.localScale, rot: t.localRotation, fx: sr.flipX, fy: sr.flipY, color: sr.color);
                // hitboxes stay as in the game (the user, 2026-12-04): an object whose own transform carries colliders (on it or its
                // children) keeps its transform - the replacement is drawn by a companion object instead of moving/scaling/turning it
                // (solid hitboxes only: trigger zones like grass, and animated objects, keep the earlier way - ReskinKeep)
                bool hasCollider = sr.GetComponentsInChildren<Collider2D>(true).Any(c => !c.isTrigger) && !Animated(sr.gameObject);
                if (hasCollider || UnevenParent(t) && (rule.rot != 0 || (rule.parts ?? new List<Part>()).Any(p => p.rot != 0)))
                {
                    // world-space companions (see ReskinShadow); the object keeps its picture, hidden
                    Vector3 wpos = t.position, lossy = t.lossyScale; float wrot = t.eulerAngles.z;
                    bool wfx = sr.flipX ^ rule.flipX, wfy = sr.flipY ^ rule.flipY;
                    var blank = Blank(old);
                    void Link(GameObject g) { var sh = g.GetComponent<ReskinShadow>(); sh.srcSr = sr; sh.blank = blank; sh.old = old; g.GetComponent<SpriteRenderer>().enabled = sr.enabled && sr.gameObject.activeInHierarchy; }
                    Link(Companion($"HHReskin {rule.to}", sr, wpos, wrot, lossy, old, neu, rule.fit, rule.sx, rule.sy, rule.dx, rule.dy, rule.rot, wfx, wfy, Tinted(orig.color, rule.tint), 0));
                    int j = 0;
                    foreach (var part in rule.parts ?? new List<Part>())
                    {
                        var ps = Get(part.to, part.crop);
                        if (ps == null) { missing.Add(part.to); continue; }
                        Link(Companion($"HHReskin part {++j} {part.to}", sr, wpos, wrot, lossy, old, ps, "keep", part.sx, part.sy, part.dx, part.dy, part.rot, wfx, wfy, Tinted(orig.color, part.tint), -0.0005f * j));
                        extra++;
                    }
                    sr.sprite = blank; blanked.Add((sr, old, blank));
                    n++; shadowed++;
                    continue;
                }
                changed.Add((sr, old, orig.pos, orig.scale, orig.rot, orig.fx, orig.fy, orig.color));
                sr.color = Tinted(orig.color, rule.tint);
                Place(t, sr, old, neu, rule.fit, rule.sx, rule.sy, rule.dx, rule.dy, rule.rot, sr.flipX ^ rule.flipX, sr.flipY ^ rule.flipY);
                n++;
                if (Animated(sr.gameObject))
                {
                    var k = sr.gameObject.AddComponent<ReskinKeep>();
                    k.sr = sr; k.neu = neu; k.last = neu; k.stem = Stem(old.name);
                    keepers.Add(k); kept++;
                }
                // joined pictures: a companion object per part, placed from the object's original transform like the main one
                int i = 0;
                foreach (var part in rule.parts ?? new List<Part>())
                {
                    var ps = Get(part.to, part.crop);
                    if (ps == null) { missing.Add(part.to); continue; }
                    var go = new GameObject($"HHReskin part {++i} {part.to}") { layer = sr.gameObject.layer };
                    go.transform.SetParent(t.parent, false);
                    go.transform.localPosition = orig.pos + new Vector3(0, 0, -0.0005f * i);   // a hair nearer the camera: drawn over the earlier parts
                    go.transform.localRotation = orig.rot;
                    go.transform.localScale = orig.scale;
                    var pr = go.AddComponent<SpriteRenderer>();
                    pr.sharedMaterial = sr.sharedMaterial; pr.sortingLayerID = sr.sortingLayerID; pr.sortingOrder = sr.sortingOrder; pr.color = Tinted(orig.color, part.tint);
                    pr.enabled = sr.enabled;
                    go.SetActive(sr.gameObject.activeInHierarchy);
                    Place(go.transform, pr, old, ps, "keep", part.sx, part.sy, part.dx, part.dy, part.rot, orig.fx ^ rule.flipX, orig.fy ^ rule.flipY);
                    partObjects.Add(go);
                    extra++;
                }
            }
            // the room's lighting follows the style most of its rules belong to
            var roomStyle = rules.Values.Where(r => r.style != null).GroupBy(r => r.style).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstOrDefault();
            string light = StyleLighting.Apply(scene, roomStyle);
            string msg = $"reskin: {n} pictures replaced" + (extra > 0 ? $" (+{extra} joined parts)" : "") + (kept > 0 ? $" ({kept} animated, kept)" : "") + (shadowed > 0 ? $" ({shadowed} placed in world space)" : "") + $" ({rules.Count} rules here)" + (missing.Count > 0 ? ", missing pictures: " + string.Join(", ", missing) : "") + (light.Length > 0 ? " | " + light : "");
            if (n > 0 || missing.Count > 0) log.Log(msg);
            return msg;
        }

        // Puts a replacement picture on an object: scale/offset/rotation as in the editor (Reskin.ImageToWorld)
        static void Place(Transform t, SpriteRenderer sr, Sprite old, Sprite neu, string fit, float sx, float sy, float dx, float dy, float rot, bool fx, bool fy)
        {
            Vector2 k = Vector2.one, off = Vector2.zero;
            if (fit == "box")
            {
                var ob = old.bounds; var nb = neu.bounds;   // local units, pivot at 0
                k = new Vector2(ob.size.x / Mathf.Max(1e-4f, nb.size.x), ob.size.y / Mathf.Max(1e-4f, nb.size.y));
                off = new Vector2(ob.center.x - nb.center.x * k.x, ob.center.y - nb.center.y * k.y);
            }
            k = new Vector2(k.x * sx, k.y * sy);
            off += new Vector2(dx, dy);
            // offset in the object's own frame (mirrored like the picture), into its parent's frame
            var local = new Vector3(fx ? -off.x : off.x, fy ? -off.y : off.y, 0);
            var ls = t.localScale;
            // which way a rotation turns: from the object's own mirroring, before the rule's scale (a flipped cell = a
            // negative sx/sy - it mirrors the picture but mustn't reverse its rotation; same as the editor's ImageToWorld)
            var lossy0 = t.lossyScale;
            float turn = Mathf.Sign(lossy0.x * lossy0.y == 0 ? 1 : lossy0.x * lossy0.y);
            t.localPosition += t.localRotation * Vector3.Scale(local, ls);
            t.localScale = new Vector3(ls.x * k.x, ls.y * k.y, ls.z);
            if (rot != 0)   // turns the picture counter-clockwise around its pivot (mirrored objects the other way, as the editor)
            {
                t.localRotation = t.localRotation * Quaternion.Euler(0, 0, rot * turn);
            }
            sr.sprite = neu;
            sr.flipX = fx; sr.flipY = fy;
        }

        public static void Revert()
        {
            StyleLighting.Revert();
            // off at once (Destroy waits for the end of the frame, and a LateUpdate in between would put the replacement back)
            foreach (var k in keepers) if (k) { k.enabled = false; UnityEngine.Object.Destroy(k); }
            keepers.Clear();
            foreach (var go in partObjects) if (go) UnityEngine.Object.Destroy(go);
            partObjects.Clear();
            foreach (var h in hidden) if (h) h.enabled = true;
            hidden.Clear();
            foreach (var bl in blanked) if (bl.r && bl.r.sprite == bl.blank) bl.r.sprite = bl.old;
            blanked.Clear();
            for (int i = changed.Count - 1; i >= 0; i--)
            {
                var c = changed[i];
                if (!c.r) continue;
                c.r.sprite = c.sprite;
                c.r.flipX = c.fx; c.r.flipY = c.fy;
                c.r.color = c.color;
                c.r.transform.localPosition = c.localPos;
                c.r.transform.localScale = c.localScale;
                c.r.transform.localRotation = c.localRot;   // a rotated replacement turned the object: turn it back
            }
            changed.Clear();
        }

        // bridge "reskin": what's installed and replaced in this room
        public static object State(UScene scene) => new
        {
            dir = Dir,
            lighting = StyleLighting.State(scene),
            rules = data?.rules.Count ?? 0,
            animatedKept = keepers.Count(k => k), animatedShowingReplacement = keepers.Count(k => k && k.sr && k.sr.sprite != null && k.sr.sprite.name.StartsWith("HHReskin ")),
            animatedSamples = keepers.Where(k => k && k.sr).Take(8).Select(k => new { path = SceneQuery.UniquePath(k.transform), sprite = k.sr.sprite ? k.sr.sprite.name : null, anim = (k.GetComponent("Animator") as Behaviour)?.isActiveAndEnabled == true }).ToList(),
            silhouettes = changed.Count(c => c.r && IsSilhouette(c.color)), silhouettesStillBlack = changed.Count(c => c.r && IsSilhouette(c.color) && IsSilhouette(c.r.color)),
            shadows = partObjects.Where(g => g && g.GetComponent<ReskinShadow>() is ReskinShadow sh && sh.src && !g.name.StartsWith("HHReskin part")).Select(g => new { path = SceneQuery.UniquePath(g.GetComponent<ReskinShadow>().src.transform), bounds = g.GetComponent<SpriteRenderer>() is SpriteRenderer sr2 ? new[] { sr2.bounds.min.x, sr2.bounds.min.y, sr2.bounds.max.x, sr2.bounds.max.y } : null }).Take(3000).ToList(),
            parts = partObjects.Where(g => g).Select(g => new { name = g.name, bounds = g.GetComponent<SpriteRenderer>() is SpriteRenderer pr ? new[] { pr.bounds.min.x, pr.bounds.min.y, pr.bounds.max.x, pr.bounds.max.y } : null }).Take(3000).ToList(),
            replaced = changed.Where(c => c.r).Select(c => new { path = SceneQuery.UniquePath(c.r.transform), from = c.sprite ? c.sprite.name : null, to = c.r.sprite ? c.r.sprite.name : null, color = new[] { c.r.color.r, c.r.color.g, c.r.color.b, c.r.color.a }, scale = new[] { c.r.transform.lossyScale.x, c.r.transform.lossyScale.y }, bounds = new[] { c.r.bounds.min.x, c.r.bounds.min.y, c.r.bounds.max.x, c.r.bounds.max.y } }).Take(3000).ToList(),
        };
    }
}

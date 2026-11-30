using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Run headless by the room editor (Room > Build as real room) or tools/build-room.sh:
//   Unity.exe -batchmode -nographics -quit -projectPath unity/HHRooms -executeMethod RoomBuilder.Build -spec SPEC.json -out DIR
// SPEC.json: { name, width, height, rocks: [{x0,y0,x1,y1}], sprites: [{png, p0:[x,y], px:[x,y], py:[x,y], z, layer, order}] }
//   rocks  -> black sprite + terrain hitbox (layer 8)
//   sprites-> the export's PNG of an object, placed so its bottom-left / bottom-right / top-left corners land on
//             p0 / px / py at depth z. Named "art|LAYER|ORDER" - the mod sets the sorting layer and order (the
//             game's sorting layer ids aren't known here).
// Builds Assets/Rooms/NAME.unity and DIR/<name>.room (LZ4 chunks; the editor rewrites the header for the game's
// Unity 2020.2). Pictures are DXT5 (like the game's own art; 4x smaller than raw pixels), padded to a multiple of 4.
public static class RoomBuilder
{
    [Serializable] public class Rock { public float x0, y0, x1, y1; }
    [Serializable] public class Art { public string png; public float[] p0, px, py; public float z; public string layer; public int order; public float alpha = 1; public string id; public float[] color; }
    [Serializable] public class Spec { public string name; public float width, height; public Rock[] rocks = new Rock[0]; public Art[] sprites = new Art[0]; }

    public static void Build()
    {
        var args = Environment.GetCommandLineArgs();
        string Arg(string key) { int i = Array.IndexOf(args, key); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
        var spec = JsonUtility.FromJson<Spec>(File.ReadAllText(Arg("-spec")));
        string outDir = Arg("-out");
        Debug.Log($"RoomBuilder: {spec.name} {spec.width} x {spec.height}, {spec.rocks.Length} rocks, {spec.sprites.Length} sprites -> {outDir}");

        Directory.CreateDirectory("Assets/Rooms");
        var black = BlackSprite();
        var sprites = ImportArt(spec);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // no sky or lighting assets: their shaders are compiled by this Unity version and the game's 2020.2
        // can't create them (everything turns magenta)
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.fog = false;

        var rocks = new GameObject("_Rock");
        int k = 0;
        foreach (var r in spec.rocks)
        {
            float x0 = Mathf.Min(r.x0, r.x1), x1 = Mathf.Max(r.x0, r.x1), y0 = Mathf.Min(r.y0, r.y1), y1 = Mathf.Max(r.y0, r.y1);
            var go = new GameObject("rock " + k++);
            go.transform.SetParent(rocks.transform, false);
            go.transform.position = new Vector3((x0 + x1) / 2f, (y0 + y1) / 2f, 0f);
            var art = new GameObject("Art");
            art.transform.SetParent(go.transform, false);
            art.transform.localScale = new Vector3(x1 - x0, y1 - y0, 1f);
            art.AddComponent<SpriteRenderer>().sprite = black;
            var hit = new GameObject("Hitbox") { layer = 8 };   // the game's Terrain layer
            hit.transform.SetParent(go.transform, false);
            hit.AddComponent<BoxCollider2D>().size = new Vector2(x1 - x0, y1 - y0);
        }

        var artRoot = new GameObject("_Art");
        int placed = 0;
        for (int i = 0; i < spec.sprites.Length; i++)
        {
            var a = spec.sprites[i];
            if (sprites[i] == null) continue;
            var go = new GameObject($"art|{a.layer}|{a.order}|{a.id}");
            go.transform.SetParent(artRoot.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprites[i];
            // tint of an original sprite (snapshots have it baked in) times the opacity set in the editor
            var c = a.color != null && a.color.Length == 4 ? new Color(a.color[0], a.color[1], a.color[2], a.color[3]) : Color.white;
            sr.color = new Color(c.r, c.g, c.b, c.a * a.alpha);
            // the sprite is w x h units with its pivot bottom-left; map its edges onto the given corners
            float w = sr.sprite.rect.width / sr.sprite.pixelsPerUnit, h = sr.sprite.rect.height / sr.sprite.pixelsPerUnit;
            var p0 = new Vector2(a.p0[0], a.p0[1]);
            var right = new Vector2(a.px[0], a.px[1]) - p0;
            var up = new Vector2(a.py[0], a.py[1]) - p0;
            float angle = Mathf.Atan2(right.y, right.x) * Mathf.Rad2Deg;
            float sy = up.magnitude / h * Mathf.Sign(right.x * up.y - right.y * up.x);
            go.transform.position = new Vector3(p0.x, p0.y, a.z);
            go.transform.rotation = Quaternion.Euler(0, 0, angle);
            go.transform.localScale = new Vector3(right.magnitude / w, sy, 1f);
            placed++;
        }

        string path = $"Assets/Rooms/{spec.name}.unity";
        if (!EditorSceneManager.SaveScene(scene, path)) throw new Exception("could not save " + path);
        Directory.CreateDirectory(outDir);
        var bundle = new AssetBundleBuild { assetBundleName = spec.name.ToLowerInvariant() + ".room", assetNames = new[] { path } };
        var manifest = BuildPipeline.BuildAssetBundles(outDir, new[] { bundle }, BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64);
        if (manifest == null) throw new Exception("bundle build failed");
        Debug.Log($"RoomBuilder: done {Path.Combine(outDir, bundle.assetBundleName)} ({placed} sprites placed)");
    }

    // Copies each PNG into Assets/Rooms/NAME/Art (by file name: the export names them by content hash) and
    // imports it as a sprite with its pivot at the bottom-left. DXT5 needs sizes that are multiples of 4: the copy
    // gets transparent pixels added on the right/top and the sprite keeps the original rectangle.
    private static Sprite[] ImportArt(Spec spec)
    {
        string dir = $"Assets/Rooms/{spec.name}/Art";
        Directory.CreateDirectory(dir);
        var paths = new string[spec.sprites.Length];
        AssetDatabase.StartAssetEditing();
        try
        {
            for (int i = 0; i < spec.sprites.Length; i++)
            {
                var src = spec.sprites[i].png;
                if (string.IsNullOrEmpty(src) || !File.Exists(src)) { Debug.LogWarning("RoomBuilder: missing " + src); continue; }
                paths[i] = $"{dir}/{Path.GetFileName(src)}";   // export snapshots are named by content hash, original sprites by sprite name
                if (!File.Exists(paths[i]) || !File.Exists(paths[i] + ".size")) CopyPadded(src, paths[i]);
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();
        var result = new Sprite[spec.sprites.Length];
        for (int i = 0; i < paths.Length; i++)
        {
            if (paths[i] == null) continue;
            var imp = (TextureImporter)AssetImporter.GetAtPath(paths[i]);
            if (imp == null) continue;
            var size = File.ReadAllText(paths[i] + ".size").Split(' ');
            int w = int.Parse(size[0]), h = int.Parse(size[1]);
            var ps = imp.GetPlatformTextureSettings("Standalone");
            bool ok = imp.textureType == TextureImporterType.Sprite && imp.spriteImportMode == SpriteImportMode.Multiple && imp.spritesheet.Length == 1 &&
                      imp.spritesheet[0].rect == new Rect(0, 0, w, h) && !imp.mipmapEnabled && imp.maxTextureSize == 8192 &&
                      ps.overridden && ps.format == TextureImporterFormat.DXT5;
            if (!ok)
            {
                imp.textureType = TextureImporterType.Sprite;
                imp.spriteImportMode = SpriteImportMode.Multiple;
                imp.spritesheet = new[] { new SpriteMetaData { name = Path.GetFileNameWithoutExtension(paths[i]), rect = new Rect(0, 0, w, h), alignment = (int)SpriteAlignment.BottomLeft, pivot = Vector2.zero } };
                var st = new TextureImporterSettings();
                imp.ReadTextureSettings(st);
                st.spriteMeshType = SpriteMeshType.FullRect;
                imp.SetTextureSettings(st);
                imp.spritePixelsPerUnit = 100;
                imp.mipmapEnabled = false;
                imp.alphaIsTransparency = true;
                imp.npotScale = TextureImporterNPOTScale.None;
                imp.maxTextureSize = 8192;
                imp.textureCompression = TextureImporterCompression.Compressed;
                ps.overridden = true;
                ps.maxTextureSize = 8192;
                ps.format = TextureImporterFormat.DXT5;   // the game's own textures are DXT5 too
                imp.SetPlatformTextureSettings(ps);
                imp.SaveAndReimport();
            }
            result[i] = AssetDatabase.LoadAllAssetsAtPath(paths[i]).OfType<Sprite>().FirstOrDefault();
        }
        return result;
    }

    // The PNG with transparent pixels added up to a multiple of 4 each way; "<path>.size" keeps the original size.
    private static void CopyPadded(string src, string dst)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(src));
        int w = tex.width, h = tex.height, pw = (w + 3) / 4 * 4, ph = (h + 3) / 4 * 4;
        if (pw == w && ph == h) File.Copy(src, dst, true);
        else
        {
            var padded = new Texture2D(pw, ph, TextureFormat.RGBA32, false);
            padded.SetPixels32(new Color32[pw * ph]);
            padded.SetPixels32(0, 0, w, h, tex.GetPixels32());
            File.WriteAllBytes(dst, padded.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(padded);
        }
        UnityEngine.Object.DestroyImmediate(tex);
        File.WriteAllText(dst + ".size", $"{w} {h}");
    }

    // A 4x4 black texture as a 1x1-unit sprite (pivot centre), stretched per rock.
    private static Sprite BlackSprite()
    {
        const string path = "Assets/Generated/black.png";
        if (!File.Exists(path))
        {
            Directory.CreateDirectory("Assets/Generated");
            var tex = new Texture2D(4, 4);
            var px = new Color32[16];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(0, 0, 0, 255);
            tex.SetPixels32(px);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
        }
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        if (imp.textureType != TextureImporterType.Sprite || imp.spritePixelsPerUnit != 4)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 4;
            imp.filterMode = FilterMode.Point;
            imp.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}

using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Run headless by tools/build-room.sh:
//   Unity.exe -batchmode -nographics -quit -projectPath unity/HHRooms -executeMethod RoomBuilder.Build -spec SPEC.json -out DIR
// SPEC.json (written from editor-edits.json): { "name": "HH_Real1", "width": 40, "height": 30, "rocks": [ {x0,y0,x1,y1}, ... ] }
// Builds the scene Assets/Rooms/NAME.unity (rock = black sprite + terrain hitbox on layer 8) and packs it into
// DIR/<name>.room, an asset bundle the HelloHallownest mod loads at startup (Unity 2020.2.2f1, like the game).
public static class RoomBuilder
{
    [Serializable] public class Rock { public float x0, y0, x1, y1; }
    [Serializable] public class Spec { public string name; public float width, height; public Rock[] rocks = new Rock[0]; }

    public static void Build()
    {
        var args = Environment.GetCommandLineArgs();
        string Arg(string key) { int i = Array.IndexOf(args, key); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
        var spec = JsonUtility.FromJson<Spec>(File.ReadAllText(Arg("-spec")));
        string outDir = Arg("-out");
        Debug.Log($"RoomBuilder: {spec.name} {spec.width} x {spec.height}, {spec.rocks.Length} rocks -> {outDir}");

        Directory.CreateDirectory("Assets/Rooms");
        var black = BlackSprite();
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
        string path = $"Assets/Rooms/{spec.name}.unity";
        if (!EditorSceneManager.SaveScene(scene, path)) throw new Exception("could not save " + path);

        Directory.CreateDirectory(outDir);
        var bundle = new AssetBundleBuild { assetBundleName = spec.name.ToLowerInvariant() + ".room", assetNames = new[] { path } };
        var manifest = BuildPipeline.BuildAssetBundles(outDir, new[] { bundle }, BuildAssetBundleOptions.UncompressedAssetBundle, BuildTarget.StandaloneWindows64);
        if (manifest == null) throw new Exception("bundle build failed");
        Debug.Log("RoomBuilder: done " + Path.Combine(outDir, bundle.assetBundleName));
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

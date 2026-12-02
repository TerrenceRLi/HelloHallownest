using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UScene = UnityEngine.SceneManagement.Scene;

namespace HelloHallownest
{
    // Style lighting: a room reskinned to a style also gets that style's colour grading - the saturation, colour curves,
    // ambient light and the Knight's light colour of a real room of the style (its _SceneManager, preloaded at startup).
    // Copied into the room's own SceneManager when the room becomes active (before its Start applies them), so the
    // game sets them up the normal way. The room's GradeMarkers (local grading zones) are switched off: they would pull
    // the colours back to the old area's. Revert puts everything back.
    internal static class StyleLighting
    {
        public static readonly Dictionary<string, (string scene, string path)> Reference = new()
        {
            ["Crossroads"] = ("Crossroads_01", "_SceneManager"),
            ["Greenpath"] = ("Fungus1_01", "_SceneManager"),
            ["Fog Canyon"] = ("Fungus3_26", "_SceneManager"),
            ["Crystal Peak"] = ("Mines_02", "_SceneManager"),
            ["Resting Grounds"] = ("RestingGrounds_05", "_SceneManager"),
        };
        public static IEnumerable<(string, string)> PreloadNames => Reference.Values;
        static readonly string[] Fields = { "saturation", "ignorePlatformSaturationModifiers", "redChannel", "greenChannel", "blueChannel", "defaultColor", "defaultIntensity", "heroLightColor" };
        static readonly Dictionary<string, Component> refs = new();
        static readonly List<(Component sm, Dictionary<string, object> values)> changed = new();
        static readonly List<Behaviour> markers = new();
        public static string Applied;

        public static void SetPreloaded(Dictionary<string, Dictionary<string, GameObject>> pre)
        {
            foreach (var kv in Reference)
                if (pre != null && pre.TryGetValue(kv.Value.scene, out var objs) && objs.TryGetValue(kv.Value.path, out var go) && go)
                    refs[kv.Key] = go.GetComponent("SceneManager");
        }

        static FieldInfo F(Type t, string n) => t.GetField(n, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        public static string Apply(UScene scene, string style)
        {
            Applied = null;
            if (style == null) return "";
            if (!refs.TryGetValue(style, out var src) || !src) return $"lighting: no {style} reference";
            var smGo = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "_SceneManager");
            var sm = smGo ? smGo.GetComponent("SceneManager") : null;
            if (!sm) return "lighting: no _SceneManager";
            var t = sm.GetType();
            var old = new Dictionary<string, object>();
            foreach (var n in Fields)
            {
                var f = F(t, n);
                if (f == null) continue;
                old[n] = f.GetValue(sm);
                var v = f.GetValue(src);
                f.SetValue(sm, v is AnimationCurve c ? new AnimationCurve(c.keys) : v);
            }
            changed.Add((sm, old));
            int m = 0;
            foreach (var b in scene.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Behaviour>(true)))
                if (b && b.enabled && (b.GetType().Name == "GradeMarker")) { b.enabled = false; markers.Add(b); m++; }
            Applied = style;
            return $"lighting: {style} (from {Reference[style].scene})" + (m > 0 ? $", {m} grade markers off" : "");
        }

        public static void Revert()
        {
            foreach (var (sm, values) in changed)
                if (sm) foreach (var kv in values) F(sm.GetType(), kv.Key)?.SetValue(sm, kv.Value);
            changed.Clear();
            foreach (var b in markers) if (b) b.enabled = true;
            markers.Clear();
            Applied = null;
        }

        // bridge: what's in effect
        public static object State(UScene scene)
        {
            var smGo = scene.GetRootGameObjects().FirstOrDefault(g => g.name == "_SceneManager");
            var sm = smGo ? smGo.GetComponent("SceneManager") : null;
            object V(string n) => sm ? F(sm.GetType(), n)?.GetValue(sm)?.ToString() : null;
            return new { style = Applied, references = refs.Keys.ToList(), saturation = V("saturation"), defaultColor = V("defaultColor"), heroLightColor = V("heroLightColor"),
                         ambient = RenderSettings.ambientLight.ToString(), ambientIntensity = RenderSettings.ambientIntensity };
        }
    }
}

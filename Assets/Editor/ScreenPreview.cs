// Dev tool: renders every screen of docs/mockups to PNG files in Logs/ScreenPreview without entering Play mode, with the same
// numbers as in the mockups, so that both can be laid side by side. Uses an in-memory save: the real progress is not touched.
// Batch mode: -executeMethod CardArrows.EditorTools.ScreenPreview.Export -shots 02a,14 -devices 390,se -langs az,de
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using CardArrows.Meta;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    public static class ScreenPreview
    {
        /// <summary>Size in points, picture scale, safe area.</summary>
        struct Device
        {
            public int W, H, Scale; public float Top, Bottom;
            public Device(int w, int h, int scale, float top, float bottom) { W = w; H = h; Scale = scale; Top = top; Bottom = bottom; }
        }

        static readonly Dictionary<string, Device> Devices = new Dictionary<string, Device>
        {
            { "390", new Device(390, 844, 2, 47, 34) },     // the size of the mockups: iPhone 12 to 14
            { "se", new Device(375, 667, 2, 20, 0) },       // iPhone SE
            { "375", new Device(375, 812, 2, 44, 34) },     // iPhone 11 Pro, 13 mini
            { "430", new Device(430, 932, 2, 59, 34) },     // iPhone 15 Pro Max
            { "ipad", new Device(820, 1180, 1, 24, 20) },
        };

        /// <summary>One picture: the state of the player and what to open.</summary>
        public sealed class Shot
        {
            public int Level = 15, Coins = 1268;
            public string Device = "390";
            public Action<App> Before = app => { };
            public Action<App> Show;
        }

        static string Argument(string name, string otherwise)
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : otherwise;
        }

        [MenuItem("CardArrows/Export screen previews")]
        public static void Export()
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "ScreenPreview");
            Directory.CreateDirectory(dir);
            foreach (var file in Directory.GetFiles(dir, "*.png")) File.Delete(file);
            string wanted = Argument("-shots", ""), devices = Argument("-devices", "");
            var list = new List<string>(wanted.Split(','));
            foreach (string lang in Argument("-langs", "az").Split(','))
                foreach (var kv in PreviewShots.All)
                {
                    if (wanted.Length > 0 && !list.Contains(kv.Key)) continue;
                    foreach (string device in (devices.Length > 0 ? devices : kv.Value.Device).Split(','))
                        try { Render(Path.Combine(dir, kv.Key + "_" + device + "_" + lang + ".png"), Devices[device], lang, kv.Value); }
                        catch (Exception e) { Debug.LogError("[CardArrows] Preview " + kv.Key + " failed: " + e); }
                }
            Debug.Log("[CardArrows] Screen previews written to " + dir);
        }

        /// <summary>Writes a line to the log for every text that is wider or higher than its place.</summary>
        static void CheckTexts(Stage stage, string shot)
        {
            foreach (var t in stage.Canvas.GetComponentsInChildren<TMPro.TMP_Text>())
            {
                t.ForceMeshUpdate();
                if (t.text.Length == 0 || t.canvasRenderer.cull) continue;
                var box = t.rectTransform.rect;
                Vector2 need = t.textBounds.size;
                if (t.text.Contains("{") || need.x > box.width + 1 || t.textInfo.lineCount > 1 && need.y > box.height + 8)
                    Debug.LogWarning("[CardArrows] TEXT " + shot + " " + t.transform.parent.name + "/" + t.name + " '" + t.text + "' needs " + need + " but has " + box.size);
            }
        }

        static void Render(string file, Device d, string lang, Shot shot)
        {
            var save = new MemorySaveService();
            var progress = new CardArrows.Meta.Progress(save);
            for (int l = 1; l < shot.Level; l++) progress.RecordWin(l, PreviewShots.StarsOf(l));
            progress.TrySpend(progress.Coins);
            progress.AddCoins(shot.Coins);
            new CardArrows.Meta.Settings(save).Language = lang;

            var go = new GameObject("PreviewApp");
            var camGo = new GameObject("PreviewCamera");
            var rt = new RenderTexture(d.W * d.Scale, d.H * d.Scale, 24);
            try
            {
                Stage.SafeAreaOverride = Rect.MinMaxRect(0, d.Bottom / d.H, 1, 1 - d.Top / d.H);
                var cam = camGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.orthographic = true;
                cam.targetTexture = rt;
                var app = go.AddComponent<App>();
                app.Init(save, false);
                app.Clock = () => new DateTime(2026, 12, 26, 12, 0, 0);
                app.Stage.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
                app.Stage.Canvas.worldCamera = cam;
                app.Stage.Canvas.planeDistance = 10;
                app.Stage.Refresh();
                shot.Before(app);
                shot.Show(app);
                app.Stage.HideBehindPopups();
                Canvas.ForceUpdateCanvases();
                CheckTexts(app.Stage, Path.GetFileNameWithoutExtension(file));
                cam.Render();

                RenderTexture.active = rt;
                var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                File.WriteAllBytes(file, tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            finally
            {
                Stage.SafeAreaOverride = null;
                WebLinks.Current = null;
                UnityEngine.Object.DestroyImmediate(go);
                UnityEngine.Object.DestroyImmediate(camGo);
                rt.Release();
                foreach (var es in UnityEngine.Object.FindObjectsByType<UnityEngine.EventSystems.EventSystem>(FindObjectsSortMode.None))
                    UnityEngine.Object.DestroyImmediate(es.gameObject);
            }
        }
    }
}
#endif

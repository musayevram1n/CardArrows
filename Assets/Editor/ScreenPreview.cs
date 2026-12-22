// Dev tool: renders the main screens to PNG files in Logs/ScreenPreview without entering Play mode,
// at iPhone SE (750x1334, no notch), iPhone 12 Pro (1170x2532), iPhone 15 Pro (1179x2556) and 15 Pro Max (1290x2796) sizes, with their safe areas.
// Uses an in-memory save, so the real progress in PlayerPrefs is not touched.
#if UNITY_EDITOR
using System;
using System.IO;
using CardArrows.Meta;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    public static class ScreenPreview
    {
        struct Device
        {
            public string Name; public int W, H; public Rect Safe;   // Safe: normalised safe area
            public Device(string name, int w, int h, int topPx, int bottomPx)
            {
                Name = name; W = w; H = h;
                Safe = new Rect(0, (float)bottomPx / h, 1, (float)(h - topPx - bottomPx) / h);
            }
        }

        // iPhone 12 Pro: 47 pt status bar / notch, 34 pt home indicator, 3x scale.
        static readonly Device[] Devices = { new Device("se", 750, 1334, 0, 0), new Device("12pro", 1170, 2532, 141, 102),
            new Device("15pro", 1179, 2556, 177, 102),   // 15 Pro: Dynamic Island, 59 pt at the top
            new Device("15promax", 1290, 2796, 177, 102) };
        static int W, H;

        [MenuItem("CardArrows/Export screen previews")]
        public static void Export()
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "ScreenPreview");
            Directory.CreateDirectory(dir);
            foreach (var file in Directory.GetFiles(dir, "*.png")) File.Delete(file);
            try
            {
                foreach (var d in Devices)
                {
                    W = d.W; H = d.H;
                    App.SafeAreaOverride = d.Safe;
                    foreach (var lang in new[] { "en", "az" })
                    {
                        string p = d.Name + "_";
                        string s = "_" + lang;
                        Render(dir, p + "home" + s, lang, 12, app => app.ShowHome());
                        Render(dir, p + "levels" + s, lang, 12, app => app.Show(new LevelSelectScreen(app, 0)));
                        Render(dir, p + "settings" + s, lang, 12, app => app.ShowSettings());
                        Render(dir, p + "game1" + s, lang, 1, app => app.ShowGame(1));
                        Render(dir, p + "game20" + s, lang, 20, app => app.ShowGame(20));
                        Render(dir, p + "game300" + s, lang, 300, app => app.ShowGame(300));
                        if (ExtraScreens != null)
                            foreach (var kv in ExtraScreens) Render(dir, p + kv.Key + s, lang, 30, kv.Value);
                    }
                }
            }
            finally { App.SafeAreaOverride = null; }
            Debug.Log("[CardArrows] Screen previews written to " + dir);
        }

        /// <summary>Only the game screen: iPhone SE, 12 Pro and 15 Pro Max with every board size (layout_[device]_[board].png).</summary>
        [MenuItem("CardArrows/Export layout previews")]
        public static void ExportLayouts()
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "ScreenPreview");
            Directory.CreateDirectory(dir);
            var levels = new System.Collections.Generic.Dictionary<string, int> { { "4x5", 3 }, { "5x6", 19 }, { "6x7", 299 } };
            try
            {
                foreach (var d in Devices)
                {
                    if (d.Name == "15pro") continue;
                    W = d.W; H = d.H;
                    App.SafeAreaOverride = d.Safe;
                    foreach (var kv in levels) Render(dir, "layout_" + d.Name + "_" + kv.Key, "az", kv.Value, app => app.ShowGame(kv.Value));
                }
            }
            finally { App.SafeAreaOverride = null; }
            Debug.Log("[CardArrows] Layout previews written to " + dir);
        }

        /// <summary>More screens to render (name, unlocked level, action), e.g. popups; filled by PopupPreviews.</summary>
        public static System.Collections.Generic.Dictionary<string, Action<App>> ExtraScreens;

        static void Render(string dir, string name, string lang, int unlockedUpTo, Action<App> show)
        {
            var save = new MemorySaveService();
            var progress = new CardArrows.Meta.Progress(save);
            for (int l = 1; l < unlockedUpTo; l++) progress.RecordWin(l, 1 + l % 3);
            new CardArrows.Meta.Settings(save).Language = lang;

            var go = new GameObject("PreviewApp");
            var camGo = new GameObject("PreviewCamera");
            var rt = new RenderTexture(W, H, 24);
            try
            {
                var app = go.AddComponent<App>();
                app.Init(save, false);
                Localization.Load(lang);
                show(app);

                var cam = camGo.AddComponent<Camera>();
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = Color.black;
                cam.orthographic = true;
                cam.targetTexture = rt;
                app.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
                app.Canvas.worldCamera = cam;
                app.Canvas.planeDistance = 10;
                var scaler = app.Canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
                scaler.enabled = false; scaler.enabled = true;
                Canvas.ForceUpdateCanvases();
                cam.Render();

                RenderTexture.active = rt;
                var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(tex);
            }
            finally
            {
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

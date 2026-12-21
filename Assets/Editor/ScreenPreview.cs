// Dev tool: renders the main screens to PNG files in Logs/ScreenPreview (1080x1920) without entering Play mode.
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
        const int W = 1080, H = 1920;

        [MenuItem("CardArrows/Export screen previews")]
        public static void Export()
        {
            string dir = Path.Combine(Directory.GetCurrentDirectory(), "Logs", "ScreenPreview");
            Directory.CreateDirectory(dir);
            foreach (var lang in new[] { "en", "az" })
            {
                Render(dir, "home_" + lang, lang, 12, app => app.ShowHome());
                Render(dir, "levels_" + lang, lang, 12, app => app.Show(new LevelSelectScreen(app, 0)));
                Render(dir, "settings_" + lang, lang, 12, app => app.ShowSettings());
                Render(dir, "game7_" + lang, lang, 7, app => app.ShowGame(7));
                Render(dir, "game20_" + lang, lang, 20, app => app.ShowGame(20));
                Render(dir, "game300_" + lang, lang, 300, app => app.ShowGame(300));
            }
            Debug.Log("[CardArrows] Screen previews written to " + dir);
        }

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

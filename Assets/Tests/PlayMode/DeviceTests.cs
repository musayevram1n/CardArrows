using System.Collections;
using System.Collections.Generic;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>
    /// Every screen on the real sizes of iPhone SE, 12 Pro and 15 Pro (same numbers as the Device Simulator):
    /// nothing under the notch or the home indicator, 8 pt from the edges, buttons at least 44 x 44 pt.
    /// </summary>
    public class DeviceTests : PlayTestBase
    {
        public struct Device
        {
            public string Name; public int W, H, Top, Bottom; public float Scale;   // pixels; Scale = pixels per point
            public override string ToString() { return Name; }
        }

        static readonly Device[] Devices =
        {
            new Device { Name = "iPhone SE", W = 750, H = 1334, Top = 0, Bottom = 0, Scale = 2 },
            new Device { Name = "iPhone 12 Pro", W = 1170, H = 2532, Top = 141, Bottom = 102, Scale = 3 },
            new Device { Name = "iPhone 15 Pro", W = 1179, H = 2556, Top = 177, Bottom = 102, Scale = 3 },
        };

        [UnityTest]
        public IEnumerator ScreensFitTheDevice([ValueSource("Devices")] Device d, [Values("en", "az")] string lang)
        {
            App.SafeAreaOverride = new Rect(0, (float)d.Bottom / d.H, 1, (float)(d.H - d.Top - d.Bottom) / d.H);
            var rt = new RenderTexture(d.W, d.H, 24);
            var cam = new GameObject("DeviceCamera").AddComponent<Camera>();
            cam.orthographic = true;
            cam.targetTexture = rt;
            App_.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
            App_.Canvas.worldCamera = cam;
            App_.Canvas.planeDistance = 10;
            Localization.Load(lang);
            for (int l = 1; l <= 45; l++) App_.Progress.RecordWin(l, 2);
            yield return null;

            var problems = new List<string>();
            var screens = new Dictionary<string, System.Action>
            {
                { "home", () => App_.ShowHome() },
                { "settings", () => App_.ShowSettings() },
                { "levels", () => App_.Show(new LevelSelectScreen(App_, 1)) },
                { "game 1", () => App_.ShowGame(1) },
                { "game 3", () => App_.ShowGame(3) },
                { "game 20", () => App_.ShowGame(20) },
                { "game 300", () => App_.ShowGame(300) },
            };
            foreach (var kv in screens)
            {
                kv.Value();
                yield return null;
                yield return null;
                Check(kv.Key, d, cam, problems);
                if (kv.Key != "game 300") continue;
                foreach (var v in Game.TappableCards())   // the biggest board, 6 x 7
                {
                    float w = PixelRect(v.Rect, cam).width / d.Scale;
                    if (w < 44f) problems.Add("game 300: cards are only " + w + " pt wide");
                    break;
                }
            }
            Object.Destroy(cam.gameObject);
            rt.Release();
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        void Check(string screen, Device d, Camera cam, List<string> problems)
        {
            // Allowed area in pixels: 8 pt from the screen edges, and out of the notch / home indicator zones.
            float m = 8 * d.Scale - 0.5f;
            float minY = Mathf.Max(m, d.Bottom - 0.5f), maxY = d.H - Mathf.Max(m, d.Top - 0.5f);
            foreach (var g in App_.Canvas.GetComponentsInChildren<Graphic>())
            {
                if (g.name == "Felt") continue;   // the background fills the whole screen
                Rect r = PixelRect(g, cam);
                if (r.xMin < m || r.xMax > d.W - m || r.yMin < minY || r.yMax > maxY)
                    problems.Add(screen + ": " + g.name + " is too close to the edge " + r);
            }
            foreach (var b in App_.Canvas.GetComponentsInChildren<Button>())
            {
                if (b.name.StartsWith("Card ")) continue;   // board cards have their own check
                Rect r = PixelRect((RectTransform)b.transform, cam);
                var pad = b.image.raycastPadding * App_.Canvas.scaleFactor;
                float w = (r.width - pad.x - pad.z) / d.Scale, h = (r.height - pad.y - pad.w) / d.Scale;
                if (w < 43.9f || h < 43.9f) problems.Add(screen + ": button " + b.name + " is only " + w + " x " + h + " pt");
            }
        }

        /// <summary>Area really drawn: for texts the size of the text, not of its box.</summary>
        static Rect PixelRect(Graphic g, Camera cam)
        {
            var t = g as Text;
            Rect box = PixelRect(g.rectTransform, cam);
            if (t == null) return box;
            if (string.IsNullOrEmpty(t.text)) return new Rect(Screen.width, 0, 0, 0) { center = box.center };
            float k = box.height / Mathf.Max(1f, g.rectTransform.rect.height);
            float w = Mathf.Min(box.width, t.preferredWidth * k), h = Mathf.Min(box.height, t.preferredHeight * k);
            float x = t.alignment == TextAnchor.MiddleLeft ? box.xMin : t.alignment == TextAnchor.MiddleRight ? box.xMax - w : box.center.x - w / 2;
            return new Rect(x, box.center.y - h / 2, w, h);
        }

        static Rect PixelRect(RectTransform rt, Camera cam)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            Vector2 min = RectTransformUtility.WorldToScreenPoint(cam, c[0]), max = min;
            for (int i = 1; i < 4; i++)
            {
                Vector2 p = RectTransformUtility.WorldToScreenPoint(cam, c[i]);
                min = Vector2.Min(min, p); max = Vector2.Max(max, p);
            }
            return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
        }
    }
}

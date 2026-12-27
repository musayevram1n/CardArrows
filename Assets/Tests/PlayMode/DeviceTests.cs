using System.Collections;
using System.Collections.Generic;
using CardArrows.UI;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>
    /// Every screen on the real sizes of iPhone SE, 12 Pro, 15 Pro, 15 Pro Max and an iPad: nothing under the notch or the home
    /// indicator, nothing outside the screen, buttons at least 44 x 44 pt, no word outside its button.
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
            new Device { Name = "iPhone SE", W = 750, H = 1334, Top = 40, Bottom = 0, Scale = 2 },
            new Device { Name = "iPhone 12 Pro", W = 1170, H = 2532, Top = 141, Bottom = 102, Scale = 3 },
            new Device { Name = "iPhone 15 Pro", W = 1179, H = 2556, Top = 177, Bottom = 102, Scale = 3 },
            new Device { Name = "iPhone 15 Pro Max", W = 1290, H = 2796, Top = 177, Bottom = 102, Scale = 3 },
            new Device { Name = "iPad", W = 1640, H = 2360, Top = 48, Bottom = 40, Scale = 2 },
        };

        Camera Emulate(Device d)
        {
            Stage.SafeAreaOverride = new Rect(0, (float)d.Bottom / d.H, 1, (float)(d.H - d.Top - d.Bottom) / d.H);
            _screen = new RenderTexture(d.W, d.H, 24);
            var cam = new GameObject("DeviceCamera").AddComponent<Camera>();
            cam.orthographic = true;
            cam.targetTexture = _screen;
            var canvas = App_.Stage.Canvas;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 10;
            App_.Stage.Refresh();
            return cam;
        }

        RenderTexture _screen;

        void EndEmulation(Camera cam)
        {
            Object.Destroy(cam.gameObject);
            _screen.Release();
        }

        /// <summary>The cards on every device and board size (task 4).</summary>
        [UnityTest]
        public IEnumerator BoardFollowsTheLayoutRules([ValueSource("Devices")] Device d, [Values(3, 19, 299)] int level)
        {
            var cam = Emulate(d);
            yield return null;
            yield return OpenLevel(level);
            yield return null;
            var area = Game.Area;
            Rect tray = GameScreen.RectIn(area, (RectTransform)area.Find("Tray")), message = GameScreen.RectIn(area, (RectTransform)area.Find("Message"));
            var cards = new List<Rect>();
            float points = 0;
            foreach (var v in Game.TappableCards()) { cards.Add(GameScreen.RectIn(area, v.Rect)); points = PixelRect(v.Rect, cam).width / d.Scale; }
            Assert.GreaterOrEqual(points, 43.9f, "cards are too small for a finger");
            for (int i = 0; i < cards.Count; i++)
            {
                Assert.AreEqual(cards[0].width, cards[i].width, 0.1f);
                Assert.AreEqual(5f / 7f, cards[i].width / cards[i].height, 0.01f);
                Assert.Less(cards[i].yMax, tray.yMin);
                if (level == 3) Assert.GreaterOrEqual(cards[i].yMin, message.yMax - 0.1f, "the lesson covers a card");
                for (int j = i + 1; j < cards.Count; j++) Assert.AreEqual(0f, HandPlacer.Overlap(cards[i], cards[j]), 0.5f, "two cards overlap");
            }
            foreach (var name in new[] { "TableCard", "Stock", "Helper Hint", "Helper Joker", "Helper Undo" })
            {
                Rect r = GameScreen.RectIn(area, (RectTransform)area.Find(name));
                Assert.IsTrue(r.xMin > tray.xMin && r.xMax < tray.xMax && r.yMin > tray.yMin && r.yMax < tray.yMax, name + " leaves the tray");
            }
            EndEmulation(cam);
        }

        [UnityTest]
        public IEnumerator ScreensFitTheDevice([ValueSource("Devices")] Device d, [Values("en", "az", "de", "ja")] string lang)
        {
            var cam = Emulate(d);
            Localization.Load(lang);
            for (int l = 1; l <= 45; l++) App_.Progress.RecordWin(l, 2);
            App_.Daily.RecordSolved(App_.Today, App_.Today);
            yield return null;

            var problems = new List<string>();
            foreach (string screen in new[] { "game 1", "game 3", "game 20", "game 300", "settings", "home", "map", "album", "shop", "daily", "city" })
            {
                if (screen.StartsWith("game")) yield return OpenLevel(int.Parse(screen.Substring(5)));
                else if (screen == "home") App_.ShowHome();
                else if (screen == "map") App_.ShowMap();
                else if (screen == "album") App_.ShowAlbum();
                else if (screen == "shop") App_.ShowShop();
                else if (screen == "daily") App_.ShowDaily();
                else if (screen == "city") App_.ShowCityCompleted(0);
                else App_.ShowSettings();
                if (screen == "settings") yield return new WaitForSecondsRealtime(0.4f);   // it opens with a movement
                yield return null;
                yield return null;
                Check(screen, d, cam, problems);
            }
            EndEmulation(cam);
            Localization.Load("en");
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        void Check(string screen, Device d, Camera cam, List<string> problems)
        {
            // Allowed area in pixels: inside the screen, and out of the notch / home indicator zones.
            float m = 4 * d.Scale - 0.5f, minY = d.Bottom - 0.5f, maxY = d.H - d.Top + 0.5f;
            bool scrolls = screen == "map" || screen == "album" || screen == "shop";
            var layer = screen == "settings" ? App_.Stage.Popups : App_.Stage.Screens;
            foreach (var t in layer.GetComponentsInChildren<TMP_Text>())
            {
                if (t.GetComponentInParent<RectMask2D>() != null) continue;
                if (t.text.Contains("{")) problems.Add(screen + ": a number is missing in '" + t.text + "'");
                Rect r = PixelRect(t.rectTransform, cam);
                float w = Mathf.Min(r.width, t.preferredWidth * r.width / Mathf.Max(1, t.rectTransform.rect.width));
                if (r.center.x - w / 2 < m || r.center.x + w / 2 > d.W - m || r.center.y < minY || r.center.y > maxY) problems.Add(screen + ": '" + t.text + "' is outside " + r);
            }
            // The upper and the lower group of a short phone come closer, but not into each other.
            if (screen == "daily") Above(screen, layer, "Calendar", "Today", cam, problems);
            if (screen == "city") Above(screen, layer, "Next", "Cta", cam, problems);
            foreach (var b in layer.GetComponentsInChildren<Button>())
            {
                float low = FindIn(layer, "TabBar") != null && b.transform.IsChildOf(FindIn(layer, "TabBar")) ? 0 : minY;   // the tab bar reaches into the zone of the home indicator
                Rect r = PixelRect((RectTransform)b.transform, cam);
                if (!scrolls && (r.xMin < m || r.xMax > d.W - m || r.yMin < low || r.yMax > maxY)) problems.Add(screen + ": " + b.name + " is outside " + r);
                var pad = b.image != null ? b.image.raycastPadding * App_.Stage.Canvas.scaleFactor : Vector4.zero;
                if (b.name.StartsWith("Card ")) pad = Vector4.zero;
                float w = (r.width - pad.x - pad.z) / d.Scale, h = (r.height - pad.y - pad.w) / d.Scale;
                if (w < 43.5f || h < 43.5f) problems.Add(screen + ": button " + b.name + " is only " + w + " x " + h + " pt");
            }
        }

        static void Above(string screen, Transform layer, string upper, string lower, Camera cam, List<string> problems)
        {
            Rect u = PixelRect((RectTransform)FindIn(layer, upper), cam), l = PixelRect((RectTransform)FindIn(layer, lower), cam);
            if (u.yMin < l.yMax) problems.Add(screen + ": " + upper + " " + u + " lies over " + lower + " " + l);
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

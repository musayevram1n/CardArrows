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
    /// Every screen on the real sizes of iPhone SE, 12 Pro, 15 Pro and 15 Pro Max (same numbers as the Device Simulator):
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
            new Device { Name = "iPhone 15 Pro Max", W = 1290, H = 2796, Top = 177, Bottom = 102, Scale = 3 },
        };

        Camera Emulate(Device d)
        {
            App.SafeAreaOverride = new Rect(0, (float)d.Bottom / d.H, 1, (float)(d.H - d.Top - d.Bottom) / d.H);
            _screen = new RenderTexture(d.W, d.H, 24);
            var cam = new GameObject("DeviceCamera").AddComponent<Camera>();
            cam.orthographic = true;
            cam.targetTexture = _screen;
            App_.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
            App_.Canvas.worldCamera = cam;
            App_.Canvas.planeDistance = 10;
            return cam;
        }

        RenderTexture _screen;
        /// <summary>The table card seen on the first level tested on each device; other levels must show it the same.</summary>
        static readonly Dictionary<string, Rect> _rowOn = new Dictionary<string, Rect>();

        void EndEmulation(Camera cam)
        {
            Object.Destroy(cam.gameObject);
            _screen.Release();
        }

        /// <summary>The layout rules of the table (GDD 14) on every device and board size.</summary>
        [UnityTest]
        public IEnumerator TableFollowsTheLayoutRules([ValueSource("Devices")] Device d, [Values(3, 19, 299)] int level)
        {
            var cam = Emulate(d);
            App_.ShowGame(level);
            yield return null;
            yield return null;
            var g = Game.Layout.Geometry;
            var root = Game.Root;
            Assert.AreEqual(level == 3 ? new Vector2Int(4, 5) : level == 19 ? new Vector2Int(5, 6) : new Vector2Int(6, 7), new Vector2Int(g.Cols, g.Rows));

            Rect top = LocalRect(root, (RectTransform)root.Find("Top")), stock = LocalRect(root, (RectTransform)root.Find("Stock"));
            float lowest = float.MaxValue;
            var all = new List<Rect> { top, stock };
            var cards = new List<Rect>();
            foreach (var v in Game.TappableCards()) { var r = LocalRect(root, v.Rect); cards.Add(r); lowest = Mathf.Min(lowest, r.yMin); }
            Assert.AreEqual(top.width, stock.width, 0.1f);   // rule 1: table card and stock alike, board cards alike, all 5:7
            Assert.AreEqual(top.height, stock.height, 0.1f);
            foreach (var r in cards)
            {
                Assert.AreEqual(cards[0].width, r.width, 0.1f);
                Assert.AreEqual(5f / 7f, r.width / r.height, 0.01f);
            }
            all.AddRange(cards);
            foreach (var b in root.GetComponentsInChildren<Button>()) if (b.name.StartsWith("Booster")) all.Add(LocalRect(root, (RectTransform)b.transform));
            Assert.AreEqual(level == 3, all.Count == 2 + Game.State.Board.Count, "boosters are in the bottom row");
            foreach (var r in all)
                Assert.IsTrue(r.xMin >= g.Safe.xMin - 0.1f && r.xMax <= g.Safe.xMax + 0.1f && r.yMin >= g.Safe.yMin - 0.1f && r.yMax <= g.Safe.yMax + 0.1f, r + " is on the frame");
            for (int i = 0; i < all.Count; i++)
                for (int j = i + 1; j < all.Count; j++) Assert.AreEqual(0f, HandPlacer.Overlap(all[i], all[j]), 0.5f, "two elements overlap");
            // rule 2: the bottom row is the same on every level of this device
            Assert.AreEqual(g.BottomCell(TableGeometry.TableCardSlot).x, top.center.x, 0.1f);
            Assert.AreEqual(g.BottomCell(TableGeometry.StockSlot).x, stock.center.x, 0.1f);
            Rect row;
            if (_rowOn.TryGetValue(d.Name, out row))
            {
                Assert.AreEqual(row.center.x, top.center.x, 0.1f, "the table card moved");
                Assert.AreEqual(row.center.y, top.center.y, 0.1f, "the table card moved");
                Assert.AreEqual(row.width, top.width, 0.1f, "the table card changed its size");
            }
            else _rowOn[d.Name] = top;
            Assert.GreaterOrEqual(lowest, top.yMax + TableGeometry.Gap * 1.5f - 0.1f);   // rule 3

            var panel = LocalRect(root, (RectTransform)root.Find("Message"));   // rule 5: nothing of the upper panel over the cards
            Assert.Greater(panel.yMin, g.Block.yMax);
            foreach (var v in Game.TappableCards())
            {
                float w = PixelRect(v.Rect, cam).width / d.Scale;
                Assert.GreaterOrEqual(w, 44f, "cards are too small for a finger");
                break;
            }
            var tray = LocalRect(root, (RectTransform)root.Find("Tray"));   // the panel of the bottom row: inside the frame, under the row
            Assert.IsTrue(tray.xMin >= g.Safe.xMin - 0.1f && tray.xMax <= g.Safe.xMax + 0.1f && tray.yMin >= g.Safe.yMin - 0.1f, "the tray is on the frame");
            Assert.IsTrue(tray.Contains(top.center) && tray.Contains(stock.center), "the tray is not under the row");
            Assert.Less(tray.yMax, lowest, "the tray reaches the board");

            // The pictures cover the whole screen, the frame ends above the home indicator (rule 6).
            var back = App_.BackdropLayer.GetChild(App_.BackdropLayer.childCount - 1);
            Rect table = PixelRect((RectTransform)back.Find("Table"), cam), city = PixelRect((RectTransform)back.Find("City"), cam);
            Assert.AreEqual(d.H, city.yMax, 1f);
            Assert.AreEqual(table.yMax, city.yMin, 1f);
            Assert.AreEqual(d.Bottom, table.yMin, 1f);
            Assert.AreEqual(d.W, table.width, 1f);
            EndEmulation(cam);
        }

        static Rect LocalRect(RectTransform root, RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            Vector2 a = root.InverseTransformPoint(c[0]), b = root.InverseTransformPoint(c[2]);
            return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
        }

        [UnityTest]
        public IEnumerator ScreensFitTheDevice([ValueSource("Devices")] Device d, [Values("en", "az")] string lang)
        {
            var cam = Emulate(d);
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
            EndEmulation(cam);
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }

        void Check(string screen, Device d, Camera cam, List<string> problems)
        {
            // Allowed area in pixels: 8 pt from the screen edges, and out of the notch / home indicator zones.
            float m = 8 * d.Scale - 0.5f;
            float minY = Mathf.Max(m, d.Bottom - 0.5f), maxY = d.H - Mathf.Max(m, d.Top - 0.5f);
            foreach (var g in App_.Canvas.GetComponentsInChildren<Graphic>())
            {
                if (g.name == "Felt" || g.transform.IsChildOf(App_.BackdropLayer)) continue;   // backgrounds fill the whole screen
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

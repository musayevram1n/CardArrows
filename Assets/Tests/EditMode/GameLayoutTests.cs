using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>The numbers of the game screen (docs/visual_integration_task.md, section 4).</summary>
    public class GameLayoutTests
    {
        static GameLayout On(int w, int h, float top, float bottom)
        {
            return GameLayout.Of(ScreenFit.Of(new Vector2(w, h), Rect.MinMaxRect(0, bottom / h, 1, 1 - top / h)));
        }

        [Test]
        public void NormalPhoneLikeMockup03()
        {
            var l = On(390, 844, 47, 34);
            Assert.IsFalse(l.Small);
            Assert.AreEqual(54, l.TitleY, 0.1f);
            Assert.AreEqual(113, l.RowY, 0.1f);
            Assert.AreEqual(148, l.MessageY(false), 0.1f);
            Assert.AreEqual(696, l.Tray.y, 0.1f);
            Assert.AreEqual(new Vector2(358, 104), l.Tray.size);
            Assert.AreEqual(195, l.SlotX(GameLayout.JokerSlot), 0.1f);
            Assert.AreEqual(58.3f, l.FirstCard(5, 6, false).width, 0.3f);
            Assert.AreEqual(49.5f, l.FirstCard(6, 7, false).width, 0.3f);
            Assert.AreEqual(70.5f, l.FirstCard(4, 5, false).width, 0.3f);
        }

        [Test]
        public void SmallPhoneLikeMockup03c()
        {
            var l = On(375, 667, 20, 0);
            Assert.IsTrue(l.Small);
            Assert.AreEqual(24, l.TitleY, 0.1f);
            Assert.AreEqual(72, l.RowY, 0.1f);
            Assert.AreEqual(577, l.Tray.y, 0.1f);
            Assert.AreEqual(new Vector2(351, 84), l.Tray.size);
            Assert.AreEqual(45.4f, l.FirstCard(6, 7, false).width, 0.3f);
        }

        [Test]
        public void CardsNeverTouchTheMessageOrTheTrayAndAreBigEnoughForAFinger(
            [Values("390 844 47 34", "375 667 20 0", "375 812 44 34", "430 932 59 34", "393 852 59 34", "820 1180 24 20")] string device)
        {
            var n = System.Array.ConvertAll(device.Split(' '), int.Parse);
            var fit = ScreenFit.Of(new Vector2(n[0], n[1]), Rect.MinMaxRect(0, (float)n[3] / n[1], 1, 1 - (float)n[2] / n[1]));
            var l = GameLayout.Of(fit);
            foreach (var size in new[] { new Vector2Int(4, 5), new Vector2Int(5, 6), new Vector2Int(5, 7), new Vector2Int(6, 7) })
                foreach (bool lesson in new[] { false, true })
                {
                    if (lesson && size.y == 7) continue;   // lessons are only on levels 1 to 3 and 11: at most 5 x 6
                    string where = device + " " + size + (lesson ? " with a lesson" : "");
                    var c = l.FirstCard(size.x, size.y, lesson);
                    float bottom = c.y + size.y * c.height + (size.y - 1) * l.Gap, right = c.x + size.x * c.width + (size.x - 1) * l.Gap;
                    Assert.AreEqual(1.4f, c.height / c.width, 0.001f, where);
                    Assert.GreaterOrEqual(c.y, l.MessageY(lesson) + (l.Small && !lesson ? 0 : 24), where);
                    Assert.LessOrEqual(bottom, l.Tray.y - 5.9f, where);
                    Assert.GreaterOrEqual(c.x, 7.9f, where);
                    Assert.AreEqual(l.Width - right, c.x, 0.1f, where + ": not in the middle");
                    float points = c.width * l.Scale * fit.Scale;   // pixels of the test screen are points
                    Assert.GreaterOrEqual(points, 44f, where + ": too small for a finger");
                    Assert.LessOrEqual(l.Tray.yMax, l.Bottom, where);
                }
        }
    }
}

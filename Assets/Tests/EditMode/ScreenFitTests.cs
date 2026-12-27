using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    public class ScreenFitTests
    {
        static ScreenFit Fit(float w, float h, float top, float bottom, float pixelsPerPoint)
        {
            return ScreenFit.Of(new Vector2(w, h) * pixelsPerPoint, Rect.MinMaxRect(0, bottom / h, 1, 1 - top / h));
        }

        [Test]
        public void TheMockupSizeIsOneToOne()
        {
            var f = Fit(390, 844, 47, 34, 3);
            Assert.AreEqual(3f, f.Scale, 0.001f);
            Assert.AreEqual(new Vector2(390, 844), f.Size);
            Assert.AreEqual(0f, f.TopShift, 0.01f);
            Assert.AreEqual(0f, f.BottomShift, 0.01f);
            Assert.IsFalse(f.Small);
        }

        [Test]
        public void TheSmallPhoneIsAboutSevenPercentSmallerAndHasItsOwnGameLayout()
        {
            var f = Fit(375, 667, 20, 0, 2);
            Assert.IsTrue(f.Small);
            Assert.AreEqual(0.924f, f.Scale / 2, 0.002f);
            Assert.GreaterOrEqual(f.Size.x, 390f);
            Assert.AreEqual(700f, f.Size.y - f.SafeTop - f.SafeBottom, 0.1f);
            Assert.AreEqual(375f, f.Size.x / f.GameScale, 0.1f, "the small game layout is 375 wide");
            Assert.AreEqual(667f, f.Size.y / f.GameScale, 0.5f);
        }

        [Test]
        public void OnlyTheSmallPhoneUsesTheFreeSpaceUnderTheButton()
        {
            var se = Fit(375, 667, 20, 0, 2);
            Assert.Greater(se.FreeBottomShift, se.BottomShift + 60f);
            Assert.Less(730f + se.FreeBottomShift, se.Size.y - 20f, "the button (it ends at 730) stays on the screen");
            foreach (var d in new[] { new Vector4(390, 844, 47, 34), new Vector4(393, 852, 59, 34), new Vector4(430, 932, 59, 34), new Vector4(820, 1180, 24, 20) })
            {
                var f = Fit(d.x, d.y, d.z, d.w, 3);
                Assert.Less(f.FreeBottomShift - f.BottomShift, 12f, d.ToString());
            }
        }

        [Test]
        public void OtherPhonesKeepTheSizesAndOnlyTheFreeSpaceChanges()
        {
            foreach (var d in new[] { new Vector4(375, 812, 50, 34), new Vector4(393, 852, 59, 34), new Vector4(402, 874, 62, 34), new Vector4(430, 932, 59, 34), new Vector4(440, 956, 62, 34) })
            {
                var f = Fit(d.x, d.y, d.z, d.w, 3);
                Assert.IsFalse(f.Small, d.ToString());
                Assert.AreEqual(390f, f.Size.x, 0.1f, d.ToString());
                Assert.GreaterOrEqual(f.Size.y - f.SafeTop - f.SafeBottom, ScreenFit.MinSafeHeight, d.ToString());
            }
        }

        [Test]
        public void TabletsShowTheColumnInTheMiddle()
        {
            foreach (var d in new[] { new Vector2(744, 1133), new Vector2(820, 1180), new Vector2(1024, 1366) })
            {
                var f = Fit(d.x, d.y, 24, 20, 2);
                Assert.IsFalse(f.Small);
                Assert.AreEqual(844f, f.Size.y, 0.1f);
                Assert.Greater(f.Size.x, 500f);
            }
        }
    }
}

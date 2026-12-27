using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    public class TouchAreaTests
    {
        [Test]
        public void SmallButtonGetsALargerTouchAreaAndABigOneStays()
        {
            var root = new GameObject("Root", typeof(RectTransform), typeof(Canvas));
            var b = Kit.Area(root.transform, "Small", 0, 0, 100, 30, null);
            Assert.AreEqual(new Vector4(0, -9, 0, -9), b.image.raycastPadding);
            Kit.Place((RectTransform)b.transform, 0, 0, 100, 60);
            Assert.AreEqual(Vector4.zero, b.image.raycastPadding);
            Object.DestroyImmediate(root);
        }
    }
}

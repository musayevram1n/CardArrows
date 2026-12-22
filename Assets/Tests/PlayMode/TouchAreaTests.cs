using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    public class TouchAreaTests
    {
        [Test]
        public void SmallButtonGetsALargerTouchAreaAndABigOneStays()
        {
            var root = new GameObject("Root", typeof(RectTransform), typeof(Canvas));
            var b = UiFactory.TextButton(root.transform, "Small", Vector2.zero, Vector2.zero, "", 30, Color.black, Color.white);
            UiFactory.Place((RectTransform)b.transform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(220, 96));
            Assert.AreEqual(new Vector4(0, -16, 0, -16), b.image.raycastPadding);   // 96 + 2 * 16 = 128 units = 44 pt on the SE
            UiFactory.Place((RectTransform)b.transform, Vector2.zero, Vector2.zero, Vector2.zero, new Vector2(300, 190));
            Assert.AreEqual(Vector4.zero, b.image.raycastPadding);
            Object.DestroyImmediate(root);
        }
    }
}

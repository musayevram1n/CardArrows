using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>The pictures in Assets/Art are complete, cut and compressed for phones.</summary>
    public class ArtTests
    {
        const string Dir = "Assets/Art/Resources/";

        [Test]
        public void CardsAreExactlyFiveBySevenWithTransparentCorners()
        {
            foreach (var name in new[] { "card_face", "card_back" })
            {
                var t = Read(name + ".png");
                Assert.AreEqual(t.width * 7, t.height * 5, name);
                Assert.AreEqual(0f, t.GetPixel(0, 0).a, 0.01f, name + " corner");
                foreach (var p in new[] { new Vector2Int(0, t.height / 2), new Vector2Int(t.width - 1, t.height / 2), new Vector2Int(t.width / 2, 0), new Vector2Int(t.width / 2, t.height - 1), new Vector2Int(t.width / 2, t.height / 2) })
                    Assert.Greater(t.GetPixel(p.x, p.y).a, 0.95f, name + " has a transparent margin at " + p);
            }
        }

        [Test]
        public void ArrowIsCentredInASquare()
        {
            var t = Read("arrow.png");
            Assert.AreEqual(t.width, t.height);
            int x0 = t.width, x1 = 0, y0 = t.height, y1 = 0;
            for (int y = 0; y < t.height; y++)
                for (int x = 0; x < t.width; x++)
                    if (t.GetPixel(x, y).a > 0.5f) { x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); }
            Assert.AreEqual(t.width - 1, x0 + x1, 3);
            Assert.AreEqual(t.height - 1, y0 + y1, 3);
            Assert.Less(y0, t.height * 0.03f, "transparent margin");
        }

        [Test]
        public void EveryPictureUsesAstcOnPhones()
        {
            var files = Directory.GetFiles(Dir);
            int count = 0;
            foreach (var f in files)
            {
                if (f.EndsWith(".meta")) continue;
                count++;
                var imp = (TextureImporter)AssetImporter.GetAtPath(f.Replace('\\', '/'));
                foreach (var platform in new[] { "iPhone", "Android" })
                {
                    var s = imp.GetPlatformTextureSettings(platform);
                    Assert.IsTrue(s.overridden, f);
                    StringAssert.StartsWith("ASTC", s.format.ToString(), f);
                }
            }
            Assert.GreaterOrEqual(count, 5);
        }

        [Test]
        public void EveryCityHasPicturesOrUsesThoseOfBaku()
        {
            for (int i = 0; i < CardArrows.Meta.Cities.Count; i++)
            {
                string city = CardArrows.Meta.Cities.Keys[i];
                foreach (var kind in new[] { "bg", "table" })
                {
                    var t = kind == "bg" ? CardArrows.UI.Art.Background(i) : CardArrows.UI.Art.Table(i);
                    Assert.IsNotNull(t, kind + " " + city);
                    bool own = File.Exists(Dir + CardArrows.UI.Art.FileName(kind, city) + ".jpg");
                    Assert.AreEqual(CardArrows.UI.Art.FileName(kind, own ? city : "baku"), t.name);
                }
            }
        }

        static Texture2D Read(string file)
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(Dir + file));
            return t;
        }
    }
}

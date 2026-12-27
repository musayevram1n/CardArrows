using System.Collections.Generic;
using System.IO;
using CardArrows.EditorTools;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>The pictures in Assets/Art are exactly the FINAL list of ASSETS_FINAL.md, with the right import settings.</summary>
    public class ArtTests
    {
        const string Dir = ArtImporter.To;

        static IEnumerable<string> Listed()
        {
            foreach (var folder in ArtImporter.Files())
                foreach (var file in folder.Value) yield return Dir + folder.Key + "/" + file;
            yield return ArtImporter.Branding + "app_icon_v1.png";
        }

        [Test]
        public void EveryFinalPictureIsThereAndNothingElse()
        {
            var listed = new HashSet<string>(Listed());
            foreach (var f in listed) Assert.IsTrue(File.Exists(f), "missing: " + f);
            foreach (var f in Directory.GetFiles(ArtTextureSettings.Folder, "*", SearchOption.AllDirectories))
            {
                string path = f.Replace('\\', '/');
                if (!path.EndsWith(".png") && !path.EndsWith(".jpg")) continue;
                Assert.IsTrue(listed.Contains(path), "not in the FINAL list (deprecated?): " + path);
            }
        }

        [Test]
        public void PicturesAreSpritesWithoutMipmapsInAstc6x6()
        {
            foreach (var f in Listed())
            {
                var imp = (TextureImporter)AssetImporter.GetAtPath(f);
                Assert.AreEqual(TextureImporterType.Sprite, imp.textureType, f);
                Assert.IsFalse(imp.mipmapEnabled, f);
                int limit = f.Contains("/Backgrounds/") || f.Contains("/Tables/") ? 2048 : 1024;
                Assert.LessOrEqual(imp.maxTextureSize, limit, f);
                foreach (var platform in new[] { "iPhone", "Android" })
                {
                    var s = imp.GetPlatformTextureSettings(platform);
                    Assert.IsTrue(s.overridden, f);
                    Assert.AreEqual(TextureImporterFormat.ASTC_6x6, s.format, f);
                    Assert.LessOrEqual(s.maxTextureSize, limit, f);
                }
                var settings = new TextureImporterSettings();
                imp.ReadTextureSettings(settings);
                Assert.AreEqual(SpriteMeshType.FullRect, settings.spriteMeshType, f);
                Assert.AreEqual((int)SpriteAlignment.Center, settings.spriteAlignment, f);
            }
        }

        [Test]
        public void SlicedPicturesHaveTheBordersOfTheList()
        {
            // left, top, right, bottom in source pixels
            Check("btn_gold_v1", 156, 150, 156, 150); Check("btn_navy_v1", 156, 150, 156, 150); Check("btn_green_v1", 156, 150, 156, 150);
            Check("pill_v1", 150, 148, 150, 148); Check("progress_bar_v1", 79, 78, 79, 78); Check("popup_frame_v1", 215, 215, 215, 215);
            Check("info_box", 130, 118, 130, 118); Check("info_box_frame", 130, 118, 130, 118);
            Check("tabbar_bg", 170, 175, 170, 40); Check("tray_v2", 150, 160, 150, 40); Check("btn_square_v1", 90, 90, 90, 90);
        }

        static void Check(string name, float left, float top, float right, float bottom)
        {
            var imp = (TextureImporter)AssetImporter.GetAtPath(Dir + "UI/" + name + ".png");
            Assert.AreEqual(new Vector4(left, bottom, right, top), imp.spriteBorder, name);
            // A picture that was made smaller keeps its size in units, so the scale in ASSETS_FINAL.md stays right.
            int w, h;
            imp.GetSourceTextureWidthAndHeight(out w, out h);
            var sprite = Art.Ui(name);
            Assert.AreEqual(w, sprite.rect.width / sprite.pixelsPerUnit * 100, w * 0.005f, name + " width in units");
            Assert.AreEqual(left, sprite.border.x / sprite.pixelsPerUnit * 100, 1f, name + " border in units");
        }

        [Test]
        public void CardsAreExactlyFiveBySevenWithTransparentCorners()
        {
            foreach (var name in new[] { "card_face_v2", "card_back_v3", "card_joker_v1" })
            {
                int e = name == "card_back_v3" ? 2 : 0;   // the back has a soft edge
                var t = Read("Cards/" + name + ".png");
                Assert.AreEqual(t.width * 7, t.height * 5, name);
                Assert.AreEqual(0f, t.GetPixel(0, 0).a, 0.01f, name + " corner");
                foreach (var p in new[] { new Vector2Int(e, t.height / 2), new Vector2Int(t.width - 1 - e, t.height / 2), new Vector2Int(t.width / 2, e), new Vector2Int(t.width / 2, t.height - 1 - e), new Vector2Int(t.width / 2, t.height / 2) })
                    Assert.Greater(t.GetPixel(p.x, p.y).a, 0.95f, name + " has a transparent margin at " + p);
            }
        }

        /// <summary>The sizes in the mockups are those of the visible picture; an empty margin would make an icon too small.</summary>
        [Test]
        public void IconsConfettiAndSparklesHaveNoEmptyMargins()
        {
            var files = ArtImporter.Files();
            foreach (var folder in new[] { "Icons", "FX" })
                foreach (var file in files[folder])
                {
                    var t = Read(folder + "/" + file);
                    var px = t.GetPixels32();
                    int x0 = t.width, x1 = 0, y0 = t.height, y1 = 0;
                    for (int y = 0; y < t.height; y++)
                        for (int x = 0; x < t.width; x++)
                            if (px[y * t.width + x].a > 128) { x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y); }
                    Assert.LessOrEqual(Mathf.Max(Mathf.Max(x0, t.width - 1 - x1), Mathf.Max(y0, t.height - 1 - y1)), 3, file);
                    Object.DestroyImmediate(t);
                }
        }

        [Test]
        public void ArrowIsCentredInASquare()
        {
            var t = Read("Cards/arrow_v1.png");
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
        public void EveryCityHasItsOwnBackgroundTableAndPostcard()
        {
            for (int i = 0; i < Cities.Count; i++)
            {
                string city = Cities.Keys[i];
                Assert.AreEqual(Art.BackgroundFile(city), Art.Background(i).name);
                Assert.AreEqual(Art.TableFile(city), Art.Table(i).name);
                Assert.AreEqual(Art.PostcardFile(city), Art.Postcard(i).name);
            }
            Assert.AreEqual("bg_baku_v4", Art.BackgroundFile("baku"));
        }

        [Test]
        public void EveryIconRankAndSuitIsFound()
        {
            foreach (UiIcon icon in System.Enum.GetValues(typeof(UiIcon))) Assert.IsNotNull(Art.IconSprite(icon), icon.ToString());
            for (int r = 1; r <= 13; r++) Assert.AreEqual(345f, Art.Rank(r).rect.height / Art.Rank(r).pixelsPerUnit * 100, 4f, "all ranks have one height");
            for (int s = 0; s < 4; s++) Assert.IsNotNull(Art.Suit(s));
        }

        static Texture2D Read(string file)
        {
            var t = new Texture2D(2, 2);
            t.LoadImage(File.ReadAllBytes(Dir + file));
            return t;
        }
    }
}

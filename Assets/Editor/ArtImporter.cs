// Prepares the pictures of Art/Incoming for the game (menu: CardArrows > Import art) and sets how Unity compresses them.
#if UNITY_EDITOR
using System.IO;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    public static class ArtImporter
    {
        const string From = "Art/Incoming/";
        public const string To = "Assets/Art/Resources/";
        const byte Solid = 200;   // more opaque than this belongs to the picture

        [MenuItem("CardArrows/Import art")]
        public static void Import()
        {
            Directory.CreateDirectory(To);
            Save("card_face", Card(Load("card_face_v2.png"), 480));
            Save("card_back", Card(Load("card_back_v3.png"), 480));
            Save("arrow", Square(Load("arrow_v1.png"), 256));
            // Panels: their glow and stray pixels around the gold frame are cut off; Unity 9-slices them (see Borders).
            Save(Art.ButtonFile, Panel(Load("button_v1.png"), 256));
            Save(Art.PlateFile, Panel(Load("plate_v1.png"), 640));
            Save(Art.TrayFile, Panel(Load("tray_v1.png"), 640));
            foreach (UiIcon icon in System.Enum.GetValues(typeof(UiIcon)))
                Save(Art.IconFile(icon), Fit(Load(Art.IconFile(icon) + "_v1.png"), 192));
            foreach (var kind in new[] { "bg", "table" })   // every city: bg_[city]_v1, table_[city]_v1
                foreach (var file in Directory.GetFiles(From, kind + "_*_v1.jpg"))
                    File.Copy(file, To + Path.GetFileName(file), true);
            AssetDatabase.Refresh();
            Debug.Log("[CardArrows] Art written to " + To);
        }

        static Texture2D Load(string name)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            t.LoadImage(File.ReadAllBytes(From + name));
            return t;
        }

        static void Save(string name, Texture2D t) { File.WriteAllBytes(To + name + ".png", t.EncodeToPNG()); }

        /// <summary>The solid part of a picture (its transparent margins cut off).</summary>
        static RectInt Bounds(Color32[] px, int w, int h)
        {
            int x0 = w, y0 = h, x1 = -1, y1 = -1;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (px[y * w + x].a <= Solid) continue;
                    x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y);
                }
            return new RectInt(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
        }

        /// <summary>Exactly 5:7, opaque, with clean rounded corners of the size all cards share.</summary>
        static Texture2D Card(Texture2D src, int w)
        {
            int h = w * 7 / 5;
            var px = src.GetPixels32();
            var b = Bounds(px, src.width, src.height);
            float r = w * Art.CornerShare, rim = w * 0.012f;
            var result = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    // The outermost pixels of the source are mixed with its old background: take the colour a little further inside.
                    float cx = x + 0.5f, cy = y + 0.5f;
                    float ax = Mathf.Clamp(cx, r, w - r), ay = Mathf.Clamp(cy, r, h - r);
                    var off = Vector2.ClampMagnitude(new Vector2(cx - ax, cy - ay), r - rim);
                    Color c = Average(px, src.width, b, (ax + off.x) / w, (ay + off.y) / h, (float)b.width / w, (float)b.height / h);
                    c.a = Art.RoundedAlpha(cx, cy, w, h, r);
                    result[y * w + x] = c;
                }
            return Make(result, w, h);
        }

        /// <summary>Centred in a square, so that it keeps its size and place when it is turned.</summary>
        static Texture2D Square(Texture2D src, int size)
        {
            var px = src.GetPixels32();
            var b = Bounds(px, src.width, src.height);
            for (int i = 0; i < px.Length; i++) if (px[i].a <= Solid) px[i].a = 0; else px[i].a = 255;
            float side = Mathf.Max(b.width, b.height) * 1.02f, step = side / size;
            var square = new Rect(b.center.x - side / 2, b.center.y - side / 2, side, side);
            var result = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                    result[y * size + x] = Average(px, src.width, square, (x + 0.5f) / size, (y + 0.5f) / size, step, step);
            return Make(result, size, size);
        }

        /// <summary>The solid part only (glow and stray pixels outside it are dropped), scaled to this width.</summary>
        static Texture2D Panel(Texture2D src, int width)
        {
            var px = src.GetPixels32();
            var b = Bounds(px, src.width, src.height);
            int height = Mathf.RoundToInt(width * (float)b.height / b.width);
            return Resample(px, src.width, new Rect(b.x, b.y, b.width, b.height), width, height);
        }

        /// <summary>An icon (already cut out) centred in a transparent square, keeping its proportions and soft edges.</summary>
        static Texture2D Fit(Texture2D src, int size)
        {
            var px = src.GetPixels32();
            float side = Mathf.Max(src.width, src.height);
            var square = new Rect((src.width - side) / 2, (src.height - side) / 2, side, side);
            return Resample(px, src.width, square, size, size);
        }

        static Texture2D Resample(Color32[] px, int srcWidth, Rect area, int w, int h)
        {
            var result = new Color32[w * h];
            float stepX = area.width / w, stepY = area.height / h;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    result[y * w + x] = Average(px, srcWidth, area, (x + 0.5f) / w, (y + 0.5f) / h, stepX, stepY);
            return Make(result, w, h);
        }

        /// <summary>Mean colour (weighted by opacity) of the source pixels under one new pixel.</summary>
        static Color Average(Color32[] px, int width, RectInt area, float u, float v, float stepX, float stepY)
        {
            return Average(px, width, new Rect(area.x, area.y, area.width, area.height), u, v, stepX, stepY);
        }

        static Color Average(Color32[] px, int width, Rect area, float u, float v, float stepX, float stepY)
        {
            int height = px.Length / width, n = 0;
            float cx = area.x + u * area.width, cy = area.y + v * area.height, r = 0, g = 0, b = 0, a = 0;
            for (int y = Mathf.FloorToInt(cy - stepY / 2); y < Mathf.CeilToInt(cy + stepY / 2); y++)
                for (int x = Mathf.FloorToInt(cx - stepX / 2); x < Mathf.CeilToInt(cx + stepX / 2); x++)
                {
                    n++;
                    if (x < 0 || y < 0 || x >= width || y >= height) continue;
                    var p = px[y * width + x];
                    r += p.r * p.a; g += p.g * p.a; b += p.b * p.a; a += p.a;
                }
            return a <= 0 ? new Color(0, 0, 0, 0) : new Color(r / a / 255f, g / a / 255f, b / a / 255f, a / n / 255f);
        }

        static Texture2D Make(Color32[] px, int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(px);
            t.Apply();
            return t;
        }
    }

    /// <summary>Every picture in Assets/Art: sprite, original size, ASTC on phones.</summary>
    sealed class ArtTextureSettings : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Art/")) return;
            var imp = (TextureImporter)assetImporter;
            bool big = assetPath.EndsWith(".jpg");   // full-screen pictures
            imp.textureType = TextureImporterType.Sprite;
            imp.spriteImportMode = SpriteImportMode.Single;
            var s = new TextureImporterSettings();
            imp.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            imp.SetTextureSettings(s);
            imp.spriteBorder = Border(Path.GetFileNameWithoutExtension(assetPath));
            imp.npotScale = TextureImporterNPOTScale.None;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.alphaIsTransparency = !big;
            imp.mipmapEnabled = !big;   // cards are drawn much smaller than the picture
            imp.filterMode = big ? FilterMode.Bilinear : FilterMode.Trilinear;
            imp.maxTextureSize = 4096;
            foreach (var platform in new[] { "iPhone", "Android" })
                imp.SetPlatformTextureSettings(new TextureImporterPlatformSettings
                {
                    name = platform, overridden = true, maxTextureSize = 4096,
                    format = big ? TextureImporterFormat.ASTC_6x6 : TextureImporterFormat.ASTC_4x4,
                });
        }

        /// <summary>9-slice borders (left, bottom, right, top) in pixels of the imported picture: corners and ornaments never stretch.</summary>
        static Vector4 Border(string file)
        {
            if (file == Art.ButtonFile) return new Vector4(40, 40, 40, 40);     // 256 x 256: the rounded gold corners
            if (file == Art.PlateFile) return new Vector4(96, 30, 96, 30);      // 640 x 137: the ornaments at both ends
            if (file == Art.TrayFile) return new Vector4(28, 28, 28, 28);       // 640 x 161: the rounded corners
            return Vector4.zero;
        }
    }
}
#endif

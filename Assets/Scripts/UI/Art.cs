using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// The art files in Assets/Art/Resources, loaded by name. A city needs two files, bg_[city]_v1 and table_[city]_v1
    /// (city = its key in Cities.Keys); until a city has its own, the ones of Baku are used. No code change is needed to add a city.
    /// </summary>
    public static class Art
    {
        /// <summary>Corner radius of the card art as a share of the card width (the importer cuts every card to it).</summary>
        public const float CornerShare = 0.05f;
        /// <summary>Ivory border around the card back, as a share of the card width.</summary>
        public const float BackBorder = 0.045f;

        static Sprite _shape;

        public static Sprite Face { get { return Resources.Load<Sprite>("card_face"); } }
        public static Sprite Back { get { return Resources.Load<Sprite>("card_back"); } }
        /// <summary>Points up.</summary>
        public static Sprite Arrow { get { return Resources.Load<Sprite>("arrow"); } }

        public static Texture2D Background(int cityIndex) { return ForCity("bg", cityIndex); }
        public static Texture2D Table(int cityIndex) { return ForCity("table", cityIndex); }

        public static string FileName(string kind, string city) { return kind + "_" + city + "_v1"; }

        static Texture2D ForCity(string kind, int cityIndex)
        {
            var own = Resources.Load<Texture2D>(FileName(kind, Cities.Keys[cityIndex]));
            return own != null ? own : Resources.Load<Texture2D>(FileName(kind, Cities.Keys[0]));
        }

        /// <summary>White 5:7 card outline with the same corners as the face; tinted ivory it is the border of the card back.</summary>
        public static Sprite CardShape
        {
            get
            {
                if (_shape != null) return _shape;
                const int w = 320, h = 448;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
                var px = new Color32[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255 * RoundedAlpha(x + 0.5f, y + 0.5f, w, h, w * CornerShare)));
                tex.SetPixels32(px);
                tex.Apply(true, false);
                _shape = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
                return _shape;
            }
        }

        /// <summary>Opacity of a pixel centre in a w x h rounded rectangle with a smooth edge.</summary>
        public static float RoundedAlpha(float x, float y, float w, float h, float r)
        {
            float dx = Mathf.Max(r - x, x - (w - r), 0f), dy = Mathf.Max(r - y, y - (h - r), 0f);
            return Mathf.Clamp01(r - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
        }
    }
}

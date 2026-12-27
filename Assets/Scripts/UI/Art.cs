using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Icons of the interface: Icons/icon_[name]_v2.</summary>
    public enum UiIcon
    {
        Hint, Joker, Undo, Home, Restart, Back, Settings, Map, Album, Shop, Sound, Music, Vibration, Globe, Lock, Video, Gift, Timer, Calendar,
        Mappin, Trophy, Shield, Warning, Info, Check, Plus, Star, StarEmpty, Heart, HeartRed, HeartEmpty, Coin, Sparkle
    }

    /// <summary>
    /// The pictures of Assets/Art/Resources, loaded by name (list: Art/Incoming/ASSETS_FINAL.md).
    /// A city has three: background, table and postcard; they always come from the same city index.
    /// </summary>
    public static class Art
    {
        /// <summary>Corner radius of a card as a share of its width (the importer cuts every card to it).</summary>
        public const float CornerShare = 0.1072f;
        /// <summary>Ivory border around the card back, as a share of the card width.</summary>
        public const float BackBorder = 0.045f;
        public const int ConfettiCount = 21, SparkleCount = 6;

        /// <summary>Any picture by folder and file name, e.g. "UI/btn_gold_v1".</summary>
        public static Sprite Get(string path)
        {
            var s = Resources.Load<Sprite>(path);
            if (s == null) Debug.LogError("[CardArrows] Picture is missing: " + path);
            return s;
        }

        public static Sprite Ui(string name) { return Get("UI/" + name); }
        public static Sprite Card(string name) { return Get("Cards/" + name); }

        public static Sprite Face { get { return Card("card_face_v2"); } }
        public static Sprite Back { get { return Card("card_back_v3"); } }
        /// <summary>Points up.</summary>
        public static Sprite Arrow { get { return Card("arrow_v1"); } }

        static readonly string[] SuitNames = { "spade", "heart", "diamond", "club" };
        /// <summary>Already coloured.</summary>
        public static Sprite Suit(int suit) { return Card("suit_" + SuitNames[suit]); }
        /// <summary>White, tinted by code; all ranks share one height and one baseline.</summary>
        public static Sprite Rank(int rank) { return Card("rank_" + Theme.Ranks[rank]); }

        /// <summary>Square navy button with a gold frame.</summary>
        public static Sprite Button { get { return Ui("btn_square_v1"); } }
        /// <summary>Wide plate with gold ornaments at both ends, for titles.</summary>
        public static Sprite Plate { get { return Ui("title_plate_v2"); } }
        /// <summary>Dark panel behind the bottom row of the game.</summary>
        public static Sprite Tray { get { return Ui("tray_v2"); } }

        public static string IconFile(UiIcon icon)
        {
            string name = "";
            foreach (char c in icon.ToString()) name += char.IsUpper(c) ? "_" + char.ToLowerInvariant(c) : c.ToString();
            return "icon" + name + "_v2";
        }

        /// <summary>A painted icon; shown untinted (Image.color white), grey when switched off.</summary>
        public static Sprite IconSprite(UiIcon icon) { return Get("Icons/" + IconFile(icon)); }

        // ---------- cities ----------

        public static string BackgroundFile(string city) { return "bg_" + city + (city == "baku" ? "_v4" : "_v1"); }
        public static string TableFile(string city) { return "table_" + city + "_v1"; }
        public static string PostcardFile(string city) { return "postcard_" + city + "_v1"; }

        public static Sprite Background(int cityIndex) { return ForCity("Backgrounds/", BackgroundFile, cityIndex); }
        public static Sprite Table(int cityIndex) { return ForCity("Tables/", TableFile, cityIndex); }
        public static Sprite Postcard(int cityIndex) { return ForCity("Postcards/", PostcardFile, cityIndex); }

        /// <summary>The picture of this city; if a new city has none yet, that of the first city.</summary>
        static Sprite ForCity(string folder, System.Func<string, string> file, int cityIndex)
        {
            var own = Resources.Load<Sprite>(folder + file(Cities.Keys[cityIndex]));
            return own != null ? own : Get(folder + file(Cities.Keys[0]));
        }

        // ---------- drawn by code ----------

        static Sprite _shape;

        /// <summary>
        /// White 5:7 card outline with the same corners as the face; tinted ivory it is the border of the card back. The two empty
        /// pixels around it keep the edge smooth when a card is turned.
        /// </summary>
        public static Sprite CardShape
        {
            get
            {
                if (_shape != null) return _shape;
                const int w = 320, h = 448, edge = 2;
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear };
                var px = new Color32[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                        px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(255 * RoundedAlpha(x + 0.5f - edge, y + 0.5f - edge, w - 2 * edge, h - 2 * edge, w * CornerShare)));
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

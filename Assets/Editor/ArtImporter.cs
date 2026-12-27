// Copies the final pictures of Art/Incoming (see ASSETS_FINAL.md) into the game. Menu: CardArrows > Import art.
#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using CardArrows.Meta;
using CardArrows.UI;
using UnityEditor;
using UnityEngine;

namespace CardArrows.EditorTools
{
    public static class ArtImporter
    {
        const string From = "Art/Incoming/";
        public const string To = "Assets/Art/Resources/";
        /// <summary>Not loaded by the game itself: only the App Store icon.</summary>
        public const string Branding = "Assets/Art/Branding/";
        const byte Solid = 200;   // more opaque than this belongs to the picture
        const byte Seen = 20;     // more opaque than this can be seen, also a soft edge
        /// <summary>Near the size on the screen: there are no mipmaps, and the thin golden line would look rough if it was shrunk while drawing.</summary>
        const int CardWidth = 240;

        /// <summary>Every FINAL picture by folder, exactly the list of ASSETS_FINAL.md. Nothing else may be in Assets/Art.</summary>
        public static Dictionary<string, List<string>> Files()
        {
            var d = new Dictionary<string, List<string>>
            {
                { "Backgrounds", new List<string>() }, { "Tables", new List<string>() }, { "Postcards", new List<string>() },
                { "Cards", Names("card_face_v2 card_back_v3 card_joker_v1 card_ice_overlay_v1 card_glow_red card_glow_gold arrow_v1 arrow_light_v1 " +
                    "suit_spade suit_heart suit_diamond suit_club rank_A rank_2 rank_3 rank_4 rank_5 rank_6 rank_7 rank_8 rank_9 rank_10 rank_J rank_Q rank_K") },
                { "UI", Names("btn_gold_v1 btn_navy_v1 btn_green_v1 btn_close_v1 btn_round_v1 btn_square_v1 popup_frame_v1 pill_v1 progress_bar_v1 badge_v1 " +
                    "toggle_on_v1 toggle_off_v1 tabbar_bg title_plate_v2 tray_v2 photo_frame_v1 photo_frame_mask_v1 divider_v1 ribbon_hard ribbon_veryhard " +
                    "level_node_open level_node_current level_node_locked path_dot tutorial_hand info_box info_box_frame fade_left_v1 " +
                    "cal_day_done cal_day_today cal_day_missed cal_day_future arrow_gold") },
                { "Icons", Names("icon_hint_v2 icon_joker_v2 icon_undo_v2 icon_home_v2 icon_restart_v2 icon_back_v2 icon_settings_v2 icon_map_v2 icon_album_v2 " +
                    "icon_shop_v2 icon_sound_v2 icon_music_v2 icon_vibration_v2 icon_globe_v2 icon_lock_v2 icon_video_v2 icon_gift_v2 icon_timer_v2 icon_calendar_v2 " +
                    "icon_mappin_v2 icon_trophy_v2 icon_shield_v2 icon_warning_v2 icon_info_v2 icon_check_v2 icon_plus_v2 icon_star_v2 icon_star_empty_v2 " +
                    "icon_heart_v2 icon_heart_red_v2 icon_heart_empty_v2 icon_coin_v2 icon_sparkle_v2") },
                { "Digits", Names("digit_0 digit_1 digit_2 digit_3 digit_4 digit_5 digit_6 digit_7 digit_8 digit_9 digit_plus digit_times digit_slash digit_colon") },
                { "Shop", Names("shop_coins_s shop_coins_m shop_coins_l shop_noads shop_chest") },
                { "FX", new List<string>() },
                { "Branding", Names("logo_v2") },
            };
            foreach (var city in Cities.Keys)
            {
                d["Backgrounds"].Add(Art.BackgroundFile(city) + ".jpg");
                d["Tables"].Add(Art.TableFile(city) + ".jpg");
                d["Postcards"].Add(Art.PostcardFile(city) + ".jpg");
            }
            for (int i = 1; i <= Art.ConfettiCount; i++) d["FX"].Add("fx_confetti_" + i.ToString("00") + ".png");
            for (int i = 1; i <= Art.SparkleCount; i++) d["FX"].Add("fx_sparkle_" + i.ToString("00") + ".png");
            return d;
        }

        static List<string> Names(string list)
        {
            var names = new List<string>();
            foreach (var n in list.Split(' ')) names.Add(n + ".png");
            return names;
        }

        [MenuItem("CardArrows/Import art")]
        public static void Import()
        {
            foreach (var folder in Files())
            {
                Directory.CreateDirectory(To + folder.Key);
                foreach (var file in folder.Value) Copy(file, To + folder.Key + "/" + file);
            }
            Directory.CreateDirectory(Branding);
            Copy("app_icon_v1.png", Branding + "app_icon_v1.png");
            AssetDatabase.Refresh();
            Debug.Log("[CardArrows] Art written to " + To);
        }

        /// <summary>
        /// Every picture is cut at its visible edge, as in the mockups. Most files of Art/Incoming are cut already and are copied as
        /// they are; the cards, the dark arrow, the icons, confetti and sparkles still have empty margins and are cut here.
        /// </summary>
        static void Copy(string file, string to)
        {
            if (file == "card_face_v2.png" || file == "card_joker_v1.png") File.WriteAllBytes(to, Card(Load(file), CardWidth).EncodeToPNG());
            else if (file == "card_back_v3.png") File.WriteAllBytes(to, Card(Load(file), CardWidth, 1).EncodeToPNG());
            else if (file == "arrow_v1.png") File.WriteAllBytes(to, Square(Load(file), 256).EncodeToPNG());
            else if (file.StartsWith("icon_") || file.StartsWith("fx_")) File.WriteAllBytes(to, Trimmed(Load(file)).EncodeToPNG());
            else File.Copy(From + file, to, true);
        }

        static Texture2D Load(string name)
        {
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            t.LoadImage(File.ReadAllBytes(From + name));
            return t;
        }

        /// <summary>The solid part of a picture (its transparent margins cut off).</summary>
        static RectInt Bounds(Color32[] px, int w, int h, byte limit = Solid)
        {
            int x0 = w, y0 = h, x1 = -1, y1 = -1;
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (px[y * w + x].a <= limit) continue;
                    x0 = Mathf.Min(x0, x); x1 = Mathf.Max(x1, x); y0 = Mathf.Min(y0, y); y1 = Mathf.Max(y1, y);
                }
            return new RectInt(x0, y0, x1 - x0 + 1, y1 - y0 + 1);
        }

        /// <summary>Exactly 5:7, opaque, with clean rounded corners of the size all cards share.</summary>
        /// <param name="edge">Empty pixels around it: they keep the edge of the back smooth on its ivory border when the card is turned.</param>
        static Texture2D Card(Texture2D src, int w, int edge = 0)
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
                    Color c = Average(px, src.width, new Rect(b.x, b.y, b.width, b.height), (ax + off.x) / w, (ay + off.y) / h, (float)b.width / w, (float)b.height / h);
                    c.a = Art.RoundedAlpha(cx - edge, cy - edge, w - 2 * edge, h - 2 * edge, r);
                    result[y * w + x] = c;
                }
            return Make(result, w, h);
        }

        /// <summary>Without its empty margins; one pixel stays, so that the edge is drawn softly.</summary>
        static Texture2D Trimmed(Texture2D src)
        {
            var px = src.GetPixels32();
            var b = Bounds(px, src.width, src.height, Seen);
            int x0 = Mathf.Max(0, b.xMin - 1), y0 = Mathf.Max(0, b.yMin - 1), w = Mathf.Min(src.width, b.xMax + 1) - x0, h = Mathf.Min(src.height, b.yMax + 1) - y0;
            var result = new Color32[w * h];
            for (int y = 0; y < h; y++) System.Array.Copy(px, (y0 + y) * src.width + x0, result, y * w, w);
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

        /// <summary>Mean colour (weighted by opacity) of the source pixels under one new pixel.</summary>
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
}
#endif

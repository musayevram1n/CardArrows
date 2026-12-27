using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>The city behind a screen. The index always comes from Cities.IndexOf(level); no screen names a city itself.</summary>
    public static class CityBackdrop
    {
        /// <summary>The table picture is invisible above the first share of the screen height and solid below the second.</summary>
        public const float TableFrom = 0.24f, TableTo = 0.36f;

        /// <summary>Loading: dark below, where the bar is.</summary>
        public static void Loading(Stage stage, int city)
        {
            City(stage, city);
            Shade(stage, Navy(0, 0.1f), Navy(0.4f, 0.3f), Navy(0.78f, 0.92f));
        }

        /// <summary>Home and Map: dark behind the top bar and below.</summary>
        public static void Menu(Stage stage, int city)
        {
            City(stage, city);
            Shade(stage, Navy(0, 0.45f), Navy(0.24f, 0), Navy(0.5f, 0.1f), Navy(0.84f, 0.85f));
        }

        /// <summary>Daily, Album, Shop, City completed: the city under an even dark layer.</summary>
        public static void Dark(Stage stage, int city)
        {
            City(stage, city);
            Kit.Pic(Kit.Fill(stage.Shades, "Dark"), null).color = Theme.Dim;
        }

        /// <summary>
        /// Game: the city above, the table below, and no visible edge between them. On all phones it is the picture of the 390 x 844
        /// mockup, as wide as the screen; what is too long is cut off below. The table fits the width and lies at the lower edge.
        /// </summary>
        public static void Game(Stage stage, int city)
        {
            Vector2 size = stage.Fit.Size;
            bool phone = size.x / size.y < 0.6f;
            float height = phone ? Mathf.Max(size.y, size.x * ScreenFit.Height / ScreenFit.Width) : size.y;
            var layer = Kit.Fill(stage.Backdrops, "City");
            layer.offsetMin = new Vector2(0, size.y - height);
            CoverPicture.Create(layer, Art.Background(city));
            var table = Kit.Fill(layer, "Table");
            stage.Table = table.gameObject.AddComponent<CanvasGroup>();
            CoverPicture.Create(table, Art.Table(city), TableFrom, TableTo, phone);
            var top = Kit.Rect(stage.Shades, "TopShade", 0, 0, 10, 200);   // behind the title and the lives
            top.anchorMin = new Vector2(0, 1); top.anchorMax = Vector2.one;
            top.sizeDelta = new Vector2(0, 200);
            top.anchoredPosition = new Vector2(0, -100);
            Kit.Pic(top, Shapes.Gradient(new Shapes.Stop(0, Theme.Hex(0x050C1C, 0.55f)), new Shapes.Stop(0.7f, Theme.Hex(0x050C1C, 0.35f)), new Shapes.Stop(1, Theme.Hex(0x050C1C, 0))));
        }

        static void City(Stage stage, int city)
        {
            CoverPicture.Create(Kit.Fill(stage.Backdrops, "City"), Art.Background(city));
        }

        static Shapes.Stop Navy(float at, float alpha) { return new Shapes.Stop(at, Theme.Hex(0x0B1A33, alpha)); }

        static void Shade(Stage stage, params Shapes.Stop[] stops) { Kit.Pic(Kit.Fill(stage.Shades, "Shade"), Shapes.Gradient(stops)); }
    }
}

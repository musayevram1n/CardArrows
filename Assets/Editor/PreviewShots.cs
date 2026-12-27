#if UNITY_EDITOR
using System.Collections.Generic;
using CardArrows.Meta;
using CardArrows.UI;

namespace CardArrows.EditorTools
{
    using Shot = ScreenPreview.Shot;

    /// <summary>What ScreenPreview can draw: the screens of docs/mockups under the same numbers, with the same state of the game.</summary>
    public static class PreviewShots
    {
        /// <summary>34 stars in the first 14 levels, 52 in the first city, 32 in the first 13 levels of the second, as in the mockups.</summary>
        public static int StarsOf(int level)
        {
            if (level > Economy.LevelsPerCity) return level <= 24 || level == 32 || level == 33 ? 3 : 2;
            return level <= 4 || level == 12 || level >= 14 ? 3 : 2;
        }

        public static readonly Dictionary<string, Shot> All = Make();

        static Dictionary<string, Shot> Make()
        {
            var all = new Dictionary<string, Shot>
            {
                { "01", new Shot { Level = 1, Coins = 0, Show = app => app.Show(new LoadingScreen(app, null)) } },
                { "01_istanbul", new Shot { Level = 22, Show = app => app.Show(new LoadingScreen(app, null)) } },
                { "02a", new Shot { Show = app => app.ShowHome() } },
                { "02a_istanbul", new Shot { Level = 34, Coins = 2340, Show = app => app.ShowHome() } },
                { "02b", new Shot { Show = app => app.ShowMap() } },
                { "02b_istanbul", new Shot { Level = 34, Coins = 2340, Show = app => app.ShowMap() } },
                { "14", new Shot { Level = 22, Coins = 2340, Show = app => app.ShowAlbum() } },
                { "17", new Shot { Level = 21, Show = app => app.ShowCityCompleted(0) } },
            };
            // every city on the screens that show one: city_home_3 is Home in the third city
            for (int i = 0; i < Cities.Count; i++)
            {
                int city = i, level = Cities.FirstLevel(i);
                all["city_loading_" + (i + 1)] = new Shot { Level = level, Show = app => app.Show(new LoadingScreen(app, null)) };
                all["city_home_" + (i + 1)] = new Shot { Level = level, Show = app => app.ShowHome() };
                all["city_map_" + (i + 1)] = new Shot { Level = level, Show = app => app.ShowMap() };
                all["city_album_" + (i + 1)] = new Shot { Level = level, Show = app => app.ShowAlbum() };
                all["city_done_" + (i + 1)] = new Shot { Level = level + Economy.LevelsPerCity, Show = app => app.ShowCityCompleted(city) };
            }
            return all;
        }
    }
}
#endif

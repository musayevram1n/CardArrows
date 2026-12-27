using CardArrows.Core;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>02a: the current level as a big card, the progress in the city, and the ways to all other screens.</summary>
    public sealed class HomeScreen : IScreen
    {
        readonly App _app;
        public HomeScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            int level = _app.Progress.CurrentLevel, city = _app.Progress.CurrentCity, won = _app.Progress.WonInCity(city);
            CityBackdrop.Menu(_app.Stage, city);
            var page = MenuPage.Create(_app, root, Localization.City(city), Tab.Home);
            Parts.ProgressBar(page.Top, "CityBar", (float)won / Economy.LevelsPerCity, 80, 188, 230, 20);
            Parts.Chip(page.Top, "CityChip", Localization.T("home.levels", won, Economy.LevelsPerCity), 195, 213);

            var m = page.Middle;
            Parts.Glow(m, 0.38f, 55, 316, 280, 280);
            MenuPage.DailyButton(_app, m);
            MenuPage.SideButton(m, "Map", UiIcon.Map, Localization.T("home.map"), 312, 296, false, _app.ShowMap);
            MenuPage.SideButton(m, "Album", UiIcon.Album, Localization.T("tab.album"), 312, 398, false, _app.ShowAlbum);

            var card = Kit.Slice(m, "LevelCard", Art.Button, 0.27f, 115, 376, 160, 160);
            Kit.Press(card, () => _app.ShowGame(level));
            Kit.Line(card.transform, "Word", Localization.T("home.level"), FontKind.SerifSemi, 18, Theme.GoldLight, 14, 36, 132, 24);
            Kit.Line(card.transform, "Number", level.ToString(), FontKind.SansBold, 56, Theme.Cream, 14, 62, 132, 62).HardShadow(3, Theme.Hex(0x050B18));
            var tag = LevelTags.Of(level);
            if (tag != LevelTag.Normal) Parts.TagRibbon(m, tag, 132, 526);

            Parts.Cta(page.Bottom, Localization.T("ui.play"), 24, () => _app.ShowGame(level));
        }
    }
}

using CardArrows.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>17: after the last level of a city: its postcard, the bonus, the stars, and which city comes next.</summary>
    public sealed class CityCompletedScreen : IScreen
    {
        readonly App _app;
        readonly int _city;

        public CityCompletedScreen(App app, int city) { _app = app; _city = city; }

        public void Build(RectTransform root)
        {
            CityBackdrop.Dark(_app.Stage, _city);
            var page = MenuPage.Frames(_app, root, true);
            RectTransform top = page.Top, m = page.Middle;
            string name = Localization.City(_city);

            // Fireworks beside the postcard; the preview shows pieces that stand still, as in the mockup.
            var layer = Kit.Rect(m, "Confetti", 0, 0, ScreenFit.Width, ScreenFit.Height);
            Rect words = new Rect(0, 54, 390, 74), postcard = new Rect(92, 146, 206, 242), badge = new Rect(256, 258, 82, 82);
            if (Application.isPlaying) Fireworks.Start(_app, layer, new[] { new Rect(40, 170, 60, 150), new Rect(295, 170, 55, 70), new Rect(120, 0, 150, 30) }, new[] { words }, true);
            else Confetti.Scatter(layer, new Rect(8, 16, 374, 404), new[] { words, postcard, badge }, 32, 8, (uint)(_city + 1));

            Kit.Line(m, "Count", Localization.T("city.count_caps", _city + 1, Cities.Count), FontKind.SansBold, 14, Theme.Sand, 0, 62, 390, 20).Spaced(3);
            Kit.Line(m, "Title", Localization.T("city.completed", name), FontKind.Serif, 27, Theme.GoldLight, 24, 86, 342, 38).HardShadow(2, Theme.GoldDark);
            Postcard.Create(m, "Postcard", Art.Postcard(_city), name, 95, 150, 200, 19);
            Kit.Shadow(m, 33, 4, 6, new Color(0, 0, 0, 0.5f), 264, 266, 66, 66);
            var album = Kit.Pic(m, "Badge", Art.Ui("badge_v1"), 264, 266, 66, 66);
            Kit.Icon(album.transform, "Icon", UiIcon.Album, 15, 15, 36, 36);

            var bonus = Parts.InfoBox(m, "Bonus", 16, 432, 174, 78);
            string coins = "+" + Economy.CityCompleteBonus;
            float left = (174 - (28 + 8 + DigitRow.Width(coins, 26))) / 2;
            Kit.Icon(bonus, "Coin", UiIcon.Coin, left, 15, 28, 28);
            DigitRow.Create(bonus, "Coins", coins, 26, left + 36, 16, false);
            Kit.Line(bonus, "Words", Localization.T("city.bonus"), FontKind.Sans, 13, Theme.Sand, 14, 46, 146, 18);

            var stars = Parts.InfoBox(m, "Stars", 200, 432, 174, 78);
            string count = _app.Progress.StarsInCity(_city) + " / " + Economy.LevelsPerCity * 3;
            var number = Kit.Line(stars, "Number", count, FontKind.SansBold, 21, Theme.Cream, 0, 14, 120, 30, TMPro.TextAlignmentOptions.Left);
            float w = Mathf.Ceil(number.GetPreferredValues(count, 9999, 0).x) + 1;
            left = (174 - (36 + w)) / 2;
            Kit.Icon(stars, "Star", UiIcon.Star, left, 15, 28, 28);
            Kit.Place(number.rectTransform, left + 36, 14, w, 30);
            Kit.Line(stars, "Words", Localization.T("city.stars"), FontKind.Sans, 13, Theme.Sand, 14, 46, 146, 18);

            NextCity(m);
            Parts.Cta(page.Bottom, Localization.T("city.go_on"), 20, _app.ShowMap);
        }

        void NextCity(RectTransform m)
        {
            var box = Parts.InfoBox(m, "Next", 16, 522, 358, 78);
            bool last = _city + 1 >= Cities.Count;
            if (!last)
            {
                // a strip of the next postcard that appears from left to right, under the golden frame
                var mask = Kit.Rect(box, "Strip", 157, 5, 196, 68);
                StripPicture.Create(mask, Art.Postcard(_city + 1), 0.17f, 0.5f, 0.06f, 0.72f);
            }
            Kit.Slice(box, "Frame", Art.Ui("info_box_frame"), 0.17f, 0, 0, 358, 78);
            Kit.Icon(box, "Pin", UiIcon.Mappin, 28, 21, 36, 36);
            if (last)
            {
                Kit.Line(box, "Soon", Localization.T("city.soon"), FontKind.Serif, 18, Theme.Cream, 76, 14, 262, 50, TMPro.TextAlignmentOptions.Left);
                return;
            }
            Kit.Line(box, "Words", Localization.T("city.next"), FontKind.Sans, 13, Theme.Sand, 76, 15, 170, 18, TMPro.TextAlignmentOptions.Left);
            Kit.Line(box, "NextCity", Localization.City(_city + 1), FontKind.Serif, 20, Theme.Cream, 76, 33, 200, 28, TMPro.TextAlignmentOptions.Left).Soft(FontKind.Serif);
        }
    }
}

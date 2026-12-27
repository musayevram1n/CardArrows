using System;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>13: the calendar of the daily puzzle (GDD 8). A tap on one of the last seven days chooses it; it opens for an ad.</summary>
    public sealed class DailyScreen : IScreen
    {
        readonly App _app;
        DateTime _month, _chosen;

        public DailyScreen(App app)
        {
            _app = app;
            _chosen = app.Today;
            _month = FirstOf(app.Today);
        }

        static DateTime FirstOf(DateTime day) { return new DateTime(day.Year, day.Month, 1); }

        public void Build(RectTransform root)
        {
            var daily = _app.Daily;
            DateTime today = _app.Today;
            CityBackdrop.Dark(_app.Stage, _app.Progress.CurrentCity);
            var page = MenuPage.Frames(_app, root, true);
            Parts.Back(page.Top, _app.ShowHome);
            CoinPill.Menu(page.Top, 226, 58, _app.ShowShop).Set(_app.Progress.Coins);
            Parts.TitlePlate(page.Top, Localization.T("daily.title"));
            int streak = daily.StreakAt(today);
            if (streak > 0) Kit.Line(page.Top, "Streak", Localization.Many("daily.streak", streak, streak), FontKind.SansBold, 17, Theme.Orange, 16, 188, 358, 24);
            Kit.Line(page.Top, "Same", Localization.T("daily.same"), FontKind.Sans, 14, Theme.Sand, 16, 212, 358, 20);

            var box = Kit.Slice(page.Top, "Calendar", Art.Ui("popup_frame_v1"), 0.28f, 16, 242, 358, 360).rectTransform;
            Months(box, today);
            Weekdays(box);
            Days(box, today);

            int bonus = Daily.NextBonusDay(streak);
            Kit.Line(page.Bottom, "Today", Localization.T("daily.today", Daily.Coins), FontKind.Sans, 14, Theme.Cream, 16, 612, 358, 22);
            Kit.Line(page.Bottom, "Next", Localization.T(Daily.GivesHelper(bonus) ? "daily.next_helper" : "daily.next_coins", bonus, Daily.BonusFor(bonus)),
                FontKind.Sans, 14, Theme.Sand, 16, 634, 358, 22);
            PlayButton(page.Bottom, today);
        }

        // ---------- calendar ----------

        void Months(RectTransform box, DateTime today)
        {
            Arrow(box, "Before", 44, false, HasMonthBefore(today), -1);
            Kit.Line(box, "Month", Localization.T("month.year", Localization.T("month." + _month.Month), _month.Year), FontKind.Serif, 19, Theme.Cream, 88, 32, 182, 28);
            Arrow(box, "After", 270, true, _month < FirstOf(today), 1);
        }

        void Arrow(RectTransform box, string name, float x, bool mirrored, bool active, int step)
        {
            var b = Kit.Area(box, name, x, 24, 44, 44, () => { _month = _month.AddMonths(step); _app.Rebuild(); });
            var icon = Kit.Icon(b.transform, "Icon", UiIcon.Back, 13, 13, 18, 18);
            if (mirrored) icon.transform.localScale = new Vector3(-1, 1, 1);
            b.interactable = active;
            if (!active) icon.color = new Color(1, 1, 1, 0.35f);
        }

        /// <summary>There is something to see before this month: a solved day, or a day that can still be played.</summary>
        bool HasMonthBefore(DateTime today) { return _app.Daily.HasMonthBefore(_month, today); }

        const float Left = 22f, Column = 44.86f, Top = 101f;

        static void Weekdays(RectTransform box)
        {
            for (int d = 0; d < 7; d++)
                Kit.Line(box, "Weekday", Localization.T("day." + (d + 1)), FontKind.SansSemi, 12, Theme.Grey, Left + d * Column, 76, Column, 18);
        }

        void Days(RectTransform box, DateTime today)
        {
            int first = ((int)_month.DayOfWeek + 6) % 7, count = DateTime.DaysInMonth(_month.Year, _month.Month);
            bool six = first + count > 35;   // six rows are closer together
            float step = six ? 38 : 44, tile = six ? 34 : 38;
            for (int d = 1; d <= count; d++)
            {
                int cell = first + d - 1;
                Day(box, _month.AddDays(d - 1), today, Left + cell % 7 * Column, Top + cell / 7 * step, step, tile);
            }
        }

        void Day(RectTransform box, DateTime day, DateTime today, float x, float y, float step, float tile)
        {
            bool solved = _app.Daily.IsSolved(day), isToday = day == today, open = !solved && Daily.CanPlay(day, today);
            var cell = Kit.Rect(box, "Day " + day.Day, x, y, Column, tile);
            float left = (Column - tile) / 2;
            string file = solved ? "cal_day_done" : isToday ? "cal_day_today" : day < today ? "cal_day_missed" : "cal_day_future";
            float grow = isToday && !solved ? tile * 2.9f / 38 : 0;   // the picture of today has a glow around the tile
            Kit.Pic(cell, "Tile", Art.Ui(file), left - grow, -grow, tile + 2 * grow, tile + 2 * grow);
            if (day == _chosen && !isToday) Kit.Slice(cell, "Ring", Shapes.Ring(tile * 0.2f, 2), 1f, left - 2, -2, tile + 4, tile + 4).color = Theme.GoldLight;
            Color ink = solved ? Theme.GoldLight : isToday ? Theme.OnGold : day < today ? Theme.Hex(0xD3DBEC) : Theme.Hex(0x7E8AA8);
            Kit.Line(cell, "Number", day.Day.ToString(), FontKind.SansBold, 14, ink, left, 0, tile, tile - 1);
            if (solved) Kit.Icon(cell, "Star", UiIcon.Star, left + tile - 11, tile - 11, 14, 14);
            else if (open && !isToday && _app.Daily.NeedsAd(day, today)) Kit.Icon(cell, "Video", UiIcon.Video, left + tile - 11, tile - 11, 14, 14);
            if (open) Kit.Area(cell, "Choose", 0, (tile - step) / 2, Column, step, () => { _chosen = day; _app.Rebuild(); });
        }

        // ---------- button ----------

        void PlayButton(Transform bottom, DateTime today)
        {
            bool solved = _app.Daily.IsSolved(_chosen);
            if (solved)
            {
                var done = Parts.TextButton(bottom, "Cta", Parts.Look.Navy, Localization.T("daily.done", _chosen.Day), 19, 60, 668, 270, 62, null);
                done.interactable = false;
                Parts.AddIcon(done, UiIcon.Check, 20, 20, 8);
                return;
            }
            if (!_app.Daily.NeedsAd(_chosen, today))
            {
                Parts.Cta(bottom, Localization.T(_chosen == today ? "daily.play" : "daily.play_old", _chosen.Day), 19, Play);
                return;
            }
            var ad = Parts.TextButton(bottom, "Cta", Parts.Look.Green, Localization.T("daily.play_old", _chosen.Day), 19, 60, 668, 270, 62,
                () => _app.WatchAd("daily", watched => { if (!watched) return; _app.Daily.Open(_chosen); Play(); }));
            Parts.AddIcon(ad, UiIcon.Video, 22, 22, 8);
            ad.interactable = _app.Ads.IsReady;
        }

        void Play() { _app.ShowDailyGame(_chosen); }
    }
}

using System;
using CardArrows.Core;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>05: stars, coins and how to get three stars.</summary>
    public static class WinPopup
    {
        public const string Name = "Win";

        public struct Data
        {
            public int Stars;
            /// <summary>Cards left in the stock; -1 on levels without a stock.</summary>
            public int StockLeft;
            /// <summary>Cards that three stars need.</summary>
            public int ThreeStars;
            public int Coins;
            public LevelTag Tag;
            /// <summary>The coins can still be doubled with an ad.</summary>
            public bool CanDouble;
            /// <summary>Shown under the coins instead of the difficulty, or null.</summary>
            public string Note;
        }

        /// <param name="animate">The first time the stars come one after another and several bursts of confetti at once.</param>
        public static Popup Show(App app, Data d, bool animate, Action onDouble, Action onNext)
        {
            var p = Popup.Open(app.Stage, Name, Localization.T("win.title"));
            var row = p.Content.Box("Stars", 246, 86);
            var stars = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                float size = i == 1 ? 86 : 70;
                stars[i] = Kit.Icon(row, "Star" + (i + 1), i < d.Stars ? UiIcon.Star : UiIcon.StarEmpty, i == 0 ? 0 : i == 1 ? 80 : 176, (86 - size) / 2, size, size).transform;
            }
            float gap = 14;
            if (d.StockLeft >= 0)
            {
                p.Content.Text("StockLeft", Localization.T("win.stock_left", "<b>" + d.StockLeft + "</b>"), FontKind.Sans, 17, 23.8f, Theme.Cream, gap);
                gap = 2;
                if (d.Stars < 3) p.Content.Text("ThreeStars", Localization.Many("win.three_stars", d.ThreeStars, d.ThreeStars), FontKind.Sans, 14, 19.6f, Theme.Sand, gap);
            }
            if (d.Coins > 0) Coins(p, d);
            if (d.CanDouble && d.Coins > 0)
                p.AddPair(20, r => Parts.HalfAd(r, "Double", Localization.T("win.double"), 15, onDouble),
                              r => Parts.Half(r, "Next", Parts.Look.Gold, Localization.T("ui.next"), 0, 0, onNext));
            else p.Add(r => Parts.Wide(r, "Next", Parts.Look.Gold, Localization.T("ui.next"), 0, 0, onNext), 20);
            p.Fit();
            AddConfetti(app, p, animate);
            if (!animate) return p;
            app.Play(Anim.ScaleIn(p.Frame));
            app.Play(Anim.StarsOneByOne(stars, d.Stars));
            return p;
        }

        static void Coins(Popup p, Data d)
        {
            var pill = p.Content.Box("Coins", 170, 54, 16);
            Kit.Slice(Kit.Fill(pill, "Pill"), Art.Ui("pill_v1"), 54f / 304f);
            string number = "+" + d.Coins;
            float digits = DigitRow.Width(number, 28), left = (170 - 34 - 8 - digits) / 2;
            Kit.Icon(pill, "Coin", UiIcon.Coin, left, 10, 34, 34);
            DigitRow.Create(pill, "Number", number, 28, left + 42, 13, false);
            string note = d.Note ?? (d.Tag == LevelTag.Normal ? null
                : Localization.T(d.Tag == LevelTag.Extreme ? "win.factor_extreme" : "win.factor_hard", Economy.CoinFactor(d.Tag)));
            if (note != null) p.Content.Text("Note", note, FontKind.Sans, 13, 18.2f, Theme.Sand, 8);
        }

        /// <summary>Fireworks around the popup, never over it. The preview shows pieces that stand still, as in the mockup.</summary>
        static void AddConfetti(App app, Popup p, bool volley)
        {
            var layer = Kit.Rect(p.Area, "Confetti", 0, 0, ScreenFit.Width, ScreenFit.Height);
            layer.SetSiblingIndex(0);
            var frame = p.Frame;
            float top = -frame.anchoredPosition.y - frame.sizeDelta.y / 2 - Popup.PlateOverlap, bottom = -frame.anchoredPosition.y + frame.sizeDelta.y / 2;
            var none = new Rect[0];
            if (Application.isPlaying)
            {
                float edge = (ScreenFit.Height - app.Stage.Fit.Size.y) / 2 + 40, high = Mathf.Max(edge, top - 130);
                var left = new Rect(80, high, 90, 60);
                var right = new Rect(220, high, 90, 60);
                var below = new Rect(90, bottom + 30, 210, 50);
                Fireworks.Start(app, layer, new[] { left, right, below }, none, volley);
                return;
            }
            Confetti.Scatter(layer, new Rect(8, top - 163, 374, 155), none, 33, 7, 5);
            Confetti.Scatter(layer, new Rect(8, bottom + 6, 374, 160), none, 13, 3, 17);
        }
    }
}

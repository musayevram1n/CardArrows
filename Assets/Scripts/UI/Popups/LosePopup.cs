using System;
using System.Collections.Generic;
using CardArrows.Core;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// 06: the level is lost. While an offer helps, the player can go on for an ad or for coins; otherwise only "Play again" and "Map".
    /// </summary>
    public static class LosePopup
    {
        public const string Name = "Lose";
        /// <summary>So many cards still fit side by side.</summary>
        public const int MaxCards = 5;

        public struct Data
        {
            public string Title;
            public int CardsLeft;
            /// <summary>The cards that are left, when they are few enough to show.</summary>
            public List<Card> Cards;
            /// <summary>The lives ran out: hearts instead of cards.</summary>
            public bool Lives;
            /// <summary>"+3" cards or lives; 0 = no offer.</summary>
            public int Gift;
            public bool ByAd;
            /// <summary>Price in coins; 0 = the player cannot pay.</summary>
            public int Price;
            /// <summary>"Show my mistake" has an answer.</summary>
            public bool MistakeLink;
        }

        public struct Actions { public Action Ad, Pay, No, Again, Map, Mistake; }

        public static Popup Show(App app, Data d, Actions a, bool animate)
        {
            var p = Popup.Open(app.Stage, Name, d.Title);
            p.Content.Text("CardsLeft", Localization.Many("lose.cards_left", d.CardsLeft, d.CardsLeft), FontKind.SansSemi, 17, 23.8f, Theme.Cream);
            Picture(p, d);
            if (d.Gift > 0) Offer(p, d, a);
            else
                p.AddPair(20, r => Parts.Half(r, "Map", Parts.Look.Navy, Localization.T("home.map"), 0, 0, a.Map),
                              r => Parts.Half(r, "Again", Parts.Look.Gold, Localization.T("ui.play_again"), 0, 0, a.Again));
            if (d.MistakeLink) p.Add(r => Parts.Link(r, "Mistake", Localization.T("mistake.link"), FontKind.SansSemi, 15, Theme.GoldLight, 300, a.Mistake), 8);
            p.Fit(d.MistakeLink ? 22 : 37);
            if (animate) app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }

        static void Picture(Popup p, Data d)
        {
            const float gap = 12;
            int n = d.Lives ? GameState.StartLives : d.Cards == null ? 0 : d.Cards.Count;
            if (n == 0) return;
            float w = Mathf.Min(56, (Popup.ContentWidth - (n - 1) * gap) / n), h = d.Lives ? w : w * CardPicture.Aspect;
            var row = p.Content.Box(d.Lives ? "Hearts" : "Cards", n * w + (n - 1) * gap, h, 14);
            for (int i = 0; i < n; i++)
            {
                if (d.Lives) Kit.Icon(row, "Heart", UiIcon.HeartEmpty, i * (w + gap), 0, w, h);
                else CardPicture.Create(row, "Card", i * (w + gap), 0, w).ShowBoard(d.Cards[i], false);
            }
        }

        static void Offer(Popup p, Data d, Actions a)
        {
            // green box: what the player gets, and that it really helps
            float top = p.Content.Y + 20;
            var box = p.Content.Box("Offer", Popup.ContentWidth, 0, 20);
            Kit.Slice(Kit.Fill(box, "Rim"), Shapes.Ring(14, 1), 1f).color = new Color(52 / 255f, 182 / 255f, 118 / 255f, 0.6f);
            Kit.Slice(Kit.Fill(box, "Ground", 1), Shapes.Rounded(13), 1f).color = new Color(30 / 255f, 138 / 255f, 85 / 255f, 0.2f);
            p.Content.Text("Gift", Localization.T(d.Lives ? "offer.more_lives" : "offer.more_cards", d.Gift), FontKind.SansBold, 19, 26.6f, Color.white, 13, Popup.ContentWidth - 26);
            p.Content.Text("Helps", Localization.T(d.Lives ? "offer.lives_win" : "offer.cards_win"), FontKind.Sans, 13, 18.2f, Theme.Sand, 2, Popup.ContentWidth - 26);
            p.Content.Gap(13);
            Kit.Place(box, (Popup.Width - Popup.ContentWidth) / 2, top, Popup.ContentWidth, p.Content.Y - top);

            if (d.ByAd)
                p.AddPair(18, r => Parts.Half(r, "No", Parts.Look.Navy, Localization.T("ui.no"), 0, 0, a.No),
                              r => Parts.HalfAd(r, "Ad", Localization.T("ui.watch_ad"), 14, a.Ad));
            if (d.Price > 0)
                p.Add(r =>
                {
                    var b = Parts.Wide(r, "Coins", Parts.Look.Gold, Localization.T("offer.pay", d.Price), 0, 0, a.Pay);
                    Parts.AddIcon(b, UiIcon.Coin, 26, 26, 8);
                    return b;
                }, d.ByAd ? 12 : 18);
            if (!d.ByAd) p.Add(r => Parts.Wide(r, "No", Parts.Look.Navy, Localization.T("ui.no"), 0, 0, a.No), 12);
        }
    }
}

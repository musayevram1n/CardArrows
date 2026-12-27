using System;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>08: after three losses in a row the next attempt can start with two more cards.</summary>
    public static class HeadStartPopup
    {
        public const string Name = "HeadStart";

        /// <param name="free">The player owns "No Ads": one golden button, nothing to watch.</param>
        public static Popup Show(App app, string title, int cards, bool free, Action onYes, Action onNo)
        {
            var p = Popup.Open(app.Stage, Name, title);
            app.Stage.WithoutTable = p.Root;
            var box = p.Content.Box("Picture", 170, 118);
            Back(box, 24, 8);
            Back(box, 74, -8);
            Kit.Shadow(box, 27, 3, 10, new Color(0, 0, 0, 0.6f), 58, 36, 54, 54);
            Kit.Round(box, "Rim", Theme.GoldLight, 27, 58, 36, 54, 54);
            Kit.Pic(box, "Plus", Shapes.Pill(48, new Shapes.Stop(0, Theme.Hex(0x2EA469)), new Shapes.Stop(1, Theme.Hex(0x14643E))), 61, 39, 48, 48).type = UnityEngine.UI.Image.Type.Sliced;
            Kit.Line(box, "PlusText", "+" + cards, FontKind.SansBold, 22, Color.white, 61, 39, 48, 46);

            p.Content.Text("Title", Localization.T("start.title", cards), FontKind.SansBold, 19, 26.6f, Theme.Cream, 12);
            p.Content.Text("Info", Localization.T("start.info"), FontKind.Sans, 15, 21, Theme.Sand, 6);
            if (free) p.Add(r => Parts.Wide(r, "Yes", Parts.Look.Gold, Localization.T("start.free", cards), 0, 0, onYes), 20);
            else
            {
                p.AddPair(20, r => Parts.Half(r, "No", Parts.Look.Navy, Localization.T("ui.no"), 0, 0, onNo),
                              r => Parts.HalfAd(r, "Yes", Localization.T("ui.watch_ad"), 14, onYes));
                p.Content.Text("Note", Localization.T("start.free_note"), FontKind.Sans, 13, 18.2f, Theme.Grey, 12);
            }
            p.Fit(free ? 37 : 28);
            app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }

        static void Back(RectTransform box, float x, float angle)
        {
            var c = CardPicture.Create(box, "Card", x, 8, 72);
            c.ShowBack();
            c.Rect.localEulerAngles = new Vector3(0, 0, angle);
        }
    }
}

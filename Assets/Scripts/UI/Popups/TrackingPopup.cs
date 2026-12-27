using System;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// 12: explains why the game asks for tracking, right before Apple's own question. It has one button only, and it promises
    /// nothing for a yes: the number of ads stays the same.
    /// </summary>
    public static class TrackingPopup
    {
        public const string Name = "Tracking";

        public static Popup Show(App app, Action onContinue)
        {
            var p = Popup.Open(app.Stage, Name, Localization.T("track.title"));
            p.AddRoundIcon(UiIcon.Shield);
            p.Content.Text("Info", Localization.T("track.text"), FontKind.Sans, 16, 22.4f, Theme.Cream, 14);
            Point(p, Localization.T("track.same"), 16);
            Point(p, Localization.T("track.change"), 8);
            p.Add(r => Parts.Wide(r, "Continue", Parts.Look.Gold, Localization.T("ui.continue"), 0, 0, () => { p.Close(); onContinue(); }), 20);
            p.Content.Text("Next", Localization.T("track.next"), FontKind.Sans, 13, 18.2f, Theme.Grey, 10);
            p.Fit(28);
            app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }

        static void Point(Popup p, string text, float gap)
        {
            var row = p.Content.Box("Point", 290, 20, gap);
            Kit.Icon(row, "Icon", UiIcon.Check, 0, 1, 18, 18);
            Kit.Line(row, "Label", text, FontKind.Sans, 14, Theme.Sand, 28, 0, 262, 20, TMPro.TextAlignmentOptions.Left);
        }
    }
}

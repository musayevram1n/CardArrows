using System;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>04: the menu behind the home button of the game.</summary>
    public static class PausePopup
    {
        public const string Name = "Pause";

        public static Popup Show(App app, string where, Action onContinue, Action onRestart, Action onSettings, Action onMap)
        {
            var p = Popup.Open(app.Stage, Name, Localization.T("pause.title"));
            p.AddClose(onContinue);
            p.Content.Text("Where", where, FontKind.Sans, 16, 22.4f, Theme.Sand);
            p.Add(row => Parts.Wide(row, "Continue", Parts.Look.Gold, Localization.T("ui.continue"), 0, 0, onContinue), 18);
            p.Add(row => Parts.MenuRow(row, "Restart", UiIcon.Restart, Localization.T("ui.restart"), onRestart), 12);
            p.Add(row => Parts.MenuRow(row, "Settings", UiIcon.Settings, Localization.T("ui.settings"), onSettings), 12);
            p.Add(row => Parts.MenuRow(row, "Map", UiIcon.Map, Localization.T("ui.to_map"), onMap), 12);
            p.Fit();
            app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }
    }
}

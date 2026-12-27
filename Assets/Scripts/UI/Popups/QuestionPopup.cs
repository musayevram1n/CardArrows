using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>07, 16c, 16d, 16e: a round picture, a question or an answer, one line below it, and one or two buttons.</summary>
    public static class QuestionPopup
    {
        /// <summary>One button: its word and what it does.</summary>
        public struct Choice
        {
            public string Name, Text; public Action OnClick;
            public Choice(string name, string text, Action onClick) { Name = name; Text = text; OnClick = onClick; }
        }

        /// <param name="other">The navy button on the left, or null.</param>
        /// <param name="main">The golden button.</param>
        public static Popup Show(App app, string name, string title, UiIcon icon, string question, string info, Choice? other, Choice main)
        {
            var p = Popup.Open(app.Stage, name, title);
            p.AddRoundIcon(icon);
            p.Content.Text("Question", question, FontKind.SansBold, 20, 28, Theme.Cream, 14);
            p.Content.Text("Info", info, FontKind.Sans, 16, 22.4f, Theme.Sand, 4);
            if (other.HasValue)
                p.AddPair(20, row => Parts.Half(row, other.Value.Name, Parts.Look.Navy, other.Value.Text, 0, 0, other.Value.OnClick),
                              row => Parts.Half(row, main.Name, Parts.Look.Gold, main.Text, 0, 0, main.OnClick));
            else p.Add(row => Parts.Wide(row, main.Name, Parts.Look.Gold, main.Text, 0, 0, main.OnClick), 20);
            p.Fit();
            app.Play(Anim.ScaleIn(p.Frame));
            return p;
        }

        /// <summary>07: leave or restart although a move was made. "No" is the golden button.</summary>
        /// <param name="key">"leave" or "restart".</param>
        public static Popup Confirm(App app, string key, Action onYes, Action onNo)
        {
            return Show(app, "Confirm", Localization.T(key == "leave" ? "leave.title" : "ui.restart"), UiIcon.Warning, Localization.T(key + ".question"), Localization.T("leave.info"),
                new Choice("Yes", Localization.T(key + ".yes"), onYes), new Choice("No", Localization.T(key + ".no"), onNo));
        }
    }
}

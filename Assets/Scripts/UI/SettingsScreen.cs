using System;
using CardArrows.Meta;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Settings (GDD 13): music, sounds, vibration, highlight, language. Privacy and purchases come in M6.</summary>
    public sealed class SettingsScreen : IScreen
    {
        readonly App _app;
        public SettingsScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            var s = _app.Settings;
            var back = UiFactory.TextButton(root, "Back", new Vector2(0.03f, 0.93f), new Vector2(0.25f, 0.98f),
                Localization.T("ui.back"), 38, Theme.ButtonDark, Color.white);
            back.onClick.AddListener(() => _app.ShowHome());
            UiFactory.Label(root, "Title", new Vector2(0.25f, 0.92f), new Vector2(0.75f, 0.99f),
                Localization.T("home.settings"), 60, Color.white, TextAnchor.MiddleCenter);

            float y = 0.80f;
            Toggle(root, ref y, "settings.music", () => s.Music, v => s.Music = v);
            Toggle(root, ref y, "settings.sound", () => s.Sound, v => s.Sound = v);
            Toggle(root, ref y, "settings.vibration", () => s.Vibration, v => s.Vibration = v);
            Toggle(root, ref y, "settings.highlight", () => s.Highlight, v => s.Highlight = v);

            // Language
            UiFactory.Label(root, "LangLabel", new Vector2(0.06f, y), new Vector2(0.5f, y + 0.07f),
                Localization.T("settings.language"), 46, Color.white, TextAnchor.MiddleLeft);
            // Each button is as wide as its text; the row ends at the same right edge as the switches.
            float right = -0.06f * UiFactory.ReferenceWidth;
            for (int i = Settings.Languages.Length - 1; i >= 0; i--)
            {
                string lang = Settings.Languages[i];
                bool selected = Localization.Current == lang;
                var b = UiFactory.TextButton(root, "Lang " + lang, new Vector2(1, y + 0.008f), new Vector2(1, y + 0.062f),
                    Localization.T("lang." + lang), 34, selected ? Theme.ButtonGreen : Theme.ButtonDark, Color.white);
                b.onClick.AddListener(() =>
                {
                    s.Language = lang;
                    Localization.Load(lang);
                    _app.Rebuild();
                });
                var rt = (RectTransform)b.transform;
                float width = Mathf.Max(MinTouchArea.MinUnits, b.GetComponentInChildren<Text>().preferredWidth + 56f);
                rt.offsetMin = new Vector2(right - width, 0);
                rt.offsetMax = new Vector2(right, 0);
                right -= width + 24f;
            }

            UiFactory.Label(root, "Version", new Vector2(0.05f, 0.03f), new Vector2(0.95f, 0.07f),
                Localization.T("settings.version", Application.version), 32, new Color(1, 1, 1, 0.6f), TextAnchor.MiddleCenter);
        }

        static void Toggle(RectTransform root, ref float y, string key, Func<bool> get, Action<bool> set)
        {
            UiFactory.Label(root, key, new Vector2(0.06f, y), new Vector2(0.6f, y + 0.07f),
                Localization.T(key), 46, Color.white, TextAnchor.MiddleLeft);
            var b = UiFactory.TextButton(root, key + " switch", new Vector2(0.66f, y + 0.008f), new Vector2(0.94f, y + 0.062f),
                "", 40, Theme.ButtonDark, Color.white);
            Action paint = () =>
            {
                bool on = get();
                UiFactory.SetLabel(b, Localization.T(on ? "ui.on" : "ui.off"));
                b.targetGraphic.color = on ? Theme.ButtonGreen : Theme.ButtonDark;
            };
            b.onClick.AddListener(() => { set(!get()); paint(); });
            paint();
            y -= 0.09f;
        }
    }
}

using System.Collections;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>01: logo over the city, a bar and one line. Shown once at the start, while the level file is read.</summary>
    public sealed class LoadingScreen : IScreen
    {
        const float Seconds = 1.4f;
        readonly App _app;
        readonly System.Action _done;
        RectTransform _fill;

        public LoadingScreen(App app, System.Action done) { _app = app; _done = done; }

        public void Build(RectTransform root)
        {
            int city = _app.Progress.CurrentCity;
            CityBackdrop.Loading(_app.Stage, city);
            var page = MenuPage.Frames(_app, root);
            var m = page.Middle;
            Kit.Pic(m, "LogoShadow", Shapes.Spot, 70, 238, 250, 250).color = new Color(0, 0, 0, 0.45f);
            Kit.Pic(m, "Logo", Art.Get("Branding/logo_v2"), 100, 250, 190, 192.2f);
            Kit.Line(m, "Title", Localization.T("app.title"), FontKind.Serif, 46, Theme.GoldLight, 0, 462, 390, 56).HardShadow(2, Theme.GoldDark);
            Kit.Line(m, "Kind", Localization.T("app.kind"), FontKind.SansSemi, 14, Theme.Sand, 0, 526, 390, 20).Spaced(3);
            _fill = Parts.ProgressBar(page.Bottom, "Bar", 0.7f, 60, 716, 270, 20);
            string key = _app.IsFirstStart ? "loading.begins" : "loading.continues";
            Kit.Line(page.Bottom, "Line", Localization.T(key, Localization.City(city)), FontKind.Sans, 14, Theme.Sand, 14, 746, 362, 20);
            if (_done != null && Application.isPlaying) _app.StartCoroutine(Run());
        }

        IEnumerator Run()
        {
            bool warm = false;
            for (float t = 0; t < Seconds; t += Time.unscaledDeltaTime)
            {
                Parts.SetFill(_fill, Mathf.SmoothStep(0.05f, 1f, t / Seconds));
                if (!warm && t > Seconds * 0.3f) { LevelLibrary.Warm(); warm = true; }
                yield return null;
            }
            _done();
        }
    }
}

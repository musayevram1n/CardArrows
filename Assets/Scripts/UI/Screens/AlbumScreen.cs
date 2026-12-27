using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>14: one postcard for every city; the finished ones show their picture. Three columns, scrolls.</summary>
    public sealed class AlbumScreen : IScreen
    {
        const int Columns = 3;
        const float CardWidth = 102f, StepX = 128f, StepY = 130f, ViewTop = 218f, ViewBottom = 740f;

        readonly App _app;
        public AlbumScreen(App app) { _app = app; }

        public void Build(RectTransform root)
        {
            CityBackdrop.Dark(_app.Stage, _app.Progress.CurrentCity);
            var page = MenuPage.Create(_app, root, Localization.T("album.title"), Tab.Album);
            int done = 0;
            for (int i = 0; i < Cities.Count; i++) if (IsDone(i)) done++;
            Parts.Chip(page.Top, "Count", Localization.T("album.count", done, Cities.Count), 195, 188);

            var list = ScrollList.Create(_app.Stage, root, ViewTop, ViewBottom, (Cities.Count + Columns - 1) / Columns * StepY + 6);
            for (int i = 0; i < Cities.Count; i++)
                Postcard.Create(list, "Postcard " + Cities.Keys[i], IsDone(i) ? Art.Postcard(i) : null, Localization.City(i),
                    16 + i % Columns * StepX, 6 + i / Columns * StepY, CardWidth, 12);
        }

        bool IsDone(int city) { return Cities.IsCompleted(city, _app.Progress.HighestUnlocked); }
    }
}

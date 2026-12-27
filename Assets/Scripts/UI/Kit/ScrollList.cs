using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>Area between the title and the tab bar that scrolls when its content is higher (Album, Shop on small phones).</summary>
    public static class ScrollList
    {
        /// <param name="top">Upper edge in the mockup; follows the top of the safe area.</param>
        /// <param name="bottom">Lower edge in the mockup; follows its bottom.</param>
        /// <returns>The content: 390 wide, children at (x, y) from its upper left corner.</returns>
        public static RectTransform Create(Stage stage, RectTransform root, float top, float bottom, float height)
        {
            var fit = stage.Fit;
            float y = top + fit.TopShift, room = bottom + fit.BottomShift - y;
            var view = Kit.Rect(root, "List", (fit.Size.x - ScreenFit.Width) / 2, y, ScreenFit.Width, room);
            view.gameObject.AddComponent<RectMask2D>().softness = new Vector2Int(0, 6);
            var touch = view.gameObject.AddComponent<Image>();
            touch.color = Color.clear;
            var content = Kit.Rect(view, "Content", 0, 0, ScreenFit.Width, height);
            if (height <= room + 1) return content;

            content.pivot = new Vector2(0.5f, 1);
            content.anchoredPosition = new Vector2(ScreenFit.Width / 2, 0);
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = view;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;

            var track = Kit.Round(view, "Scrollbar", Theme.Hex(0xD4A84B, 0.2f), 2, 381, 8, 4, room - 18);
            var handle = Kit.Slice(Kit.Fill(track.transform, "Handle"), Shapes.Rounded(2), 1f);
            handle.color = Theme.Gold;
            var bar = track.gameObject.AddComponent<Scrollbar>();
            bar.transition = Selectable.Transition.None;
            bar.interactable = false;
            bar.handleRect = handle.rectTransform;
            bar.direction = Scrollbar.Direction.BottomToTop;
            scroll.verticalScrollbar = bar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;
            bar.size = room / height;
            bar.value = 1;
            return content;
        }
    }
}

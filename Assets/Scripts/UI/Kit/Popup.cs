using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// The one popup of the game: dark layer, golden frame 358 wide, title plate over its upper edge, optional round close button.
    /// The height follows the content; plate and frame together stand in the middle of the screen. Too long content scrolls.
    /// </summary>
    public sealed class Popup
    {
        public const float Width = 358f, ContentWidth = 306f, PlateOverlap = 29f;
        const float Side = (Width - ContentWidth) / 2, Bottom = 37f;

        /// <summary>The whole popup with its dark layer; named after the popup.</summary>
        public RectTransform Root { get; private set; }
        public RectTransform Frame { get; private set; }
        /// <summary>Content under each other; x is relative to Frame.</summary>
        public Column Content { get; private set; }
        /// <summary>Parent of the content.</summary>
        public RectTransform Body { get; private set; }

        readonly Stage _stage;
        RectTransform _screen;

        Popup(Stage stage) { _stage = stage; }

        /// <param name="name">Name of the object, for tests.</param>
        /// <param name="top">Free space above the content.</param>
        /// <param name="dim">Darkness of the layer behind it.</param>
        public static Popup Open(Stage stage, string name, string title, float top = 46f, float dim = 0.7f)
        {
            var p = new Popup(stage) { Root = Kit.Fill(stage.Popups, name) };
            var dark = p.Root.gameObject.AddComponent<Image>();   // also catches taps beside the popup
            dark.color = Theme.Hex(0x030814, dim);
            p._screen = UI.Frame.Create(stage, p.Root, UI.Frame.Side.Screen);
            p.Frame = Kit.Rect(p._screen, "Frame", 16, 0, Width, 400);
            Kit.Slice(Kit.Fill(p.Frame, "Gold"), Art.Ui("popup_frame_v1"), 0.28f);
            p.Body = Kit.Rect(p.Frame, "Body", 0, 0, Width, 400);
            Parts.TitlePlate(p.Frame, title, (Width - 250) / 2, -PlateOverlap);
            p.Content = new Column(p.Body, Side, ContentWidth, top);
            return p;
        }

        /// <summary>Call it when the content is complete: sets the height of the frame.</summary>
        public void Fit(float bottom = Bottom)
        {
            float height = Content.Y + bottom;
            float room = _stage.Fit.Size.y - _stage.Fit.SafeTop - Mathf.Max(_stage.Fit.SafeBottom, 8) - PlateOverlap - 16;
            bool scrolls = height > room;
            float shown = Mathf.Min(height, room);
            float middle = ScreenFit.Height / 2 + (scrolls ? (_stage.Fit.SafeTop - _stage.Fit.SafeBottom) / 2 : 0);
            Kit.Place(Frame, 16, middle - (shown + PlateOverlap) / 2 + PlateOverlap, Width, shown);
            Kit.Place(Body, 0, 0, Width, height);
            if (scrolls) MakeScroll(shown, height);
        }

        void MakeScroll(float shown, float height)
        {
            const float rim = 22f;   // the content disappears under the golden edge
            var view = Kit.Rect(Frame, "View", 0, rim, Width, shown - 2 * rim);
            view.SetSiblingIndex(Body.GetSiblingIndex());
            view.gameObject.AddComponent<RectMask2D>();
            var touch = view.gameObject.AddComponent<Image>();
            touch.color = Color.clear;
            Body.SetParent(view, false);
            Kit.Place(Body, 0, -rim, Width, height);
            Body.pivot = new Vector2(0.5f, 1);
            Body.anchoredPosition = new Vector2(Width / 2, rim);
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = Body;
            scroll.viewport = view;
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
        }

        /// <summary>The 390 x 844 area in the middle of the screen in which the frame stands, for things around the popup.</summary>
        public RectTransform Area { get { return _screen; } }

        /// <summary>Adds a button of its own row; it has its size already.</summary>
        public Button Add(Func<Transform, Button> make, float gapBefore)
        {
            var row = Content.Box("Row", ContentWidth, 0, gapBefore);
            var b = make(row);
            var rt = (RectTransform)b.transform;
            Kit.Place(row, Side, Content.Y, ContentWidth, rt.sizeDelta.y);
            Kit.Place(rt, (ContentWidth - rt.sizeDelta.x) / 2, 0, rt.sizeDelta.x, rt.sizeDelta.y);
            Content.Gap(rt.sizeDelta.y);
            return b;
        }

        /// <summary>Round button at the upper right corner.</summary>
        public void AddClose(Action onClick)
        {
            Kit.Press(Kit.Pic(Frame, "Close", Art.Ui("btn_close_v1"), Width + 8 - 44, -14, 44, 44), onClick);
        }

        /// <summary>Round picture with an icon at the start of a question.</summary>
        public void AddRoundIcon(UiIcon icon)
        {
            var box = Content.Box("Picture", 80, 80);
            Kit.Pic(Kit.Fill(box, "Round"), Art.Ui("btn_round_v1"));
            Kit.Icon(box, "Icon", icon, 19, 19, 42, 42);
        }

        /// <summary>Two buttons side by side.</summary>
        public void AddPair(float gapBefore, Func<Transform, Button> left, Func<Transform, Button> right)
        {
            var row = Content.Box("Buttons", ContentWidth, 54, gapBefore);
            left(row);
            var r = (RectTransform)right(row).transform;
            r.anchoredPosition += new Vector2(ContentWidth - r.sizeDelta.x, 0);
        }

        public void Close() { if (Root != null) Stage.Remove(Root.gameObject); Root = null; }
        public bool IsOpen { get { return Root != null; } }
    }
}

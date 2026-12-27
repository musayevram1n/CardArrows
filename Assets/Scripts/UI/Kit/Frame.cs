using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// A 390 x 844 area in the middle of the screen whose children stand at the coordinates of the mockups (x from the left,
    /// y down from the top). A top frame follows the upper edge of the safe area, a bottom frame the lower one, a middle frame
    /// stays halfway between them; on the mockup size all three are the same place.
    /// </summary>
    [ExecuteAlways]
    public sealed class Frame : MonoBehaviour
    {
        public enum Side { Top, Middle, Bottom, Screen, FreeMiddle, FreeBottom }

        Stage _stage;
        Side _side;

        public static RectTransform Create(Stage stage, Transform parent, Side side)
        {
            var rt = Kit.Rect(parent, side + "Frame", 0, 0, ScreenFit.Width, ScreenFit.Height);
            var f = rt.gameObject.AddComponent<Frame>();
            f._stage = stage; f._side = side;
            stage.FitChanged += f.Apply;
            f.Apply();
            return rt;
        }

        void OnDestroy() { if (_stage != null) _stage.FitChanged -= Apply; }

        void Apply()
        {
            if (this == null) return;
            var rt = (RectTransform)transform;
            var fit = _stage.Fit;
            float down = 0;
            switch (_side)
            {
                case Side.Top: down = fit.TopShift; break;
                case Side.Bottom: down = fit.BottomShift; break;
                case Side.Middle: down = (fit.TopShift + fit.BottomShift) / 2; break;
                case Side.FreeBottom: down = fit.FreeBottomShift; break;   // screens without a tab bar
                case Side.FreeMiddle: down = (fit.TopShift + fit.FreeBottomShift) / 2; break;
                case Side.Screen: down = (fit.Size.y - ScreenFit.Height) / 2; break;   // popups: the middle of the screen
            }
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(ScreenFit.Width, ScreenFit.Height);
            rt.anchoredPosition = new Vector2(0, -down);
        }
    }
}

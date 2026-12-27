using System;
using UnityEngine;
using UnityEngine.UI;

namespace CardArrows.UI
{
    /// <summary>
    /// The canvas of the interface and its layers, from back to front: pictures, shades, screen, popups. One unit is one point of the
    /// mockups (see ScreenFit); every layer covers the whole screen, also the notch and home indicator zones.
    /// </summary>
    public sealed class Stage
    {
        public Canvas Canvas { get; private set; }
        public ScreenFit Fit { get; private set; }
        /// <summary>After the size of the screen or its safe area changed.</summary>
        public event Action FitChanged;
        public RectTransform Backdrops { get; private set; }
        /// <summary>Dark layers over the pictures, under the screen.</summary>
        public RectTransform Shades { get; private set; }
        public RectTransform Screens { get; private set; }
        public RectTransform Popups { get; private set; }
        /// <summary>The table picture of the game screen over the city, or null.</summary>
        public CanvasGroup Table;
        /// <summary>A popup that stands in front of the city without the table.</summary>
        public RectTransform WithoutTable;

        /// <summary>
        /// Normalised safe area (0..1 of the screen) to use instead of Screen.safeArea.
        /// The preview tool and tests set it to simulate iPhone models; null = the real device value.
        /// </summary>
        public static Rect? SafeAreaOverride;

        readonly CanvasScaler _scaler;
        readonly CanvasGroup _behind;
        Vector2 _pixels;
        Rect _safe;

        public Stage(Transform parent)
        {
            var go = new GameObject("Stage", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(parent, false);
            Canvas = go.GetComponent<Canvas>();
            Canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            // Bent text and TextMeshPro need these vertex channels.
            Canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1 | AdditionalCanvasShaderChannels.Normal | AdditionalCanvasShaderChannels.Tangent;
            _scaler = go.GetComponent<CanvasScaler>();
            _scaler.uiScaleMode = CanvasScaler.ScaleMode.ConstantPixelSize;
            var ground = Kit.Fill(go.transform, "Ground").gameObject.AddComponent<Image>();
            ground.color = Theme.Navy;
            ground.raycastTarget = false;
            Backdrops = Kit.Fill(go.transform, "Backdrops");
            var behind = Kit.Fill(go.transform, "Behind");
            _behind = behind.gameObject.AddComponent<CanvasGroup>();
            Shades = Kit.Fill(behind, "Shades");
            Screens = Kit.Fill(behind, "Screens");
            Popups = Kit.Fill(go.transform, "Popups");
            Refresh();
        }

        /// <summary>Called every frame: follows a new screen size or safe area.</summary>
        public void Refresh()
        {
            Vector2 pixels = Canvas.renderingDisplaySize;
            if (pixels.x < 1 || pixels.y < 1) return;
            Rect safe = CurrentSafeArea();
            if (pixels == _pixels && safe == _safe) return;
            _pixels = pixels; _safe = safe;
            Fit = ScreenFit.Of(pixels, safe);
            _scaler.scaleFactor = Fit.Scale;
            Canvas.scaleFactor = Fit.Scale;
            if (FitChanged != null) FitChanged();
        }

        /// <summary>
        /// Called every frame. A popup stands in front of the city alone, under its own dark layer, as in the mockups: the screen
        /// and its shades fade out behind it and come back when the last popup is gone.
        /// </summary>
        public void HideBehindPopups()
        {
            Fade(_behind, Popups.childCount == 0);
            if (Table != null) Fade(Table, WithoutTable == null || WithoutTable.parent != Popups);
        }

        static void Fade(CanvasGroup group, bool visible)
        {
            float target = visible ? 1 : 0;
            group.alpha = Application.isPlaying ? Mathf.MoveTowards(group.alpha, target, Time.unscaledDeltaTime / 0.15f) : target;
        }

        static Rect CurrentSafeArea()
        {
            if (SafeAreaOverride.HasValue) return SafeAreaOverride.Value;
            var sa = Screen.safeArea;
            if (Screen.width <= 0 || Screen.height <= 0) return new Rect(0, 0, 1, 1);
            return new Rect(sa.xMin / Screen.width, sa.yMin / Screen.height, sa.width / Screen.width, sa.height / Screen.height);
        }

        /// <summary>Removes everything from a layer at once.</summary>
        public static void Clear(RectTransform layer)
        {
            for (int i = layer.childCount - 1; i >= 0; i--) Remove(layer.GetChild(i).gameObject);
        }

        public static void Remove(GameObject go)
        {
            if (Application.isPlaying) { go.SetActive(false); go.transform.SetParent(null, false); UnityEngine.Object.Destroy(go); }
            else UnityEngine.Object.DestroyImmediate(go);
        }
    }
}

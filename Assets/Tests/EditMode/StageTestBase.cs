using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;

namespace CardArrows.Tests
{
    /// <summary>A Stage drawn into a picture of a chosen screen size, without Play mode.</summary>
    public abstract class StageTestBase
    {
        protected Stage Stage;
        GameObject _root, _camera;
        RenderTexture _target;

        [SetUp] public void LoadTexts() { Localization.Load("en"); }

        [TearDown]
        public void Clean()
        {
            Stage.SafeAreaOverride = null;
            if (_root != null) Object.DestroyImmediate(_root);
            if (_camera != null) Object.DestroyImmediate(_camera);
            if (_target != null) _target.Release();
            Stage = null; _root = null; _camera = null; _target = null;
        }

        /// <summary>Sizes in points.</summary>
        protected Stage Make(int w, int h, float top, float bottom, int scale = 2)
        {
            Clean();
            Stage.SafeAreaOverride = Rect.MinMaxRect(0, bottom / h, 1, 1 - top / h);
            _target = new RenderTexture(w * scale, h * scale, 24);
            _root = new GameObject("Test stage");
            Stage = new Stage(_root.transform);
            _camera = new GameObject("Test camera");
            var cam = _camera.AddComponent<Camera>();
            cam.orthographic = true;
            cam.targetTexture = _target;
            Stage.Canvas.renderMode = RenderMode.ScreenSpaceCamera;
            Stage.Canvas.worldCamera = cam;
            Stage.Refresh();
            Canvas.ForceUpdateCanvases();
            return Stage;
        }

        /// <summary>Where an element is on the screen, in units from the upper left corner (y goes down).</summary>
        protected Rect OnScreen(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            var canvas = (RectTransform)Stage.Canvas.transform;
            Vector2 a = canvas.InverseTransformPoint(c[0]), b = canvas.InverseTransformPoint(c[2]);
            Vector2 half = Stage.Fit.Size / 2;
            return Rect.MinMaxRect(a.x + half.x, half.y - b.y, b.x + half.x, half.y - a.y);
        }

        protected static void AreClose(Rect expected, Rect actual, string what, float tolerance = 0.1f)
        {
            Assert.AreEqual(expected.x, actual.x, tolerance, what + " x " + actual);
            Assert.AreEqual(expected.y, actual.y, tolerance, what + " y " + actual);
            Assert.AreEqual(expected.width, actual.width, tolerance, what + " width " + actual);
            Assert.AreEqual(expected.height, actual.height, tolerance, what + " height " + actual);
        }
    }
}

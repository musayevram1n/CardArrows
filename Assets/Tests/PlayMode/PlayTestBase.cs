using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>Starts the app with an in-memory save before each test and removes it afterwards.</summary>
    public abstract class PlayTestBase
    {
        protected App App_;
        protected MemorySaveService Save;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            App.AutoStart = false;
            foreach (var a in Object.FindObjectsByType<App>(FindObjectsSortMode.None)) Object.Destroy(a.gameObject);
            yield return null;
            Save = new MemorySaveService();
            App_ = new GameObject("TestApp").AddComponent<App>();
            App_.Init(Save, false);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (App_ != null) Object.Destroy(App_.gameObject);
            App.AutoStart = true;
            App.SafeAreaOverride = null;
            yield return null;
        }

        protected GameScreen Game { get { return (GameScreen)App_.Current; } }

        /// <summary>Clicks a button found by path under the current screen.</summary>
        protected static void Click(Transform root, string path) { root.Find(path).GetComponent<Button>().onClick.Invoke(); }

        protected void Tap(int x, int y)
        {
            foreach (var v in Game.TappableCards())
                if (v.X == x && v.Y == y) { v.Rect.GetComponent<Button>().onClick.Invoke(); return; }
        }

        protected static Rect WorldRect(RectTransform rt)
        {
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(Mathf.Min(c[0].x, c[2].x), Mathf.Min(c[0].y, c[2].y), Mathf.Max(c[0].x, c[2].x), Mathf.Max(c[0].y, c[2].y));
        }
    }
}

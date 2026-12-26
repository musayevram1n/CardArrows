using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>Menu / Restart ask before throwing away progress, but not before the first move.</summary>
    public class NavigationTests
    {
        App _app;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            App.AutoStart = false;
            foreach (var a in Object.FindObjectsByType<App>(FindObjectsSortMode.None)) Object.Destroy(a.gameObject);
            yield return null;
            _app = new GameObject("TestApp").AddComponent<App>();
            _app.Init(new MemorySaveService(), false);
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_app != null) Object.Destroy(_app.gameObject);
            App.AutoStart = true;
            yield return null;
        }

        static void Click(GameScreen s, string name) { s.Root.Find(name).GetComponent<Button>().onClick.Invoke(); }

        static void TakeOneCard(GameScreen s)
        {
            foreach (var v in s.TappableCards())
                if (s.State.CanTake(v.X, v.Y)) { v.Rect.GetComponent<Button>().onClick.Invoke(); return; }
            Click(s, "Stock");
        }

        [UnityTest]
        public IEnumerator MenuBeforeFirstMoveLeavesAtOnce()
        {
            _app.ShowGame(7);
            yield return null;
            Click((GameScreen)_app.Current, "Menu");
            Assert.IsInstanceOf<HomeScreen>(_app.Current);
        }

        [UnityTest]
        public IEnumerator MenuAfterAMoveAsksAndNoStays()
        {
            _app.ShowGame(7);
            yield return null;
            var s = (GameScreen)_app.Current;
            TakeOneCard(s);
            Click(s, "Menu");
            Assert.AreSame(s, _app.Current, "left without asking");
            var dialog = s.Root.Find(ConfirmDialog.ObjectName);
            Assert.IsNotNull(dialog);
            dialog.Find("Box/No").GetComponent<Button>().onClick.Invoke();
            yield return null;
            Assert.AreSame(s, _app.Current);
            Assert.IsNull(s.Root.Find(ConfirmDialog.ObjectName));

            Click(s, "Menu");
            s.Root.Find(ConfirmDialog.ObjectName + "/Box/Yes").GetComponent<Button>().onClick.Invoke();
            Assert.IsInstanceOf<HomeScreen>(_app.Current);
        }

        [UnityTest]
        public IEnumerator RestartAfterAMoveAsksToo()
        {
            _app.ShowGame(7);
            yield return null;
            var s = (GameScreen)_app.Current;
            TakeOneCard(s);
            Click(s, "Restart");
            Assert.AreSame(s, _app.Current);
            s.Root.Find(ConfirmDialog.ObjectName + "/Box/Yes").GetComponent<Button>().onClick.Invoke();
            Assert.AreNotSame(s, _app.Current);
            Assert.IsInstanceOf<GameScreen>(_app.Current);
        }
    }
}

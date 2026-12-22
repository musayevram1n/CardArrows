using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>Every card on levels 1-20 must receive a tap at its centre and near all four corners.</summary>
    public class CardTouchTests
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

        [UnityTest]
        public IEnumerator EveryCardOnLevels1To20ReceivesTaps()
        {
            var problems = new System.Collections.Generic.List<string>();
            for (int level = 1; level <= 20; level++)
            {
                _app.ShowGame(level);
                yield return null;
                yield return null;
                var screen = (GameScreen)_app.Current;
                Assert.Greater(System.Linq.Enumerable.Count(screen.TappableCards()), 0, "Level " + level + " shows no cards");
                foreach (var p in RaycastProbe.CheckCards(screen, _app.Canvas))
                    problems.Add("Level " + level + ": " + p);

                // Take one takeable card and probe the others while it is still flying.
                foreach (var v in screen.TappableCards())
                {
                    if (!screen.State.CanTake(v.X, v.Y)) continue;
                    v.Rect.GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
                    break;
                }
                yield return new WaitForSecondsRealtime(0.1f);
                foreach (var p in RaycastProbe.CheckCards(screen, _app.Canvas))
                    problems.Add("Level " + level + " (card flying): " + p);
            }
            Assert.IsEmpty(problems, string.Join("\n", problems));
        }
    }
}

using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    public class MessageTests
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
        public IEnumerator MistakeMessageGoesAwayAndTutorialLineComesBack()
        {
            _app.ShowGame(2);
            yield return null;
            var s = (GameScreen)_app.Current;
            string lesson = s.MessageText;
            Assert.IsNotEmpty(lesson);
            // tap a card that cannot be taken (not glowing)
            CardView wrong = null;
            foreach (var v in s.TappableCards()) if (!v.Glow.enabled) { wrong = v; break; }
            Assert.IsNotNull(wrong, "level 2 has no untakeable card at the start");
            wrong.Rect.GetComponent<Button>().onClick.Invoke();
            Assert.AreNotEqual(lesson, s.MessageText, "no mistake message");
            yield return new WaitForSecondsRealtime(GameScreen.MistakeMessageSeconds + 0.3f);
            Assert.AreEqual(lesson, s.MessageText);
        }
    }
}

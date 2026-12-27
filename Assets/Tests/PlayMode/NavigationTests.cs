using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>Pause, leaving and restarting: the game asks before throwing away progress, but not before the first move.</summary>
    public class NavigationTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator PauseOpensAndGoesOn()
        {
            yield return OpenLevel(7);
            var game = Game;
            Press("Home");
            Assert.IsNotNull(Popup(PausePopup.Name));
            var behind = App_.Stage.Screens.GetComponentInParent<CanvasGroup>();
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(0f, behind.alpha, "the board is seen behind the popup");
            PressIn(PausePopup.Name, "Continue");
            yield return new WaitForSecondsRealtime(0.4f);
            Assert.AreEqual(1f, behind.alpha, "the board did not come back");
            Assert.IsNull(Popup(PausePopup.Name));
            Assert.AreSame(game, App_.Current);
        }

        [UnityTest]
        public IEnumerator BeforeTheFirstMoveTheMapOpensAtOnce()
        {
            yield return OpenLevel(7);
            Press("Home");
            PressIn(PausePopup.Name, "Map");
            Assert.IsInstanceOf<MapScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator AfterAMoveTheGameAsksAndNoStays()
        {
            yield return OpenLevel(7);
            var game = Game;
            MakeAMove();
            Press("Home");
            PressIn(PausePopup.Name, "Map");
            Assert.AreSame(game, App_.Current, "left without asking");
            PressIn("Confirm", "No");
            yield return null;
            Assert.AreSame(game, App_.Current);
            Assert.IsNull(Popup("Confirm"));
            Press("Home");
            PressIn(PausePopup.Name, "Map");
            PressIn("Confirm", "Yes");
            Assert.IsInstanceOf<MapScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator RestartAfterAMoveAsksToo()
        {
            yield return OpenLevel(7);
            var game = Game;
            MakeAMove();
            Press("Restart");
            Assert.AreSame(game, App_.Current);
            PressIn("Confirm", "Yes");
            Assert.AreNotSame(game, App_.Current);
            Assert.IsInstanceOf<GameScreen>(App_.Current);
        }

        [UnityTest]
        public IEnumerator ALanguageChangeKeepsTheGameAndSettingsOpen()
        {
            yield return OpenLevel(7);
            MakeAMove();
            var game = Game;
            var state = game.State;
            int cards = state.Board.Count;
            Press("Home");
            PressIn(PausePopup.Name, "Settings");
            PressIn(SettingsPopup.Name, "Language/Open");
            PressIn(SettingsPopup.LanguageName, "de/Choose");
            yield return null;
            Assert.AreEqual("de", Localization.Current);
            Assert.AreEqual("de", App_.Settings.Language);
            Assert.AreSame(game, App_.Current);
            Assert.AreSame(state, Game.State);
            Assert.AreEqual(cards, System.Linq.Enumerable.Count(Game.TappableCards()));
            Assert.IsNull(Popup(SettingsPopup.LanguageName), "the list closes");
            PressIn(SettingsPopup.Name, "Close");
            Assert.IsNotNull(Popup(PausePopup.Name), "back in the Pause menu");
            Localization.Load("en");
        }
    }
}

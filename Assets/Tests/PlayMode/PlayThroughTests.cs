using System.Collections;
using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    /// <summary>
    /// Whole levels from Home to the next level, at the speed of a quick player: the first one, the one after the lessons, and
    /// the first levels with closed and with ice cards. After every move the table shows the same as the rules.
    /// </summary>
    public class PlayThroughTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator FromHomeToTheNextLevel([Values(1, 6, 41, 101)] int level)
        {
            for (int l = 1; l < level; l++) App_.Progress.RecordWin(l, 3);
            int coins = App_.Progress.Coins;
            App_.ShowHome();
            yield return null;
            Press("Cta");
            yield return null;
            Assert.AreEqual(level, Game.Level.Number);
            for (int i = 0; i < 6 && Popup(NewPopup.Name) != null; i++) { PressIn(NewPopup.Name, "Ok"); yield return null; }
            Assert.IsNull(Popup(NewPopup.Name));

            int move = 0;
            foreach (var s in new List<SolutionStep>(Game.Level.Solution))
            {
                int cards = Game.State.Board.Count;
                if (s.IsDraw) Press("Stock");
                else
                {
                    bool ice = Game.State.IsIce(s.X, s.Y);
                    Tap(s.X, s.Y);
                    if (ice)
                    {
                        Assert.AreEqual(cards, Game.State.Board.Count, "the first tap only breaks the ice");
                        yield return new WaitForSecondsRealtime(0.1f);
                        Tap(s.X, s.Y);
                    }
                    Assert.AreEqual(cards - 1, Game.State.Board.Count);
                }
                yield return new WaitForSecondsRealtime(++move % 4 == 0 ? 0.4f : 0.1f);
                CheckTable();
            }
            Assert.AreEqual(GameStatus.Won, Game.State.Status);
            Assert.AreEqual(3, Game.State.Lives);
            yield return new WaitForSecondsRealtime(0.8f);
            Assert.IsNotNull(Popup(WinPopup.Name));
            Assert.Greater(App_.Progress.Coins, coins);
            PressIn(WinPopup.Name, "Next");
            yield return null;
            Assert.AreEqual(level + 1, App_.Progress.CurrentLevel);
        }

        void CheckTable()
        {
            var seen = new HashSet<int>();
            foreach (var v in Game.TappableCards())
            {
                seen.Add(v.Y * 100 + v.X);
                Assert.AreEqual(Game.State.IsClosed(v.X, v.Y), v.Closed, "card " + v.X + "," + v.Y);
                Assert.AreEqual(Game.State.IsIce(v.X, v.Y), v.Rect.Find("Ice").GetComponent<UnityEngine.UI.Image>().enabled, "ice " + v.X + "," + v.Y);
            }
            if (Game.State.Status == GameStatus.Playing) Assert.AreEqual(Game.State.Board.Count, seen.Count);
        }
    }
}

using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    /// <summary>The hand must not cover the rank, suit or arrow of any card, and must stay on screen.</summary>
    public class PointerTests : PlayTestBase
    {
        void CheckPointer(string where, bool strict)
        {
            var p = Game.Pointer;
            Assert.IsNotNull(p.Target, where + ": no pointer");
            var screen = new Rect(0, 0, Game.Layout.Width, Game.Layout.Height);
            foreach (float back in new[] { 0f, HandPlacer.Bob })
                foreach (var part in HandPlacer.Parts(p.Place, back))
                {
                    Assert.AreEqual(part.width * part.height, HandPlacer.Overlap(part, screen), 1f, where + ": the hand leaves the screen");
                    if (!strict) continue;
                    foreach (var info in Game.CardInfoRects())
                        Assert.AreEqual(0f, HandPlacer.Overlap(part, info), 0.5f, where + ": the hand covers a rank, suit or arrow");
                }
        }

        [UnityTest]
        public IEnumerator TutorialHandOnLevel1PointsBesideTheArrow()
        {
            yield return OpenLevel(1);
            // follow the hand through the whole level
            for (int i = 0; i < 12 && Game.Pointer.Target != null; i++)
            {
                CheckPointer("Level 1 step " + i, true);
                Game.Pointer.Target.GetComponent<Button>().onClick.Invoke();
                yield return new WaitForSecondsRealtime(0.35f);
            }
        }

        [UnityTest]
        public IEnumerator HintHandStaysOnScreenOnLevels5To20()
        {
            for (int level = 5; level <= 20; level++)
            {
                App_.Progress.AddCoins(100);   // free hints run out by level 8; the test must not run out of coins
                yield return OpenLevel(level);
                Press("Helper Hint");
                yield return null;
                CheckPointer("Level " + level, false);
            }
        }

        [UnityTest]
        public IEnumerator PressingHintAgainCostsNothingUntilAMoveIsMade()
        {
            yield return OpenLevel(12);
            Assert.AreEqual(3, App_.Boosters.Count(BoosterType.Hint));
            Press("Helper Hint");
            int afterFirst = App_.Boosters.Count(BoosterType.Hint);
            var target = Game.Pointer.Target;
            Assert.IsNotNull(target);
            for (int i = 0; i < 3; i++) Press("Helper Hint");
            Assert.AreEqual(afterFirst, App_.Boosters.Count(BoosterType.Hint), "a repeated press used another hint");
            Assert.AreSame(target, Game.Pointer.Target);

            // The same without any hints left: the shown hint must not cost coins either.
            while (App_.Boosters.Count(BoosterType.Hint) > 0) App_.Boosters.TryConsume(BoosterType.Hint);
            int coins = App_.Progress.Coins;
            Press("Helper Hint");
            Assert.AreEqual(coins, App_.Progress.Coins, "a repeated press cost coins");

            target.GetComponent<Button>().onClick.Invoke();   // make the hinted move
            Assert.IsNull(Game.Pointer.Target);
        }
    }
}

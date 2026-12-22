using System.Collections;
using CardArrows.Meta;
using NUnit.Framework;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace CardArrows.Tests
{
    public class HintButtonTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator PressingHintAgainCostsNothingUntilAMoveIsMade()
        {
            App_.ShowGame(12);
            yield return null;
            int count = App_.Boosters.Count(BoosterType.Hint);
            Assert.AreEqual(3, count);
            Click(Game.Root, "Booster Hint");
            int afterFirst = App_.Boosters.Count(BoosterType.Hint);
            var target = Game.PointerTarget;
            Assert.IsNotNull(target);
            for (int i = 0; i < 3; i++) Click(Game.Root, "Booster Hint");
            Assert.AreEqual(afterFirst, App_.Boosters.Count(BoosterType.Hint), "a repeated press used another hint");
            Assert.AreSame(target, Game.PointerTarget);

            // The same without any hints left: the shown hint must not cost coins either.
            while (App_.Boosters.Count(BoosterType.Hint) > 0) App_.Boosters.TryConsume(BoosterType.Hint);
            int coins = App_.Progress.Coins;
            Click(Game.Root, "Booster Hint");
            Assert.AreEqual(coins, App_.Progress.Coins, "a repeated press cost coins");

            target.GetComponent<Button>().onClick.Invoke();   // make the hinted move
            Assert.IsNull(Game.PointerTarget);
        }
    }
}

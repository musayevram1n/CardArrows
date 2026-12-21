using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class HintRulesTests
    {
        [Test]
        public void HintIsFreeOnlyWithHighlightAndExactlyOneMove()
        {
            Assert.IsTrue(HintRules.IsFree(true, 1));
            Assert.IsFalse(HintRules.IsFree(false, 1));
            Assert.IsFalse(HintRules.IsFree(true, 2));
            Assert.IsFalse(HintRules.IsFree(true, 0));
        }

        [Test]
        public void NoWinningMoveTextNamesUndoOnlyOnceUnlocked()
        {
            Assert.AreEqual("msg.no_winning_move_restart", HintRules.NoWinningMoveKey(5));
            Assert.AreEqual("msg.no_winning_move_restart", HintRules.NoWinningMoveKey(14));
            Assert.AreEqual("msg.no_winning_move", HintRules.NoWinningMoveKey(15));
            Assert.AreEqual("msg.no_winning_move", HintRules.NoWinningMoveKey(200));
        }

        [Test]
        public void LegalMoveCountCountsTakesAndDraw()
        {
            var b = new Board(3, 3);
            b.Set(0, 0, new Card(5, 0, Direction.Up));    // clear, fits 4
            b.Set(2, 2, new Card(3, 0, Direction.Down));  // clear, fits 4
            b.Set(1, 1, new Card(9, 0, Direction.Left));  // clear, does not fit
            var g = new GameState(b, new FaceCard(4, 1), new List<FaceCard> { new FaceCard(10, 2) });
            Assert.AreEqual(3, g.LegalMoveCount());       // two takes + draw
            var g2 = new GameState(b, new FaceCard(4, 1), new List<FaceCard>());
            Assert.AreEqual(2, g2.LegalMoveCount());
        }
    }
}

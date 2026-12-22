using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using NUnit.Framework;

namespace CardArrows.Tests
{
    public class HintRulesTests
    {
        [Test]
        public void HighlightIsOnlyOnLevels1To10()
        {
            Assert.IsTrue(HintRules.Highlight(1) && HintRules.Highlight(10));
            Assert.IsFalse(HintRules.Highlight(11) || HintRules.Highlight(300));
        }

        [Test]
        public void HintIsFreeOnlyWithHighlightAndExactlyOneMove()
        {
            Assert.IsTrue(HintRules.IsFree(true, 1));
            Assert.IsFalse(HintRules.IsFree(false, 1));
            Assert.IsFalse(HintRules.IsFree(true, 2));
            Assert.IsFalse(HintRules.IsFree(true, 0));
        }

        [Test]
        public void NoWinningMoveTextNamesOnlyBoostersThatHelp()
        {
            Assert.AreEqual("msg.no_winning_move_restart", HintRules.NoWinningMoveKey(false, false));
            Assert.AreEqual("msg.no_winning_move_joker", HintRules.NoWinningMoveKey(true, false));
            Assert.AreEqual("msg.no_winning_move_undo", HintRules.NoWinningMoveKey(false, true));
            Assert.AreEqual("msg.no_winning_move_both", HintRules.NoWinningMoveKey(true, true));
        }

        [Test]
        public void RescueNamesOnlyUnlockedAndUsefulBoosters()
        {
            // One card 9, table 5, stock 2 (no fair stock): lost, but a joker takes the 9.
            var b = new Board(3, 3);
            b.Set(0, 0, new Card(9, 0, Direction.Up));
            var g = new GameState(b, new FaceCard(5, 0), new List<FaceCard> { new FaceCard(2, 0) });
            var r = RescueFinder.Find(g, true, true);
            Assert.IsTrue(r.Joker);
            Assert.IsFalse(r.Undo, "nothing to undo");
            Assert.IsFalse(RescueFinder.Find(g, false, false).Joker, "a locked joker must not be offered");

            // Two 9s apart from each other: one joker is not enough.
            b.Set(2, 0, new Card(9, 1, Direction.Up));
            g = new GameState(b, new FaceCard(5, 0), new List<FaceCard> { new FaceCard(2, 0) });
            Assert.IsFalse(RescueFinder.Find(g, true, true).Joker);
        }

        [Test]
        public void RescueFindsUndoAfterAWastedDraw()
        {
            var b = new Board(3, 3);
            b.Set(0, 0, new Card(6, 0, Direction.Up));
            var g = new GameState(b, new FaceCard(5, 0), new List<FaceCard> { new FaceCard(2, 0), new FaceCard(3, 0) });
            g.DrawFromStock();
            Assert.AreEqual(SolveResult.Unsolvable, Solver.IsSolvable(g));
            Assert.IsTrue(RescueFinder.Find(g, false, true).Undo);
            Assert.IsTrue(g.CanUndo, "looking must not use the undo");
            Assert.AreEqual(2, g.Top.Rank);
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

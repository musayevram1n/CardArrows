using System.Collections;
using CardArrows.Meta;
using CardArrows.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace CardArrows.Tests
{
    public class MessageTests : PlayTestBase
    {
        [UnityTest]
        public IEnumerator MistakeMessageGoesAwayAndTutorialLineComesBack()
        {
            yield return OpenLevel(2);
            string lesson = Game.MessageText;
            Assert.IsNotEmpty(lesson);
            var wrong = FirstCard(v => !CanTake(v));
            Assert.IsNotNull(wrong, "level 2 has no untakeable card at the start");
            Tap(wrong.X, wrong.Y);
            Assert.AreNotEqual(lesson, Game.MessageText, "no mistake message");
            yield return new WaitForSecondsRealtime(GameScreen.MistakeMessageSeconds + 0.3f);
            Assert.AreEqual(lesson, Game.MessageText);
        }

        [UnityTest]
        public IEnumerator TheBlockingCardIsRedAsLongAsTheMessage()
        {
            yield return OpenLevel(12);
            Assert.IsEmpty(Game.MessageText, "normal levels have no line");
            var blocked = FirstCard(v => !Game.State.IsClear(v.X, v.Y));
            Tap(blocked.X, blocked.Y);
            var blocker = Game.Board[Game.State.LastBlockerX, Game.State.LastBlockerY];
            Assert.IsTrue(blocker.IsBlockerShown);
            Assert.AreEqual(Localization.T("msg.blocked"), Game.MessageText);
            yield return new WaitForSecondsRealtime(GameScreen.MistakeMessageSeconds + 0.3f);
            Assert.IsFalse(blocker.IsBlockerShown);
            Assert.IsEmpty(Game.MessageText);
        }

        [UnityTest]
        public IEnumerator EveryMessageFitsOnOneLine([ValueSource(typeof(Settings), "Languages")] string lang)
        {
            Localization.Load(lang);
            yield return OpenLevel(12);
            var line = new MessageLine(App_, Game.Area, 390, 200, null);
            foreach (var key in new[] { "tutorial.1", "tutorial.2", "tutorial.3", "msg.hint", "msg.blocked", "msg.blocked_tutorial", "msg.nothing_to_undo", "msg.joker",
                "msg.no_winning_move_restart", "msg.no_winning_move_joker", "msg.no_winning_move_undo", "msg.no_winning_move_both", "streak.intro", "streak.joker" })
                Check(line, key, Localization.T(key));
            Check(line, "msg.wrong_rank", Localization.T("msg.wrong_rank", "10", "10"));
            Check(line, "msg.no_coins", Localization.T("msg.no_coins", 240));
            Check(line, "msg.opens_at", Localization.T("msg.opens_at", 15));
            Check(line, "streak.coins", Localization.T("streak.coins", 15));
        }

        static void Check(MessageLine line, string key, string text)
        {
            line.SetLesson(text);
            var t = line.Rect.GetComponentInChildren<TMPro.TMP_Text>();
            Assert.GreaterOrEqual(t.fontSize, Kit.MinText);
            Assert.LessOrEqual(t.GetPreferredValues(t.text, 9999, 0).x, MessageLine.RoomIn(390) + 0.5f, key + " is too long: " + text);
        }
    }
}

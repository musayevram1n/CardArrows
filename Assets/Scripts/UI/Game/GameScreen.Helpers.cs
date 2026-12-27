using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>Hint, Joker and Undo (GDD 6.2).</summary>
    public sealed partial class GameScreen
    {
        readonly Dictionary<BoosterType, HelperButton> _helpers = new Dictionary<BoosterType, HelperButton>();
        // The hint shown for the current position. It stays valid (and free to show again) until a move changes the position.
        SolutionStep? _activeHint;

        void BuildHelpers()
        {
            foreach (var t in Boosters.All)
            {
                var type = t;
                _helpers[t] = new HelperButton(_area, _layout, t, !Boosters.IsUnlockedAt(t, HelperLevel), () => OnHelper(type));
            }
        }

        void RefreshHelpers()
        {
            foreach (var kv in _helpers) kv.Value.Show(_app.Boosters.Count(kv.Key), Boosters.Price(kv.Key));
        }

        /// <summary>Unlocked, and the player has one or can pay for one.</summary>
        bool CanUse(BoosterType t) { return !_helpers[t].Locked && _app.Boosters.CanAfford(t); }

        void Answer(string text) { _message.Say(text, AnswerSeconds); }

        void OnHelper(BoosterType t)
        {
            if (_state.Status != GameStatus.Playing) return;
            if (_helpers[t].Locked) { Answer(Localization.T("msg.opens_at", Boosters.UnlockLevel(t))); return; }
            if (t == BoosterType.Hint && _activeHint.HasValue) { ShowHint(_activeHint.Value); return; }
            bool free = t == BoosterType.Hint && !IsDaily && HintRules.IsFree(HintRules.Highlight(_levelNumber), _state.LegalMoveCount());
            if (!free && !_app.Boosters.CanAfford(t)) { Answer(Localization.T("msg.no_coins", Boosters.Price(t))); return; }
            if (t == BoosterType.Hint) UseHint(free); else if (t == BoosterType.Undo) UseUndo(); else UseJoker();
            Refresh();
        }

        void UseHint(bool free)
        {
            SolutionStep step;
            if (HintFinder.Find(_level, _state, out step) == HintResult.NoWinningMove)
            {
                var rescue = RescueFinder.Find(_state, CanUse(BoosterType.Joker), CanUse(BoosterType.Undo));
                Answer(Localization.T(HintRules.NoWinningMoveKey(rescue.Joker, rescue.Undo)));
                return;
            }
            if (!free) _app.Boosters.TryConsume(BoosterType.Hint);
            _activeHint = step;
            ShowHint(step);
        }

        void ShowHint(SolutionStep step)
        {
            _message.SetLesson(DefaultMessage());
            PointAt(step);
        }

        void UseUndo()
        {
            if (!_state.CanUndo) { Answer(Localization.T("msg.nothing_to_undo")); return; }
            _app.Boosters.TryConsume(BoosterType.Undo);
            int x, y;
            _state.Undo(out x, out y);
            if (_streak != null) _streak.Undo();
            _activeHint = null;
            HidePointer();
            _board.ShowBlocker(null);
            if (x >= 0) _board.PutBack(_state, x, y, OnCardTapped);
            ShowTopNow();
            _message.SetLesson(DefaultMessage());
        }

        void UseJoker()
        {
            if (_state.Top.IsJoker) return;
            _app.Boosters.TryConsume(BoosterType.Joker);
            _state.UseJoker();
            if (_streak != null) _streak.Joker();
            _activeHint = null;
            HidePointer();
            ShowTopNow();
            _app.Play(Anim.Pop(_tray.TableCard, 0.25f, 0.3f));
            Answer(Localization.T("msg.joker"));
        }

        /// <summary>The number on a helper's badge (for tests).</summary>
        public string HelperBadge(BoosterType t) { return _helpers[t].BadgeText; }
        public HelperButton Helper(BoosterType t) { return _helpers[t]; }
    }
}

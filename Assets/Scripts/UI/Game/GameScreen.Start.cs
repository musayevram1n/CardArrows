using System;
using System.Collections.Generic;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>What a level shows before the first move, and its Pause menu.</summary>
    public sealed partial class GameScreen
    {
        /// <summary>Opens the popup again that is on the screen now (after a rebuild); null = none.</summary>
        Action _openPopup;
        Popup _popup;

        void OpenPopup(Func<Popup> show)
        {
            ClosePopup();
            _popup = show();
            _openPopup = () => _popup = show();
        }

        void ClosePopup()
        {
            if (_popup != null) _popup.Close();
            _popup = null;
            _openPopup = null;
        }

        /// <summary>After a rebuild: the popup that was open, or the end of the level that was not shown yet.</summary>
        void Resume()
        {
            if (_openPopup != null) _openPopup();
            else if (_finished) ShowEnd();
            else UpdateTutorialPointer();
        }

        /// <summary>One after the other: new helper, new kind of card, "+2 cards", difficulty. Usually none of them.</summary>
        void Welcome()
        {
            var steps = new Queue<Func<Action, bool>>();   // each gets what comes next; false = nothing to show
            foreach (var t in _app.Boosters.GrantUnlocks(HelperLevel))
            {
                var type = t;
                steps.Enqueue(next => { OpenPopup(() => NewPopup.Helper(_app, type, () => { ClosePopup(); _app.Play(Anim.Pop(_helpers[type].Rect, 0.25f, 0.4f)); next(); })); return true; });
            }
            foreach (bool ice in new[] { false, true })
            {
                bool kind = ice;
                if ((kind ? _state.Ice : _state.Closed) != 0 && _app.Progress.IsFirstTime(kind ? "ice" : "closed"))
                    steps.Enqueue(next => { OpenPopup(() => NewPopup.Kind(_app, kind, () => { ClosePopup(); next(); })); return true; });
            }
            if (!IsDaily)
            {
                steps.Enqueue(OfferHeadStart);
                steps.Enqueue(next =>
                {
                    if (_level.Tag == LevelTag.Normal) return false;
                    DifficultyBanner.Show(_app, _levelNumber, _level.Tag, next);
                    return true;
                });
            }
            Action run = null;
            run = () =>
            {
                while (steps.Count > 0) if (steps.Dequeue()(run)) return;
                Refresh();
                UpdateTutorialPointer();
            };
            run();
        }

        /// <summary>After 3 losses in a row on this level: start with +2 cards for an ad; free with "No Ads" (GDD 6.3 b).</summary>
        bool OfferHeadStart(Action next)
        {
            if (!_app.Attempts.OffersHeadStart(_levelNumber)) return false;
            bool free = _app.Purchases.RemoveAds;
            if (!free && !_app.Ads.IsReady || _level.Stock.Count == 0) return false;
            var cards = BonusCards.Find(_state, BonusCards.HeadStart);
            if (cards == null) return false;

            Action<bool> answer = accepted =>
            {
                ClosePopup();
                _app.Attempts.ClearLosses(_levelNumber);   // a "No" is respected for the next 3 losses
                if (accepted)
                {
                    _state.AddStock(cards);
                    Refresh();
                    _app.Play(Anim.Pop(_tray.Stock, 0.3f, 0.35f));
                }
                next();
            };
            OpenPopup(() => HeadStartPopup.Show(_app, Title, BonusCards.HeadStart, free,
                () => { if (free) answer(true); else _app.Ads.Show("head_start", answer); }, () => answer(false)));
            return true;
        }

        // ---------- pause, restart, leave ----------

        /// <summary>Leaving now would throw away progress (GDD 10).</summary>
        bool MustAsk { get { return _state.Status == GameStatus.Playing && _state.HasProgress; } }

        void OnHome()
        {
            string where = IsDaily ? Title : Localization.T("ui.level_city", _levelNumber, Localization.City(City));
            OpenPopup(() => PausePopup.Show(_app, where, ClosePopup, OnRestart, () => { ClosePopup(); _app.ShowSettings(OnHome); }, () => Ask("leave", Leave)));
        }

        void OnRestart() { Ask("restart", Again); }

        void Ask(string key, Action yes)
        {
            if (!MustAsk) { yes(); return; }
            OpenPopup(() => QuestionPopup.Confirm(_app, key, yes, ClosePopup));
        }

        void Leave() { if (IsDaily) _app.ShowDaily(); else _app.ShowMap(); }

        /// <summary>The same level once more: the next deal, if a move was made. A day has only one deal.</summary>
        void Again() { if (IsDaily) _app.ShowDailyGame(_day); else _app.ShowGame(_levelNumber); }
    }
}

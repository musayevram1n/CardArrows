using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using CardArrows.Core;
using CardArrows.Generation;
using CardArrows.Meta;
using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>What happens when a level is won or lost (GDD 6.3).</summary>
    public sealed partial class GameScreen
    {
        /// <summary>The last card has landed before a popup opens.</summary>
        const float EndDelay = 0.35f;

        bool _finished, _shown;     // the level ended; its popup was shown once
        int _continues;             // offers "+3" accepted in this attempt
        bool _offerRefused;
        WinPopup.Data _win;
        bool _cityCompleted;
        Task<Mistake> _mistakeSearch;
        Mistake _mistake;

        void CheckEnd()
        {
            if (_state.Status == GameStatus.Playing || _finished) return;
            _finished = true;
            _shown = _offerRefused = false;
            HidePointer();
            if (_state.Status == GameStatus.Won) RecordWin(); else RecordLoss();
            _top.Coins.Set(_app.Progress.Coins);
            if (Application.isPlaying) _app.Play(ShowEndLater()); else ShowEnd();
        }

        IEnumerator ShowEndLater()
        {
            yield return new WaitForSecondsRealtime(EndDelay);
            ShowEnd();
        }

        void ShowEnd() { if (_state.Status == GameStatus.Won) ShowWin(); else ShowLose(); }

        // ---------- won ----------

        void RecordWin()
        {
            _win = new WinPopup.Data { StockLeft = -1, CanDouble = _app.Ads.IsReady };
            if (IsDaily)
            {
                var r = _app.Daily.RecordSolved(_day, _app.Today);
                _win.Stars = 3;
                _win.Coins = r.Coins;
                if (r.Streak > 1) _win.Note = Localization.Many("daily.streak", r.Streak, r.Streak);
                return;
            }
            _app.Attempts.ClearLosses(_levelNumber);
            _win.Stars = _level.Stars(_state);
            if (_level.Stock.Count > 0) { _win.StockLeft = Level.StockLeft(_state); _win.ThreeStars = _level.ThreeStars; }
            var reward = _app.Progress.RecordWin(_levelNumber, _win.Stars);
            _cityCompleted = reward.CityCompleted;
            _win.Coins = reward.Coins - (reward.CityCompleted ? Economy.CityCompleteBonus : 0);   // the page of the city shows its own bonus
            _win.Tag = _level.Tag;
        }

        void ShowWin()
        {
            bool first = !_shown;
            _shown = true;
            OpenPopup(() => { bool animate = first; first = false; return WinPopup.Show(_app, _win, animate, OnDouble, Next); });
        }

        /// <summary>The same coins once more for an ad (GDD 6.1).</summary>
        void OnDouble()
        {
            _app.WatchAd("double", watched =>
            {
                if (!watched) return;
                _app.Progress.AddCoins(_win.Coins);
                _app.Progress.Save.Flush();
                _win.Coins *= 2;
                _win.CanDouble = false;
                _top.Coins.Set(_app.Progress.Coins);
                ShowWin();
            });
        }

        /// <summary>After a win: once the Starter pack, then the next level, or first the page of the city that was just finished.</summary>
        void Next() { if (IsDaily) _app.ShowDaily(); else StarterPopup.ShowOnce(_app, GoOn); }

        void GoOn()
        {
            if (_cityCompleted) _app.ShowCityCompleted(City);
            else if (_levelNumber >= Cities.TotalLevels) _app.ShowMap();
            else _app.ShowGame(_levelNumber + 1);
        }

        // ---------- lost ----------

        void RecordLoss()
        {
            if (!IsDaily) _app.Attempts.RecordLoss(_levelNumber);
            SearchMistake();
        }

        /// <summary>Cards of the offer "+3 cards" that make this position winnable.</summary>
        List<FaceCard> _bonus3;

        void ShowLose()
        {
            bool first = !_shown;
            _shown = true;
            var d = new LosePopup.Data { CardsLeft = _state.Board.Count, Lives = _state.LoseReason == LoseReason.NoLives, MistakeLink = _mistake != null };
            if (!_offerRefused) FillOffer(ref d);
            if (_state.Board.Count <= LosePopup.MaxCards)
            {
                d.Cards = new List<Card>();
                for (int y = 0; y < _state.Board.Rows; y++)
                    for (int x = 0; x < _state.Board.Cols; x++)
                        if (_state.Board.Has(x, y)) d.Cards.Add(_state.Board.Get(x, y));
            }
            string title = d.Gift > 0 && d.CardsLeft <= ContinueRules.AlmostCards ? "lose.almost" : d.Lives ? "lose.lives" : "lose.moves";
            var actions = new LosePopup.Actions
            {
                Ad = () => _app.WatchAd("continue", watched => { if (watched) Continue(); }),
                Pay = () => { if (_app.Progress.TrySpend(ContinueRules.Price(_continues))) Continue(); },
                No = () => { _offerRefused = true; ShowLose(); },
                Again = Again, Map = Leave, Mistake = ShowMistake
            };
            OpenPopup(() =>
            {
                d.Title = Localization.T(title);
                bool animate = first; first = false;
                return LosePopup.Show(_app, d, actions, animate);
            });
        }

        /// <summary>"+3 cards" (or +3 lives when the lives ran out). Nothing is offered if it is used up, cannot be paid,
        /// or the level could not be won with it.</summary>
        void FillOffer(ref LosePopup.Data d)
        {
            if (!ContinueRules.IsAllowed(_continues)) return;
            bool ad = ContinueRules.ByAd(_continues) && _app.Ads.IsReady;
            int price = ContinueRules.Price(_continues);
            if (_app.Progress.Coins < price) price = 0;
            if (!ad && price == 0) return;
            _bonus3 = d.Lives ? null : BonusCards.Find(_state, BonusCards.Continue);
            if (d.Lives ? !BonusCards.LifeHelps(_state) : _bonus3 == null) return;
            d.Gift = d.Lives ? GameState.ContinueLives : BonusCards.Continue;
            d.ByAd = ad;
            d.Price = price;
        }

        void Continue()
        {
            ClosePopup();
            _continues++;
            _finished = false;
            _activeHint = null;
            _mistake = null;
            if (!IsDaily) _app.Attempts.TakeBackLoss(_levelNumber);
            _app.Progress.Save.Flush();
            bool lives = _state.LoseReason == LoseReason.NoLives;
            if (lives) _state.RefillLives(); else _state.AddStock(_bonus3);
            Refresh();
            if (!lives) { _app.Play(Anim.Pop(_tray.Stock, 0.3f, 0.35f)); return; }
            foreach (var heart in _top.Lives) _app.Play(Anim.Pop(heart.transform, 0.3f, 0.35f));
        }

        // ---------- "Show my mistake" ----------

        /// <summary>Looks for the wrong move on another thread, so that the game never stands still. The link comes when there is an answer.</summary>
        void SearchMistake()
        {
            _mistake = null;
            _mistakeSearch = null;
            if (_level.IsTutorial || _state.LoseReason != LoseReason.NoMoves) return;
            if (!Application.isPlaying) { _mistake = MistakeFinder.Find(_state); return; }
            var lost = _state.CloneWithHistory();
            _mistakeSearch = Task.Run(() => MistakeFinder.Find(lost));
            _app.Play(WaitForMistake(_mistakeSearch));
        }

        IEnumerator WaitForMistake(Task<Mistake> search)
        {
            while (!search.IsCompleted) yield return null;
            if (search != _mistakeSearch || !_finished) yield break;   // the player went on in the meantime
            if (search.IsFaulted) { Debug.LogException(search.Exception); yield break; }
            _mistake = search.Result;
            if (_mistake != null && _shown && _popup != null && _popup.Root != null && _popup.Root.name == LosePopup.Name) ShowLose();
        }

        void ShowMistake()
        {
            var m = _mistake;
            ClosePopup();
            _area.gameObject.SetActive(false);
            Action show = () => MistakeReplay.Show(_app, Title, m, _state.Board, () => { Stage.Clear(_app.Stage.Popups); _area.gameObject.SetActive(true); ShowLose(); }, Again);
            show();
            _openPopup = () => { _area.gameObject.SetActive(false); show(); };
        }

        /// <summary>The wrong move that was found, or null (for tests and previews).</summary>
        public Mistake Mistake { get { return _mistake; } }
    }
}

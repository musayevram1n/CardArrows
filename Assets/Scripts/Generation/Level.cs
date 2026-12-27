using System.Collections.Generic;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>One planned move of the ideal solution: take a board card, or draw from the stock.</summary>
    public readonly struct SolutionStep
    {
        public readonly bool IsDraw;
        public readonly int X;
        public readonly int Y;
        SolutionStep(bool draw, int x, int y) { IsDraw = draw; X = x; Y = y; }
        public static SolutionStep Draw() { return new SolutionStep(true, -1, -1); }
        public static SolutionStep Take(int x, int y) { return new SolutionStep(false, x, y); }
    }

    /// <summary>
    /// What never changes between attempts of a level (GDD 3.0): which cells hold cards, and the difficulty badge.
    /// </summary>
    public sealed class LevelForm
    {
        public int Number;
        public int Cols;
        public int Rows;
        /// <summary>Bit y * Cols + x set = the cell holds a card.</summary>
        public ulong Cells;
        public LevelTag Tag;

        public int CardCount { get { return Bits.Count(Cells); } }
    }

    /// <summary>
    /// One deal of a level: ranks, suits, arrows and stock laid on the level's form,
    /// plus the planned solution that proves it is solvable.
    /// </summary>
    public sealed class Level
    {
        /// <summary>Pre-made deals per level; every new attempt uses the next one.</summary>
        public const int DealCount = 8;

        public int Number;
        public LevelTag Tag;
        /// <summary>Seed of this deal; the hidden luck uses it too.</summary>
        public uint Seed;
        public Board Board;
        public FaceCard Top;
        public List<FaceCard> Stock;
        public List<SolutionStep> Solution;
        /// <summary>Stock cards left that give 2 and 3 stars (GDD 2.6).</summary>
        public int TwoStars, ThreeStars;

        public ulong Cells { get { return Board.Mask; } }

        /// <summary>Levels 1-3 teach the rules (GDD 9): mistakes cost no life and no move can lose.</summary>
        public bool IsTutorial { get { return Number >= 1 && Number <= LevelParams.LastTutorialLevel; } }

        /// <summary>
        /// Stars of a finished game (GDD 2.6): 0 if not won, otherwise 1-3 by the stock cards left.
        /// Bonus cards of an offer do not count. A level without a stock always gives 3.
        /// </summary>
        public int Stars(GameState g)
        {
            if (g.Status != GameStatus.Won) return 0;
            if (Stock.Count == 0) return 3;
            int left = StockLeft(g);
            return left >= ThreeStars ? 3 : left >= TwoStars ? 2 : 1;
        }

        /// <summary>Stock cards left that count for the stars.</summary>
        public static int StockLeft(GameState g) { return System.Math.Max(0, g.StockCount - g.BonusCards); }

        /// <summary>Play state with the hidden luck on (GDD 2.9).</summary>
        public GameState CreateState()
        {
            var luck = IsTutorial ? LuckProfile.Tutorial : LuckProfile.For(Seed, Tag);
            return new GameState(Board, Top, Stock, GameState.StartLives, luck, Seed)
            {
                ForgiveMistakes = IsTutorial,
                DrawOnlyWhenStuck = IsTutorial
            };
        }

        /// <summary>What the player gets: the same with closed cards and ice (GDD 4.3). They change no plan and no solution,
        /// so the solver, the bots and the baker use CreateState.</summary>
        public GameState CreateGame()
        {
            var g = CreateState();
            ulong closed, ice;
            SpecialCards.Pick(this, out closed, out ice);
            g.SetSpecials(closed, ice);
            return g;
        }

        /// <summary>Play state with the stock exactly as dealt (for tests and tools).</summary>
        public GameState CreateRawState() { return new GameState(Board, Top, Stock); }
    }
}

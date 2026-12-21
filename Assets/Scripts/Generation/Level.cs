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

    /// <summary>A generated level: start position plus the planned solution that proves it is solvable.</summary>
    public sealed class Level
    {
        public int Number;
        public uint Seed;
        public Board Board;
        public FaceCard Top;
        public List<FaceCard> Stock;
        public List<SolutionStep> Solution;

        /// <summary>Every 5th level is hard (GDD 4.2); it gets the stricter fair-stock rule.</summary>
        public bool IsHard { get { return Number % 5 == 0; } }

        /// <summary>Play state with the fair-stock rule on (GDD 2.2).</summary>
        public GameState CreateState()
        {
            return new GameState(Board, Top, Stock, GameState.StartLives, new FairStock(IsHard, Seed)) { ForgiveBlocked = IsTutorial };
        }

        /// <summary>Levels 1-3 teach the rules (GDD 9): mistakes cost no life there.</summary>
        public bool IsTutorial { get { return Number >= 1 && Number <= 3; } }

        /// <summary>Play state with the stock exactly as generated (for tests and tools).</summary>
        public GameState CreateRawState() { return new GameState(Board, Top, Stock); }
    }
}

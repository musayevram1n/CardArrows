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

        public GameState CreateState() { return new GameState(Board, Top, Stock); }
    }
}

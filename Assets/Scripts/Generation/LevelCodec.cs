using System;
using System.Collections.Generic;
using System.Text;
using CardArrows.Core;

namespace CardArrows.Generation
{
    /// <summary>Converts levels to and from the text form of levels.json (see LevelData). Bad data throws FormatException.</summary>
    public static class LevelCodec
    {
        const string Ranks = "A23456789TJQK";
        const string Suits = "SHDC";     // same order as Card.Suit
        const string Arrows = "URDL";    // same order as Direction
        const string Empty = "--";

        public static LevelData Encode(Level level)
        {
            var b = level.Board;
            var board = new StringBuilder();
            for (int y = 0; y < b.Rows; y++)
            {
                if (y > 0) board.Append('/');
                for (int x = 0; x < b.Cols; x++)
                {
                    if (x > 0) board.Append(' ');
                    if (!b.Has(x, y)) { board.Append(Empty); continue; }
                    var c = b.Get(x, y);
                    board.Append(Face(c.Rank, c.Suit)).Append(Arrows[(int)c.Arrow]);
                }
            }

            var stock = new List<string>();
            foreach (var c in level.Stock) stock.Add(Face(c.Rank, c.Suit));
            var solution = new List<string>();
            foreach (var s in level.Solution) solution.Add(s.IsDraw ? "D" : "" + (char)('0' + s.X) + (char)('0' + s.Y));

            return new LevelData
            {
                number = level.Number,
                seed = level.Seed,
                board = board.ToString(),
                top = Face(level.Top.Rank, level.Top.Suit),
                stock = string.Join(" ", stock),
                solution = string.Join(" ", solution)
            };
        }

        public static Level Decode(LevelData d)
        {
            var rows = (d.board ?? "").Split('/');
            int cols = rows[0].Split(' ').Length;
            var board = new Board(cols, rows.Length);
            for (int y = 0; y < rows.Length; y++)
            {
                var cells = rows[y].Split(' ');
                if (cells.Length != cols) throw Bad(d, "row " + y + " has " + cells.Length + " cells, expected " + cols);
                for (int x = 0; x < cols; x++)
                {
                    string t = cells[x];
                    if (t == Empty) continue;
                    if (t.Length != 3) throw Bad(d, "card '" + t + "'");
                    var f = ParseFace(d, t.Substring(0, 2));
                    board.Set(x, y, new Card(f.Rank, f.Suit, (Direction)IndexIn(d, Arrows, t[2])));
                }
            }

            var stock = new List<FaceCard>();
            foreach (var t in Tokens(d.stock)) stock.Add(ParseFace(d, t));

            var solution = new List<SolutionStep>();
            foreach (var t in Tokens(d.solution))
            {
                if (t == "D") { solution.Add(SolutionStep.Draw()); continue; }
                if (t.Length != 2 || !board.Has(t[0] - '0', t[1] - '0')) throw Bad(d, "solution step '" + t + "'");
                solution.Add(SolutionStep.Take(t[0] - '0', t[1] - '0'));
            }

            return new Level
            {
                Number = d.number, Seed = d.seed, Board = board, Top = ParseFace(d, d.top), Stock = stock, Solution = solution
            };
        }

        static string Face(int rank, int suit) { return "" + Ranks[rank - 1] + Suits[suit]; }

        static FaceCard ParseFace(LevelData d, string t)
        {
            if (t == null || t.Length != 2) throw Bad(d, "card '" + t + "'");
            return new FaceCard(IndexIn(d, Ranks, t[0]) + 1, IndexIn(d, Suits, t[1]));
        }

        static int IndexIn(LevelData d, string set, char c)
        {
            int i = set.IndexOf(c);
            if (i < 0) throw Bad(d, "letter '" + c + "'");
            return i;
        }

        static string[] Tokens(string s)
        {
            return string.IsNullOrEmpty(s) ? new string[0] : s.Split(' ');
        }

        static FormatException Bad(LevelData d, string what)
        {
            return new FormatException("levels.json, level " + d.number + ": bad " + what);
        }
    }
}

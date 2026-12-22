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
        const char Filled = '#', Empty = '.';

        /// <summary>All deals of one level; they must share the form.</summary>
        public static LevelData Encode(IList<Level> deals)
        {
            var first = deals[0];
            var data = new LevelData
            {
                number = first.Number,
                tag = first.Tag.ToString().ToLowerInvariant(),
                form = Form(first.Board),
                deals = new DealData[deals.Count]
            };
            for (int i = 0; i < deals.Count; i++)
            {
                if (deals[i].Number != first.Number || deals[i].Tag != first.Tag || Form(deals[i].Board) != data.form)
                    throw new ArgumentException("Level " + first.Number + ": deal " + (i + 1) + " has another form.");
                data.deals[i] = EncodeDeal(deals[i]);
            }
            return data;
        }

        static string Form(Board b)
        {
            var s = new StringBuilder();
            for (int y = 0; y < b.Rows; y++)
            {
                if (y > 0) s.Append('/');
                for (int x = 0; x < b.Cols; x++) s.Append(b.Has(x, y) ? Filled : Empty);
            }
            return s.ToString();
        }

        static DealData EncodeDeal(Level level)
        {
            var b = level.Board;
            var cards = new List<string>();
            for (int y = 0; y < b.Rows; y++)
                for (int x = 0; x < b.Cols; x++)
                    if (b.Has(x, y)) { var c = b.Get(x, y); cards.Add(Face(c.Rank, c.Suit) + Arrows[(int)c.Arrow]); }
            var stock = new List<string>();
            foreach (var c in level.Stock) stock.Add(Face(c.Rank, c.Suit));
            var solution = new List<string>();
            foreach (var s in level.Solution) solution.Add(s.IsDraw ? "D" : "" + (char)('0' + s.X) + (char)('0' + s.Y));
            return new DealData
            {
                seed = level.Seed,
                cards = string.Join(" ", cards),
                top = Face(level.Top.Rank, level.Top.Suit),
                stock = string.Join(" ", stock),
                solution = string.Join(" ", solution),
                stars2 = level.TwoStars,
                stars3 = level.ThreeStars
            };
        }

        /// <summary>Deal number deal (0-based) of a level.</summary>
        public static Level Decode(LevelData d, int deal)
        {
            if (d.deals == null || deal < 0 || deal >= d.deals.Length) throw Bad(d, "deal number " + (deal + 1));
            var data = d.deals[deal];
            LevelTag tag;
            if (!Enum.TryParse(d.tag, true, out tag)) throw Bad(d, "tag '" + d.tag + "'");

            var rows = (d.form ?? "").Split('/');
            int cols = rows[0].Length;
            var board = new Board(cols, rows.Length);
            var cards = Tokens(data.cards);
            int next = 0;
            for (int y = 0; y < rows.Length; y++)
            {
                if (rows[y].Length != cols) throw Bad(d, "row " + y + " has " + rows[y].Length + " cells, expected " + cols);
                for (int x = 0; x < cols; x++)
                {
                    if (rows[y][x] == Empty) continue;
                    if (rows[y][x] != Filled) throw Bad(d, "form letter '" + rows[y][x] + "'");
                    if (next == cards.Length) throw Bad(d, "number of cards in deal " + (deal + 1));
                    string t = cards[next++];
                    if (t.Length != 3) throw Bad(d, "card '" + t + "'");
                    var f = ParseFace(d, t.Substring(0, 2));
                    board.Set(x, y, new Card(f.Rank, f.Suit, (Direction)IndexIn(d, Arrows, t[2])));
                }
            }
            if (next != cards.Length) throw Bad(d, "number of cards in deal " + (deal + 1));

            var stock = new List<FaceCard>();
            foreach (var t in Tokens(data.stock)) stock.Add(ParseFace(d, t));

            var solution = new List<SolutionStep>();
            foreach (var t in Tokens(data.solution))
            {
                if (t == "D") { solution.Add(SolutionStep.Draw()); continue; }
                if (t.Length != 2 || !board.Has(t[0] - '0', t[1] - '0')) throw Bad(d, "solution step '" + t + "'");
                solution.Add(SolutionStep.Take(t[0] - '0', t[1] - '0'));
            }

            return new Level
            {
                Number = d.number, Tag = tag, Seed = data.seed, Board = board, Top = ParseFace(d, data.top), Stock = stock,
                Solution = solution, TwoStars = data.stars2, ThreeStars = data.stars3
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

using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Pure maths of the game screen (GDD 14): where the table lies, the safe area inside its golden frame, the bottom row
    /// (table card, stock, boosters) and the biggest 5:7 board card that fits above it. Coordinates are canvas units from the
    /// centre of the screen's safe area.
    /// The bottom row depends only on the screen, never on the board: it looks the same on every level.
    /// </summary>
    public struct TableGeometry
    {
        public const float Gap = 12f;
        /// <summary>Between the board and the bottom row.</summary>
        public const float RowGap = Gap * 1.5f;
        public const float Aspect = 5f / 7f;   // width / height
        /// <summary>The biggest board. The bottom row has the card size and width this board would have.</summary>
        public const int MaxCols = 6, MaxRows = 7;
        /// <summary>Places in the bottom row: Hint, table card, Joker, stock, Undo.</summary>
        public const int Slots = 5, TableCardSlot = 1, StockSlot = 3;

        // The frame in the table art, in pixels of the 1449 x 2576 original. Every table_[city] file has the same frame.
        const float ArtW = 1449f, ArtH = 2576f;
        const float SideInset = 90f;                    // the inner line and the side ornaments end at 84
        const float MinTopInset = 96f, MaxTopInset = 130f;   // the top ornaments end at 90
        const float ArcX = 38f, ArcY = 45f, ArcRadius = 97f;   // quarter circles in the corners (radius 92 + a margin)

        public int Cols, Rows;
        public Rect Table;    // the table art
        public Rect Safe;     // inside the frame: all cards and buttons of the table
        public Rect Block;    // the board
        public Vector2 Card;  // a board card
        public Rect Row;      // the bottom row
        public Vector2 RowCard;   // table card and stock; boosters are as wide

        /// <param name="size">Size of the screen's safe area.</param>
        /// <param name="top">Height of the panel above the table.</param>
        public static TableGeometry Fit(Vector2 size, float top, int cols, int rows)
        {
            var g = new TableGeometry { Cols = cols, Rows = rows };
            g.Table = Rect.MinMaxRect(-size.x / 2, -size.y / 2, size.x / 2, size.y / 2 - top);
            // The corner arcs allow either a wider or a higher safe area; take the one with the bigger cards of the biggest board.
            for (float insetY = MinTopInset; insetY <= MaxTopInset; insetY += 2f)
            {
                float down = (insetY - ArcY) / ArcRadius;
                float insetX = Mathf.Max(SideInset, ArcX + ArcRadius * Mathf.Sqrt(Mathf.Max(0f, 1f - down * down)));
                float dx = insetX / ArtW * g.Table.width, dy = insetY / ArtH * g.Table.height;
                var safe = Rect.MinMaxRect(g.Table.xMin + dx, g.Table.yMin + dy, g.Table.xMax - dx, g.Table.yMax - dy);
                var card = FitCard(safe.width, safe.height - (RowGap - Gap), MaxCols, MaxRows + 1);
                if (card.x <= g.RowCard.x) continue;
                g.Safe = safe;
                g.RowCard = card;
            }

            // The biggest board with the bottom row, centred in the safe area, gives the place of the row.
            var c = g.RowCard;
            var biggest = new Vector2(MaxCols * c.x + (MaxCols - 1) * Gap, (MaxRows + 1) * c.y + (MaxRows - 1) * Gap + RowGap);
            var all = new Rect(g.Safe.center - biggest / 2, biggest);
            g.Row = new Rect(all.xMin, all.yMin, all.width, c.y);

            // The board of this level: as big as it can be above the row, centred between the row and the same margin at the top.
            float bottom = g.Row.yMax + RowGap, topEdge = g.Safe.yMax - (all.yMin - g.Safe.yMin);
            g.Card = FitCard(g.Safe.width, topEdge - bottom, cols, rows);
            var board = new Vector2(cols * g.Card.x + (cols - 1) * Gap, rows * g.Card.y + (rows - 1) * Gap);
            g.Block = new Rect(new Vector2(g.Safe.center.x, (bottom + topEdge) / 2) - board / 2, board);
            return g;
        }

        /// <summary>Biggest 5:7 card for a grid in this area.</summary>
        public static Vector2 FitCard(float width, float height, int cols, int rows)
        {
            float w = (width - (cols - 1) * Gap) / cols;
            float h = (height - (rows - 1) * Gap) / rows;
            if (w / h > Aspect) w = h * Aspect; else h = w / Aspect;
            return new Vector2(Mathf.Max(1f, w), Mathf.Max(1f, h));
        }

        /// <summary>Centre of a board cell; row 0 is at the top.</summary>
        public Vector2 Cell(float col, int row)
        {
            return new Vector2(Block.xMin + Card.x / 2 + col * (Card.x + Gap), Block.yMax - Card.y / 2 - row * (Card.y + Gap));
        }

        /// <summary>Margin inside the panel of the bottom row, share of the row's card width.</summary>
        public const float RowPad = 0.08f;

        /// <summary>Centre of a place in the bottom row; the places are spread evenly over the row, inside its panel.</summary>
        public Vector2 BottomCell(int slot)
        {
            float pad = RowCard.x * RowPad;
            return new Vector2(Row.xMin + pad + RowCard.x / 2 + slot * (Row.width - 2 * pad - RowCard.x) / (Slots - 1), Row.center.y);
        }

        /// <summary>The boosters use the places between and beside the cards: first, middle, last.</summary>
        public static int BoosterSlot(int index) { return index * 2; }
    }
}

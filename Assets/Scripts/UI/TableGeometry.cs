using UnityEngine;

namespace CardArrows.UI
{
    /// <summary>
    /// Pure maths of the game screen (GDD 14): where the table lies, the safe area inside its golden frame, and the biggest
    /// 5:7 card with which the board and the bottom row fit in it. Coordinates are canvas units from the centre of the screen's safe area.
    /// </summary>
    public struct TableGeometry
    {
        public const float Gap = 12f;
        /// <summary>Between the board and the bottom row.</summary>
        public const float RowGap = Gap * 1.5f;
        public const float Aspect = 5f / 7f;   // width / height

        // The frame in the table art, in pixels of the 1449 x 2576 original. Every table_[city] file has the same frame.
        const float ArtW = 1449f, ArtH = 2576f;
        const float SideInset = 90f;                    // the inner line and the side ornaments end at 84
        const float MinTopInset = 96f, MaxTopInset = 130f;   // the top ornaments end at 90
        const float ArcX = 38f, ArcY = 45f, ArcRadius = 97f;   // quarter circles in the corners (radius 92 + a margin)

        public int Cols, Rows;
        public Rect Table;    // the table art
        public Rect Safe;     // inside the frame: all cards and buttons of the table
        public Rect Block;    // board + bottom row
        public Vector2 Card;

        /// <param name="size">Size of the screen's safe area.</param>
        /// <param name="top">Height of the panel above the table.</param>
        public static TableGeometry Fit(Vector2 size, float top, int cols, int rows)
        {
            var best = new TableGeometry();
            var table = Rect.MinMaxRect(-size.x / 2, -size.y / 2, size.x / 2, size.y / 2 - top);
            // The corner arcs allow either a wider or a higher safe area; take the one with the bigger cards.
            for (float insetY = MinTopInset; insetY <= MaxTopInset; insetY += 2f)
            {
                float down = (insetY - ArcY) / ArcRadius;
                float insetX = Mathf.Max(SideInset, ArcX + ArcRadius * Mathf.Sqrt(Mathf.Max(0f, 1f - down * down)));
                float dx = insetX / ArtW * table.width, dy = insetY / ArtH * table.height;
                var safe = Rect.MinMaxRect(table.xMin + dx, table.yMin + dy, table.xMax - dx, table.yMax - dy);
                var card = FitCard(safe.width, safe.height - (RowGap - Gap), cols, rows + 1);
                if (card.x <= best.Card.x) continue;
                var block = new Vector2(cols * card.x + (cols - 1) * Gap, (rows + 1) * card.y + (rows - 1) * Gap + RowGap);
                best = new TableGeometry { Cols = cols, Rows = rows, Table = table, Safe = safe, Card = card, Block = new Rect(safe.center - block / 2, block) };
            }
            return best;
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

        /// <summary>Centre of a place in the bottom row, on the same column lines as the board.</summary>
        public Vector2 BottomCell(float col) { return new Vector2(Cell(col, 0).x, Block.yMin + Card.y / 2); }

        /// <summary>The table card lies in the second column from the left, the stock in the second from the right.</summary>
        public static int TableCardColumn(int cols) { return cols > 3 ? 1 : 0; }
        public static int StockColumn(int cols) { return cols - 1 - TableCardColumn(cols); }
        /// <summary>The boosters use the free places of the bottom row: first column, middle, last column.</summary>
        public static float BoosterColumn(int cols, int index) { return index * (cols - 1) / 2f; }
    }
}

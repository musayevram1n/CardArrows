namespace CardArrows.Core
{
    public enum Direction { Up = 0, Right = 1, Down = 2, Left = 3 }

    public static class DirectionExt
    {
        public static int Dx(this Direction d) { return d == Direction.Right ? 1 : d == Direction.Left ? -1 : 0; }
        public static int Dy(this Direction d) { return d == Direction.Down ? 1 : d == Direction.Up ? -1 : 0; }
    }
}

namespace BreakoutProj
{
    public class Block(
        double x,
        double y,
        string blockColour,
        Func<Rect> getBallHitBox,
        byte onRow,
        byte onCol)
    {
        private double X { get; } = x;
        public double Y { get; } = y;
        private static byte Width => 36;
        private static byte Height => 16;
        public readonly byte Row = onRow, Col = onCol;
        private static readonly Random Rand = new();

        public Image Visual { get; private set; } = new()
        {
            Source = blockColour,
            WidthRequest = Width,
            HeightRequest = Height,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true
        };

        public Image Overlay { get; private set; } = new()
        {
            WidthRequest = Width,
            HeightRequest = Height,
            Aspect = Aspect.Fill,
            ZIndex = 4,
            InputTransparent = true
        };

        // Bounds is needed for adding to AbsoluteLayout, even though this doesn't move
        public Rect Bounds => new(X, Y, Width, Height);
        private Rect BlockHitBox => new(X, Y, Width, Height);

        public int BlockType = Rand.Next(0, 9); // 0 -> 5 = normal, 6 = explosive (kinda), 7 -> 8 = Strong

        public bool IsColliding()
        {
            return BlockHitBox.IntersectsWith(getBallHitBox());
        }

        public void RandomizeBlockType()
        {
            BlockType = Rand.Next(0, 9);
        }
    }
}
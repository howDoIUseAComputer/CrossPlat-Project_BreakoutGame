namespace BreakoutProj
{
    public class Paddle(double x, double y)
    {
        private double X { get; set; } = x;
        private double Y { get; } = y;
        private static double Width => 160;
        private static double Height => 56;
        public Image Visual { get; private set; } = new()
        {
            Source = "bat_hitter.png",
            WidthRequest = Width,
            HeightRequest = Height,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true
        };

        private double _startX = x;

        // The area the paddle can move to on the board.
        public Rect Bounds => new (X, Y, Width, Height);

        private Rect PaddleHitBox => new (X, Y, Width, Height/2);

        // Makes the paddle move, called when pointer moved
        public void Slide(double x)
        {
            X = x;
        }

        public Rect GetPaddleHitBox()
        {
            return PaddleHitBox;
        }
    }
}

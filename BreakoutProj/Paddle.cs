namespace BreakoutProj
{
    public class Paddle(double x, double y)
    {
        private double X { get; set; } = x + Width / 2;
        private double Y { get; set; } = y;
        private static double Width => 160;
        private static double Height => 24;

        public Image Visual { get; private set; } = new()
        {
            Source = "paddle.png",
            WidthRequest = Width,
            HeightRequest = Height,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true,
            IsVisible = false
        };

        private readonly double _startX = x;
        private readonly double _startY = y;

        public void RestartPaddlePos()
        {
            X = _startX;
            Y = _startY;
        }

        // The area the paddle can move to on the board.
        public Rect Bounds => new(X, Y, Width, Height);

        private Rect PaddleHitBoxLeft => new(X, Y, Width / 4, Height / 2);
        private Rect PaddleHitBoxMiddle => new(X + Width / 4, Y, Width / 2, Height / 2);
        private Rect PaddleHitBoxRight => new(X + (Width * 3) / 4, Y, Width / 4, Height / 2);

        // Makes the paddle move, called when pointer moved
        public void Slide(double x)
        {
            X = x;
        }

        public Rect GetPaddleHitBoxLeft()
        {
            return PaddleHitBoxLeft;
        }

        public Rect GetPaddleHitBoxMiddle()
        {
            return PaddleHitBoxMiddle;
        }

        public Rect GetPaddleHitBoxRight()
        {
            return PaddleHitBoxRight;
        }
    }
}
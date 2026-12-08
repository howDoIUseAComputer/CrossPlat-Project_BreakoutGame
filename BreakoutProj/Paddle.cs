namespace BreakoutProj
{
    public class Paddle(double x, double y)
    {
        private double X { get; set; } = x;
        private double Y { get; } = y;
        private static double Width => 150;
        private static double Height => 55;
        public Image Visual { get; private set; } = new()
        {
            Source = "paddle.svg",
            WidthRequest = Width,
            HeightRequest = Height,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true
        };

        private double _startX = x;

        // The area the paddle can move to on the board.
        public Rect Bounds => new (X, Y, Width, Height);

        public Rect HitBox => new (X + 10, Y + 10, Width - 20, Height - 20);

        // Makes the paddle move, called when pointer moved
        public void Slide(double x)
        {
            X = x;
        }

    }
}

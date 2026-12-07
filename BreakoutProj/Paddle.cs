namespace BreakoutProj
{
    public class Paddle
    {
        public double X { get; private set; }
        public double Y { get; private set; }
        private double Width = 150;
        private double Height = 55;
        public Image Visual { get; private set; }

        private double _startX;

        // Setup paddle (Reminder: Do not change Y)
        public Paddle(double x, double y)
        {
            X = x;
            Y = y;
            _startX = x;

            Visual = new Image
            {
                Source = "paddle.svg",
                WidthRequest = Width,
                HeightRequest = Height,
                Aspect = Aspect.Fill,
                ZIndex = 3,
                InputTransparent = true
            };
        }

        // The area the paddle can move to on the board.
        public Rect Bounds
        {
            get { return new Rect(X, Y, Width, Height); }
        }

        public Rect HitBox
        {
            get { return new Rect(X + 10, Y + 10, Width - 20, Height - 20); }
        }

        // Makes the paddle move, called when pointer moved
        public void Slide(double x)
        {
            X = x;
        }

    }
}

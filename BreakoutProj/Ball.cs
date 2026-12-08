namespace BreakoutProj
{
    public class Ball(double x, double y)
    {
        private double X { get; set; } = x;
        private double Y { get; set;  } = y;
        private double VelocityX { get; set; } = 1;
        private double VelocityY { get; set; } = 1;
        private static double Width => 25;
        private static double Height => 25;
        private const double GameBorderY = 800;
        public Image Visual { get; private set; } = new()
        {
            Source = "ball.png",
            WidthRequest = Width,
            HeightRequest = Height,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true
        };

        public double _startX = x;
        public double _startY = y;

        // The area the ball can move to on the board.
        public Rect Bounds => new (X, Y, Width, Height);

        public Rect HitBox => new (X + 10, Y + 10, Width - 20, Height - 20);

        // Makes the ball move, called every frame
        public void Slide()
        {
            if (VelocityX >= 0)
                X += VelocityX;
            else
                X -= VelocityX;

            if (VelocityY >= 0)
                Y += VelocityY;
            else
                Y -= VelocityY;
            
        }

        // public void Bounce()
        // {
        //     if (X >= width)
        //     {
        //         VelocityX *= -1;
        //     }
        //
        //     if (Y >= height)
        //     {
        //         VelocityY *= -1;
        //     }
        // }
    }
}
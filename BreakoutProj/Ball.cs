namespace BreakoutProj
{
    public class Ball(double ballX, double ballY, double ballBoundsWidth, double  ballBoundsHeight)
    {
        private double BallX { get; set; } = ballX;
        private double BallY { get; set; } = ballY;
        private double VelocityX { get; set; } = 1;
        private double VelocityY { get; set; } = 1;
        private static double BallWidth => 25;
        private static double BallHeight => 25;
        public Image BallVisual { get; private set; } = new()
        {
            Source = "ball.png",
            WidthRequest = BallWidth,
            HeightRequest = BallHeight,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true
        };

        // public double _startX = x;
        // public double _startY = y;

        // The area the ball can move to on the board.
        public Rect BallBounds => new (BallX, BallY, ballBoundsWidth, ballBoundsHeight);

        public Rect BallHitBox => new (BallX + 10, BallY + 10, BallWidth - 20, BallHeight - 20);

        // Makes the ball move, called every frame
        public void Slide()
        {
            BallX += VelocityX;
            BallY += VelocityY;
        }

        public void Bounce()
        {
            // TODO: Add code to facilitate the ball bouncing at each edge of the screen
            if (BallX <= 0)
            {
                VelocityX = Math.Abs(VelocityX);
            }
            if (BallX >= ballBoundsWidth)
            {
                VelocityX = -Math.Abs(VelocityX);
            }

            if (BallY <= 0)
            {
                VelocityY = Math.Abs(VelocityY);
            }
            if (BallY >= ballBoundsHeight)
            {
                VelocityY = -Math.Abs(VelocityY);
            }
        }

        // Debug methods
        public double GetXPos()
        {
            return BallX;
        }

        public double GetYPos()
        {
            return BallY;
        }

        public double GetXVel()
        {
            return VelocityX;
        }

        public double GetYVel()
        {
            return VelocityY;
        }
    }
}
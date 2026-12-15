namespace BreakoutProj
{
    public class Ball(double ballX,
        double ballY,
        double gameAreaWidth,
        double gameAreaHeight,
        Func<Rect> GetPaddleHitBox)
    {
        private double BallX { get; set; } = ballX;
        private double BallY { get; set; } = ballY;
        private double VelocityX { get; set; } = 1;
        private double VelocityY { get; set; } = 2;
        private static double BallWidth => 32;
        private static double BallHeight => 32;
        public Image BallVisual { get; private set; } = new()
        {
            Source = "test_ball.png",
            WidthRequest = BallWidth,
            HeightRequest = BallHeight,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true
        };

        // public double _startX = x;
        // public double _startY = y;

        // The area the ball can move to on the board.
        public Rect BallBounds => new (BallX, BallY, gameAreaWidth, gameAreaHeight);

        private Rect BallHitBox => new (BallX, BallY, BallWidth, BallHeight);

        // Makes the ball move, called every frame
        public void Slide()
        {
            BallX += VelocityX;
            BallY += VelocityY;
        }

        public void Bounce()
        {
            // Left -> Right
            if (BallX <= -(gameAreaWidth/2-BallWidth/2))
                VelocityX = Math.Abs(VelocityX);
            // Right -> Left
            if (BallX >= gameAreaWidth/2-BallWidth/2)
                VelocityX = -Math.Abs(VelocityX);

            // Up -> Down
            if (BallY <= -(gameAreaHeight/2-BallHeight/2))
                VelocityY = Math.Abs(VelocityY);
            // Down -> Up (Reset Ball)
            if (BallY >= gameAreaHeight/2-BallHeight/2)
                BallY = -(gameAreaHeight / 2);
            
            // Collision with Paddle (applies from here on, hence inverted if statement with return)
            if (BallHitBox.IntersectsWith(GetPaddleHitBox()))
            {
                if (VelocityX > 0)
                    VelocityX = -Math.Abs(VelocityX);
                else
                    VelocityX = Math.Abs(VelocityX);
            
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

        // Used for debugging purposes
        public Rect GetBallHitBox()
        {
            return BallHitBox;
        }
    }
}
namespace BreakoutProj
{
    public class Ball(
        double ballX,
        double ballY,
        double gameAreaWidth,
        double gameAreaHeight,
        Func<Rect> getPaddleHitBoxLeft,
        Func<Rect> getPaddleHitBoxMiddle,
        Func<Rect> getPaddleHitBoxRight,
        Action ballMiss,
        Action playPaddleBonk,
        string? ballColour)
    {
        private double BallX { get; set; } = ballX + BallWidth / 2;
        private double BallY { get; set; } = ballY;
        private double VelocityX { get; set; } = 1;
        private double VelocityY { get; set; } = 5;
        private static double BallWidth => 16;
        private static double BallHeight => 16;

        public Image BallVisual { get; } = new()
        {
            Source = ballColour ?? "ball_r.png",
            WidthRequest = BallWidth,
            HeightRequest = BallHeight,
            Aspect = Aspect.Fill,
            ZIndex = 3,
            InputTransparent = true,
            IsVisible = false
        };

        public Image BallShadingVisual { get; private set; } = new()
        {
            Source = "shading.png",
            WidthRequest = BallWidth,
            HeightRequest = BallHeight,
            Aspect = Aspect.Fill,
            ZIndex = 4,
            InputTransparent = true,
            IsVisible = false
        };

        private readonly double _startY = ballY;

        public void RestartBallPos()
        {
            BallX = ballX;
            BallY = _startY;
        }

        // The area the ball can move to on the board.
        public Rect BallBounds => new(BallX, BallY, BallWidth, BallHeight);

        private Rect BallHitBox => new(BallX, BallY, BallWidth, BallHeight);

        // Makes the ball move, called every frame
        // Update: Also makes the ball rotate
        public void Slide()
        {
            BallX += VelocityX;
            BallY += VelocityY;

            if(VelocityX < 0)
                BallVisual.Rotation += Math.Round((VelocityX + VelocityY) / 2);
            else
                BallVisual.Rotation -= Math.Round((VelocityX + VelocityY) / 2);
        }

        public void Bounce()
        {
            // Left -> Right
            if (BallX <= 0)
                VelocityX = Math.Abs(VelocityX);
            // Right -> Left
            if (BallX >= gameAreaWidth - BallWidth)
                VelocityX = -Math.Abs(VelocityX);

            // Up -> Down
            if (BallY <= 0)
                VelocityY = Math.Abs(VelocityY);
            // Down -> Up (Reset Ball)
            if (BallY >= gameAreaHeight)
            {
                BallY = 72;
                ballMiss();
            }

            // Collision with Paddle
            if (BallHitBox.IntersectsWith(getPaddleHitBoxLeft()))
            {
                // If the ball is moving above a velocity of 1, just change direction, otherwise, also add 1 to velocity
                VelocityX = Math.Abs(VelocityX) >= 1 ? -Math.Abs(VelocityX) : -(Math.Abs(VelocityX) + 1);

                VelocityY = -Math.Abs(VelocityY);

                playPaddleBonk();
            }

            if (BallHitBox.IntersectsWith(getPaddleHitBoxMiddle()))
            {
                VelocityX = VelocityX > 0 ? Math.Abs(VelocityX) - 1 : -(Math.Abs(VelocityX) - 1);

                VelocityY = -Math.Abs(VelocityY);

                playPaddleBonk();
            }

            if (BallHitBox.IntersectsWith(getPaddleHitBoxRight()))
            {
                // If the ball is moving above a velocity of 1, just change direction, otherwise, also add 1 to velocity
                VelocityX = Math.Abs(VelocityX) >= 1 ? Math.Abs(VelocityX) : Math.Abs(VelocityX) + 1;

                VelocityY = -Math.Abs(VelocityY);

                playPaddleBonk();
            }
        }

        public void BounceNow(bool isBelowBlock)
        {
            if (isBelowBlock)
            {
                if (VelocityX > 0)
                    VelocityX = Math.Abs(VelocityX);
                else
                    VelocityX = -Math.Abs(VelocityX);
                
                VelocityY = Math.Abs(VelocityY);
            }
            else
            {
                if (VelocityX > 0)
                    VelocityX = -Math.Abs(VelocityX);
                else
                    VelocityX = Math.Abs(VelocityX);
                
                VelocityY = -Math.Abs(VelocityY);
            }
        }

        public Rect GetBallHitBox()
        {
            return BallHitBox;
        }

        public void GoFaster()
        {
            if (VelocityY is < 20 and > -20)
            {
                if (VelocityY > 0)
                    VelocityY++;
                else
                    VelocityY--;
            }
        }

        public void GoFasterHarder()
        {
            if (VelocityX is < 20 and > -20)
            {
                if (VelocityX > 0)
                    VelocityX++;
                else
                    VelocityX--;
            }

            if (VelocityY is < 20 and > -20)
            {
                if (VelocityY > 0)
                    VelocityY++;
                else
                    VelocityY--;
            }
        }

        public void SlowDown(bool isHalfway)
        {
            if (!isHalfway)
            {
                VelocityX = 1;
                VelocityY = 5;
            }
            else
            {
                VelocityX = 5;
                VelocityY = 10;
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
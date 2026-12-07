using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace BreakoutProj
{
    public class Paddle
    {
        public double X { get; private set; }
        public double Y { get; private set; }
        public double Width { get; private set; } = 150;
        public double Height { get; private set; } = 55;
        public Image Visual { get; private set; }

        private double startX;

        // Setup paddle (should not allow Y to change)
        public Paddle(double x, double y)
        {
            X = x;
            Y = y;
            startX = x;

            Visual = new Image
            {
                Source = "ball_hitter.png",
                WidthRequest = Width,
                HeightRequest = Height,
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
        public void Slide()
        {

        }

    }
}

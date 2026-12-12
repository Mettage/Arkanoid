
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using System.Windows.Media;

namespace Arkanoid.Models
{
    public class Paddle
    {
        public Rectangle Shape { get; private set; }

        public double X
        {
            get => Canvas.GetLeft(Shape);
            set => Canvas.SetLeft(Shape, value);
        }

        public double Y
        {
            get => Canvas.GetTop(Shape);
            set => Canvas.SetTop(Shape, value);
        }

        public double Width => Shape.Width;
        public double Height => Shape.Height;

        public Rect Bounds => new Rect(X, Y, Width, Height);

        public Paddle(double x, double y)
        {
            Shape = new Rectangle
            {
                Width = 95,
                Height = 13,
                Fill = Brushes.DeepSkyBlue,
                RadiusX = 6,
                RadiusY = 6
            };

            X = x;
            Y = y;
        }

        public void Move(double direction, double canvasWidth)
        {
            X += direction * 20;

            X = Math.Max(0, X);
            X = Math.Min(X, canvasWidth - Width);
        }
    }
}


using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;

namespace Arkanoid.Models
{
    public class Ball
    {
        public Ellipse Shape { get; private set; }

        public double SpeedX { get; set; }
        public double SpeedY { get; set; }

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

        public Ball(double x, double y)
        {
            Shape = new Ellipse
            {
                Width = 16,
                Height = 16,
                Fill = System.Windows.Media.Brushes.DeepSkyBlue
            };

            X = x;
            Y = y;

            SpeedX = 3;
            SpeedY = -4;
        }

        public void Move()
        {
            X += SpeedX;
            Y += SpeedY;
        }

        public void Reset(double x, double y)
        {
            X = x;
            Y = y;

            SpeedX = 3;
            SpeedY = -4;
        }
    }
}

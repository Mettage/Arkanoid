
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Arkanoid.Models
{
    public class Brick
    {
        public Rectangle Shape { get; private set; }

        public int Points { get; private set; }

        public Rect Bounds
        {
            get
            {
                return new Rect(
                    Canvas.GetLeft(Shape),
                    Canvas.GetTop(Shape),
                    Shape.Width,
                    Shape.Height
                );
            }
        }

        public Brick(double x, double y, int points, Brush color)
        {
            Points = points;

            Shape = new Rectangle
            {
                Width = 90,
                Height = 25,
                Fill = color,
                RadiusX = 4,
                RadiusY = 4
            };

            Canvas.SetLeft(Shape, x);
            Canvas.SetTop(Shape, y);
        }
    }
}

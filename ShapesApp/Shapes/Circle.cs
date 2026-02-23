using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace ShapesApp.Shapes
{
    public class Circle : IShape
    {
        private Brush _color;

        public Circle(Brush color)
        {
            _color = color;
        }

        public void Draw(Canvas canvas)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = 80,
                Height = 80,
                Fill = _color
            };

            Canvas.SetLeft(ellipse, 50);
            Canvas.SetTop(ellipse, 50);

            canvas.Children.Add(ellipse);
        }
    }
}

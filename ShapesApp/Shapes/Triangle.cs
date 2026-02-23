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
    public class Triangle : IShape
    {
        private Brush _color;

        public Triangle(Brush color)
        {
            _color = color;
        }

        public void Draw(Canvas canvas)
        {
            Polygon triangle = new Polygon
            {
                Fill = _color,
                Points = new PointCollection
                {
                    new System.Windows.Point(0, 80),
                    new System.Windows.Point(40, 0),
                    new System.Windows.Point(80, 80)
                }
            };

            Canvas.SetLeft(triangle, 290);
            Canvas.SetTop(triangle, 50);

            canvas.Children.Add(triangle);
        }
    }
}

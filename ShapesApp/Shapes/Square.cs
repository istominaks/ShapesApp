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
    public class Square : IShape
    {
        private Brush _color;

        public Square(Brush color)
        {
            _color = color;
        }

        public void Draw(Canvas canvas)
        {
            Rectangle rectangle = new Rectangle
            {
                Width = 80,
                Height = 80,
                Fill = _color
            };

            Canvas.SetLeft(rectangle, 170);
            Canvas.SetTop(rectangle, 50);

            canvas.Children.Add(rectangle);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using ShapesApp.Shapes;

namespace ShapesApp.AbstractFactory
{
    public class BlueFactory : IShapeFactory
    {
        public IShape CreateCircle()
        {
            return new Circle(Brushes.Blue);
        }

        public IShape CreateSquare()
        {
            return new Square(Brushes.Blue);
        }

        public IShape CreateTriangle()
        {
            return new Triangle(Brushes.Blue);
        }
    }
}

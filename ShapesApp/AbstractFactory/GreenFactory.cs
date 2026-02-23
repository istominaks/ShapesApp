using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using ShapesApp.Shapes;

namespace ShapesApp.AbstractFactory
{
    public class GreenFactory : IShapeFactory
    {
        public IShape CreateCircle()
        {
            return new Circle(Brushes.Green);
        }

        public IShape CreateSquare()
        {
            return new Square(Brushes.Green);
        }

        public IShape CreateTriangle()
        {
            return new Triangle(Brushes.Green);
        }
    }
}
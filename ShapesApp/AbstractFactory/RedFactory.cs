using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using ShapesApp.Shapes;

namespace ShapesApp.AbstractFactory
{
    public class RedFactory : IShapeFactory
    {
        public IShape CreateCircle()
        {
            return new Circle(Brushes.Red);
        }

        public IShape CreateSquare()
        {
            return new Square(Brushes.Red);
        }

        public IShape CreateTriangle()
        {
            return new Triangle(Brushes.Red);
        }
    }
}
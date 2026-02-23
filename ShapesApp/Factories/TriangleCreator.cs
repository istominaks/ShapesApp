using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using ShapesApp.Shapes;

namespace ShapesApp.Factories
{
    public class TriangleCreator : ShapeCreator
    {
        public override IShape CreateShape(Brush color)
        {
            return new Triangle(color);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using ShapesApp.Shapes;

namespace ShapesApp.Factories
{
    public class SquareCreator : ShapeCreator
    {
        public override IShape CreateShape(Brush color)
        {
            return new Square(color);
        }
    }
}

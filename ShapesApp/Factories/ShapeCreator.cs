using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using ShapesApp.Shapes;

namespace ShapesApp.Factories
{
    public abstract class ShapeCreator
    {
        public abstract IShape CreateShape(Brush color);
    }
}

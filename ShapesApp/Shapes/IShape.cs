using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ShapesApp.Shapes
{
    public interface IShape
    {
        void Draw(Canvas canvas);
    }
}

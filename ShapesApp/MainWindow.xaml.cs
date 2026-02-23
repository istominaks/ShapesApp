using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ShapesApp.Factories;
using ShapesApp.Shapes;

namespace ShapesApp
{
    public partial class MainWindow : Window
    {
        private ShapeCreator _circleCreator = new CircleCreator();
        private ShapeCreator _squareCreator = new SquareCreator();
        private ShapeCreator _triangleCreator = new TriangleCreator();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem == null) return;

            MainCanvas.Children.Clear();

            string selectedColor = ((ComboBoxItem)ColorComboBox.SelectedItem).Content.ToString();
            Brush brush = Brushes.Red;

            if (selectedColor == "Blue") brush = Brushes.Blue;
            if (selectedColor == "Green") brush = Brushes.Green;

            IShape circle = _circleCreator.CreateShape(brush);
            IShape square = _squareCreator.CreateShape(brush);
            IShape triangle = _triangleCreator.CreateShape(brush);

            circle.Draw(MainCanvas);
            square.Draw(MainCanvas);
            triangle.Draw(MainCanvas);
        }
    }
}
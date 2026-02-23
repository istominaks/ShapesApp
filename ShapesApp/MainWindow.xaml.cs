using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using ShapesApp.AbstractFactory;
using ShapesApp.Shapes;

namespace ShapesApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void ColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ColorComboBox.SelectedItem == null) return;

            MainCanvas.Children.Clear();

            string selectedColor = ((ComboBoxItem)ColorComboBox.SelectedItem).Content.ToString();

            IShapeFactory factory = null;

            if (selectedColor == "Red")
                factory = new RedFactory();
            else if (selectedColor == "Blue")
                factory = new BlueFactory();
            else if (selectedColor == "Green")
                factory = new GreenFactory();

            if (factory == null) return;

            IShape circle = factory.CreateCircle();
            IShape square = factory.CreateSquare();
            IShape triangle = factory.CreateTriangle();

            circle.Draw(MainCanvas);
            square.Draw(MainCanvas);
            triangle.Draw(MainCanvas);
        }
    }
}
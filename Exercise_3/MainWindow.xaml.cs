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

namespace Exercise_3
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EngineBox_Checked(object sender, RoutedEventArgs e)
        {
            EngineBox.Content = "Engine On";

            Audio.IsEnabled = true;
            Wipers.IsEnabled = true;
            AC.IsEnabled = true;

            Audio.IsChecked = true;
            Wipers.IsChecked = true;
            AC.IsChecked = true;
        }

        private void EngineBox_Indeterminate(object sender, RoutedEventArgs e)
        {
            EngineBox.Content = "Ignition";

            Audio.IsEnabled = true;
            Wipers.IsEnabled = true;
            AC.IsEnabled = false;

            Audio.IsChecked = true;
            Wipers.IsChecked = true;
            AC.IsChecked = false;
        }

        private void EngineBox_Unchecked(object sender, RoutedEventArgs e)
        {
            EngineBox.Content = "Engine Off";

            Audio.IsEnabled = false;
            Wipers.IsEnabled = false;
            AC.IsEnabled = false;

            Audio.IsChecked = false;
            Wipers.IsChecked = false;
            AC.IsChecked = false;
        }
    }
}
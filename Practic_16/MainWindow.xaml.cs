using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Practic_16
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private bool _isExpanded = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ToggleButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isExpanded)
            {
                LeftPanel.Width = 48;
                ColorPanel.Visibility = Visibility.Collapsed;
                StatusText.Text = "Панель компактная";
            }
            else
            {
                LeftPanel.Width = 200;
                ColorPanel.Visibility = Visibility.Visible;
                StatusText.Text = "Панель открыта";
            }

            _isExpanded = !_isExpanded;
        }
    }
}
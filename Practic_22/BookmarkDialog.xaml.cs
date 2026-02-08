using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Practic_22
{
    /// <summary>
    /// Логика взаимодействия для BookmarkDialog.xaml
    /// </summary>
    public partial class BookmarkDialog : Window
    {
        public string BookmarkTitle { get; private set; }

        public BookmarkDialog(string url, string suggestedTitle)
        {
            InitializeComponent();
            UrlTextBlock.Text = url;
            TitleTextBox.Text = suggestedTitle;
            TitleTextBox.SelectAll();
        }

        private void TitleTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            OkButton.IsEnabled = !string.IsNullOrWhiteSpace(TitleTextBox.Text);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            BookmarkTitle = TitleTextBox.Text.Trim();
            DialogResult = true;
        }
    }
}

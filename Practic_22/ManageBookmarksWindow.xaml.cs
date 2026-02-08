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
    /// Логика взаимодействия для ManageBookmarksWindow.xaml
    /// </summary>
    public partial class ManageBookmarksWindow : Window
    {
        public List<Bookmark> Bookmarks { get; private set; }

        public ManageBookmarksWindow(List<Bookmark> bookmarks)
        {
            InitializeComponent();
            Bookmarks = new List<Bookmark>(bookmarks);
            BookmarksListView.ItemsSource = Bookmarks;
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedBookmark = BookmarksListView.SelectedItem as Bookmark;
            if (selectedBookmark != null)
            {
                var result = MessageBox.Show($"Удалить закладку '{selectedBookmark.Title}'?",
                    "Удаление закладки", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    Bookmarks.Remove(selectedBookmark);
                    BookmarksListView.Items.Refresh();
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }
    }
}

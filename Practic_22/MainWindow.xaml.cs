using System.IO;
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
using System.Xml.Serialization;

namespace Practic_22
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Stack<string> backStack = new Stack<string>();

        private Stack<string> forwardStack = new Stack<string>();

        private string currentUrl;

        private List<Bookmark> bookmarks = new List<Bookmark>();

        private const string BOOKMARKS_FILE = "bookmarks.xml";

        private bool isNavigating = false;

        public MainWindow()
        {
            InitializeComponent();

            AddressTextBox.Text = "https://www.google.com";
            currentUrl = "https://www.google.com";

            LoadBookmarks();

            BrowserWebView.Navigating += BrowserWebView_Navigating;
        }
        private void LoadBookmarks()
        {
            try
            {
                if (File.Exists(BOOKMARKS_FILE))
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(List<Bookmark>));
                    using (FileStream fs = new FileStream(BOOKMARKS_FILE, FileMode.Open))
                    {
                        bookmarks = (List<Bookmark>)serializer.Deserialize(fs);
                    }
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка загрузки закладок: {ex.Message}";
                bookmarks = new List<Bookmark>();
            }
        }
        private void SaveBookmarks()
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<Bookmark>));
                using (FileStream fs = new FileStream(BOOKMARKS_FILE, FileMode.Create))
                {
                    serializer.Serialize(fs, bookmarks);
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка сохранения закладок: {ex.Message}";
            }
        }
        private void UpdateBookmarksMenu()
        {
            BookmarksContextMenu.Items.Clear();

            if (bookmarks.Count == 0)
            {
                var noBookmarksItem = new MenuItem
                {
                    Header = "Нет закладок",
                    IsEnabled = false
                };
                BookmarksContextMenu.Items.Add(noBookmarksItem);
            }
            else
            {
                foreach (var bookmark in bookmarks)
                {
                    var menuItem = new MenuItem
                    {
                        Header = bookmark.Title,
                        Tag = bookmark.Url
                    };
                    menuItem.Click += BookmarkMenuItem_Click;

                    var deleteMenuItem = new MenuItem
                    {
                        Header = "Удалить",
                        Tag = bookmark.Url
                    };
                    deleteMenuItem.Click += DeleteBookmarkMenuItem_Click;

                    menuItem.Items.Add(deleteMenuItem);
                    BookmarksContextMenu.Items.Add(menuItem);
                }
            }
            BookmarksContextMenu.Items.Add(new Separator());

            var manageItem = new MenuItem
            {
                Header = "Управление закладками..."
            };
            manageItem.Click += ManageBookmarks_Click;
            BookmarksContextMenu.Items.Add(manageItem);
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (backStack.Count > 0)
            {
                forwardStack.Push(currentUrl);
                string url = backStack.Pop();
                NavigateToUrl(url);
            }
        }
        private void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            if (forwardStack.Count > 0)
            {
                backStack.Push(currentUrl);
                string url = forwardStack.Pop();
                NavigateToUrl(url);
            }
        }
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(currentUrl))
            {
                BrowserWebView.Refresh();
                StatusTextBlock.Text = "Обновление...";
                LoadingProgressBar.Visibility = Visibility.Visible;
            }
        }
        private void GoButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToAddress();
        }
        private void AddressTextBox_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                NavigateToAddress();
            }
        }
        private void NavigateToAddress()
        {
            string address = AddressTextBox.Text.Trim();

            if (!string.IsNullOrEmpty(address))
            {
                if (!address.StartsWith("http://") && !address.StartsWith("https://"))
                {
                    address = "https://" + address;
                }

                NavigateToUrl(address);
            }
        }
        private void NavigateToUrl(string url)
        {
            try
            {
                isNavigating = true;

                if (!string.IsNullOrEmpty(currentUrl) && currentUrl != url)
                {
                    backStack.Push(currentUrl);
                }

                currentUrl = url;
                AddressTextBox.Text = url;

                Uri uri = new Uri(url);
                BrowserWebView.Navigate(uri);

                BackButton.IsEnabled = backStack.Count > 0;
                ForwardButton.IsEnabled = forwardStack.Count > 0;

                StatusTextBlock.Text = $"Переход: {url}";
                LoadingProgressBar.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка: {ex.Message}";
                LoadingProgressBar.Visibility = Visibility.Collapsed;

                MessageBox.Show($"Не удалось перейти по адресу: {url}\n\nОшибка: {ex.Message}",
                    "Ошибка навигации", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                isNavigating = false;
            }
        }
        private void BrowserWebView_Navigating(object sender, System.Windows.Navigation.NavigatingCancelEventArgs e)
        {
            if (!isNavigating && !string.IsNullOrEmpty(currentUrl))
            {
                backStack.Push(currentUrl);
            }

            LoadingProgressBar.Visibility = Visibility.Visible;
            StatusTextBlock.Text = "Загрузка...";
        }
        private void BrowserWebView_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            currentUrl = e.Uri?.ToString() ?? currentUrl;
            AddressTextBox.Text = currentUrl;

            BackButton.IsEnabled = backStack.Count > 0;
            ForwardButton.IsEnabled = forwardStack.Count > 0;
        }
        private void BrowserWebView_LoadCompleted(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {
            LoadingProgressBar.Visibility = Visibility.Collapsed;

            dynamic document = BrowserWebView.Document;
            if (document != null && document.title != null)
            {
                string title = document.title;
                if (!string.IsNullOrEmpty(title))
                {
                    this.Title = $"Simple Browser - {title}";
                }
            }

            StatusTextBlock.Text = "Готово";
        }

        private void AddBookmarkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentUrl))
                return;

            try
            {
                if (bookmarks.Any(b => b.Url == currentUrl))
                {
                    MessageBox.Show("Эта страница уже добавлена в закладки!", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                string suggestedTitle = "Новая закладка";
                try
                {
                    dynamic document = BrowserWebView.Document;
                    if (document != null && document.title != null)
                    {
                        suggestedTitle = document.title;
                    }
                }
                catch { }

                var inputDialog = new BookmarkDialog(currentUrl, suggestedTitle);
                if (inputDialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(inputDialog.BookmarkTitle))
                {
                    var bookmark = new Bookmark
                    {
                        Title = inputDialog.BookmarkTitle.Trim(),
                        Url = currentUrl,
                        DateAdded = DateTime.Now
                    };

                    bookmarks.Add(bookmark);
                    SaveBookmarks();

                    StatusTextBlock.Text = $"Добавлено в закладки: {bookmark.Title}";
                }
            }
            catch (Exception ex)
            {
                StatusTextBlock.Text = $"Ошибка добавления закладки: {ex.Message}";
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void BookmarksButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateBookmarksMenu();
            BookmarksContextMenu.IsOpen = true;
        }
        private void BookmarksButton_ContextMenuOpening(object sender, ContextMenuEventArgs e)
        {
            UpdateBookmarksMenu();
        }
        private void BookmarkMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is string url)
            {
                NavigateToUrl(url);
            }
        }
        private void DeleteBookmarkMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && menuItem.Tag is string url)
            {
                var bookmark = bookmarks.FirstOrDefault(b => b.Url == url);
                if (bookmark != null)
                {
                    var result = MessageBox.Show($"Удалить закладку '{bookmark.Title}'?",
                        "Удаление закладки", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        bookmarks.Remove(bookmark);
                        SaveBookmarks();
                        StatusTextBlock.Text = $"Удалена закладка: {bookmark.Title}";

                        UpdateBookmarksMenu();
                    }
                }
            }
        }
        private void ManageBookmarks_Click(object sender, RoutedEventArgs e)
        {
            if (bookmarks.Count == 0)
            {
                MessageBox.Show("У вас пока нет закладок.", "Закладки",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var manageWindow = new ManageBookmarksWindow(bookmarks);
            manageWindow.Owner = this;

            if (manageWindow.ShowDialog() == true)
            {
                bookmarks = manageWindow.Bookmarks;
                SaveBookmarks();
                StatusTextBlock.Text = "Закладки обновлены";
            }
        }
    }

    [Serializable]
    public class Bookmark
    {
        public string Title { get; set; }
        public string Url { get; set; }
        public DateTime DateAdded { get; set; }

        public override string ToString()
        {
            return $"{Title} ({Url})";
        }
    }
}
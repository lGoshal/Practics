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

namespace Practic_19
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Обновляем статус при загрузке
            UpdateStatus();
        }

        // Обновление статуса при изменении размера окна
        private void Window_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            StatusTextBlock.Text = $"Окно изменено: {DateTime.Now:HH:mm:ss}. " +
                                  $"ActualWidth: {ParentGrid.ActualWidth:F2}, " +
                                  $"ActualHeight: {ParentGrid.ActualHeight:F2}";
        }

        // Обработчик кнопки Submit
        private void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string gridInfo = GetGridInfo();

            MessageBox.Show(gridInfo,
                          "Подробная информация о Grid",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        private string GetGridInfo()
        {
            var grid = ParentGrid;

            string columnWidths = "\nШирина колонок:\n";
            for (int i = 0; i < grid.ColumnDefinitions.Count; i++)
            {
                var colDef = grid.ColumnDefinitions[i];
                columnWidths += $"  Колонка {i}: {colDef.Width}\n";
            }

            string rowHeights = "\nВысота строк:\n";
            for (int i = 0; i < grid.RowDefinitions.Count; i++)
            {
                var rowDef = grid.RowDefinitions[i];
                rowHeights += $"  Строка {i}: {rowDef.Height}\n";
            }

            string childrenInfo = "\nДочерние элементы:\n";
            int childCount = 0;
            foreach (UIElement child in grid.Children)
            {
                childCount++;
                if (child is FrameworkElement fe)
                {
                    childrenInfo += $"  {fe.GetType().Name}";
                    if (!string.IsNullOrEmpty(fe.Name))
                        childrenInfo += $" ('{fe.Name}')";
                    childrenInfo += $"\n    Grid.Row: {Grid.GetRow(fe)}, " +
                                   $"Grid.Column: {Grid.GetColumn(fe)}\n";
                }
            }

            return $"=== СВОЙСТВА PARENTGRID ===\n\n" +
                   $"Основные свойства:\n" +
                   $"  ActualWidth: {grid.ActualWidth:F2}\n" +
                   $"  ActualHeight: {grid.ActualHeight:F2}\n" +
                   $"  Width: {grid.Width}\n" +
                   $"  Height: {grid.Height}\n" +
                   $"  MinWidth: {grid.MinWidth}\n" +
                   $"  MinHeight: {grid.MinHeight}\n" +
                   $"  MaxWidth: {grid.MaxWidth}\n" +
                   $"  MaxHeight: {grid.MaxHeight}\n" +
                   $"  Background: {GetBrushInfo(grid.Background)}\n\n" +

                   $"Структура Grid:\n" +
                   $"  Колонок: {grid.ColumnDefinitions.Count}\n" +
                   $"  Строк: {grid.RowDefinitions.Count}\n" +
                   $"  Дочерних элементов: {childCount}\n" +

                   columnWidths +
                   rowHeights +

                   $"\nСвойства окна:\n" +
                   $"  Ширина окна: {this.ActualWidth:F2}\n" +
                   $"  Высота окна: {this.ActualHeight:F2}\n" +
                   $"  Заголовок: {this.Title}\n" +

                   childrenInfo;
        }

        private string GetBrushInfo(Brush brush)
        {
            if (brush is SolidColorBrush solidBrush)
                return $"SolidColorBrush: {solidBrush.Color}";
            else if (brush is LinearGradientBrush gradientBrush)
                return $"LinearGradientBrush ({gradientBrush.GradientStops.Count} цветов)";
            else if (brush is RadialGradientBrush radialBrush)
                return $"RadialGradientBrush ({radialBrush.GradientStops.Count} цветов)";
            else
                return brush?.GetType().Name ?? "null";
        }
    }
}
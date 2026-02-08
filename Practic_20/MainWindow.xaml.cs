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

namespace Practic_20
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int totalPrice = 0;
        private int toppingsCount = 0;

        private Dictionary<string, int> selectedToppings = new Dictionary<string, int>();

        public MainWindow()
        {
            InitializeComponent();
            UpdateOrderSummary();
        }
        private void SizeRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.IsChecked == true && txtStatus != null)
            {
                string contentText = GetContentText(rb.Content);
                txtStatus.Text = $"Выбран размер: {contentText}";
                UpdateOrderSummary();
            }
        }
        private void BaseRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.IsChecked == true)
            {
                UpdateOrderSummary();
            }
        }
        private void SauceRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.IsChecked == true)
            {
                UpdateOrderSummary();
            }
        }
        private void ToppingCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            if (cb != null)
            {
                string toppingName = GetContentText(cb.Content);
                int price = GetPriceFromTag(cb.Tag);

                if (cb.IsChecked == true)
                {
                    if (!selectedToppings.ContainsKey(toppingName))
                    {
                        selectedToppings.Add(toppingName, price);
                        toppingsCount++;
                    }
                }
                else
                {
                    if (selectedToppings.ContainsKey(toppingName))
                    {
                        selectedToppings.Remove(toppingName);
                        toppingsCount--;
                    }
                }

                if (txtToppingsCount != null)
                    txtToppingsCount.Text = toppingsCount.ToString();

                UpdateOrderSummary();
            }
        }
        private void ServiceCheckBox_Changed(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            if (cb != null)
            {
                UpdateOrderSummary();

                if (cb.Name == "cbDelivery" && cb.IsChecked == false)
                {
                    if (cbUrgent != null)
                    {
                        cbUrgent.IsChecked = false;
                        cbUrgent.IsEnabled = false;
                    }
                }
                else if (cb.Name == "cbDelivery" && cb.IsChecked == true)
                {
                    if (cbUrgent != null)
                        cbUrgent.IsEnabled = true;
                }
            }
        }
        private string GetContentText(object content)
        {
            if (content == null)
                return string.Empty;

            if (content is string str)
                return str;

            if (content is TextBlock textBlock)
                return textBlock.Text;

            if (content is FrameworkElement element && element is TextBlock tb)
                return tb.Text;

            return content.ToString();
        }
        private void UpdateOrderSummary()
        {
            totalPrice = 0;
            StringBuilder orderDetails = new StringBuilder();

            RadioButton selectedSize = GetSelectedRadioButton("Size");
            if (selectedSize != null)
            {
                int sizePrice = GetPriceFromTag(selectedSize.Tag);
                totalPrice += sizePrice;
                orderDetails.AppendLine($"• {GetContentText(selectedSize.Content)}: {sizePrice} руб.");
            }

            RadioButton selectedBase = GetSelectedRadioButton("Base");
            if (selectedBase != null)
            {
                int basePrice = GetPriceFromTag(selectedBase.Tag);
                if (basePrice > 0)
                {
                    totalPrice += basePrice;
                    orderDetails.AppendLine($"• {GetContentText(selectedBase.Content)}: +{basePrice} руб.");
                }
            }

            RadioButton selectedSauce = GetSelectedRadioButton("Sauce");
            if (selectedSauce != null)
            {
                int saucePrice = GetPriceFromTag(selectedSauce.Tag);
                if (saucePrice > 0)
                {
                    totalPrice += saucePrice;
                    orderDetails.AppendLine($"• {GetContentText(selectedSauce.Content)}: +{saucePrice} руб.");
                }
            }

            if (selectedToppings.Count > 0)
            {
                orderDetails.AppendLine($"• Начинки:");
                foreach (var topping in selectedToppings)
                {
                    totalPrice += topping.Value;
                    orderDetails.AppendLine($"  - {topping.Key}: +{topping.Value} руб.");
                }
            }
            else
            {
                orderDetails.AppendLine($"• Без дополнительной начинки");
            }

            orderDetails.AppendLine($"• Дополнительно:");

            if (cbCut != null && cbCut.IsChecked == true)
            {
                orderDetails.AppendLine($"  - {GetContentText(cbCut.Content)}");
            }

            if (cbDelivery != null && cbDelivery.IsChecked == true)
            {
                int deliveryPrice = GetPriceFromTag(cbDelivery.Tag);
                totalPrice += deliveryPrice;
                orderDetails.AppendLine($"  - {GetContentText(cbDelivery.Content)}");

                if (cbUrgent != null && cbUrgent.IsChecked == true)
                {
                    int urgentPrice = GetPriceFromTag(cbUrgent.Tag);
                    totalPrice += urgentPrice;
                    orderDetails.AppendLine($"  - {GetContentText(cbUrgent.Content)}");
                }
            }
            else
            {
                orderDetails.AppendLine($"  - Самовывоз");
            }

            if (cbSaucePack != null && cbSaucePack.IsChecked == true)
            {
                int saucePackPrice = GetPriceFromTag(cbSaucePack.Tag);
                totalPrice += saucePackPrice;
                orderDetails.AppendLine($"  - {GetContentText(cbSaucePack.Content)}");
            }

            if (txtSubtotal != null)
                txtSubtotal.Text = totalPrice.ToString();

            if (txtOrderDetails != null)
                txtOrderDetails.Text = orderDetails.ToString();
        }
        private RadioButton GetSelectedRadioButton(string groupName)
        {
            var radioButtons = FindVisualChildren<RadioButton>(this);
            foreach (RadioButton rb in radioButtons)
            {
                if (rb.GroupName == groupName && rb.IsChecked == true)
                {
                    return rb;
                }
            }
            return null;
        }
        private int GetPriceFromTag(object tag)
        {
            if (tag == null)
                return 0;

            if (tag is int price)
                return price;
            if (tag is string str && int.TryParse(str, out int parsedPrice))
                return parsedPrice;
            return 0;
        }
        public static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
        private void btnOrder_Click(object sender, RoutedEventArgs e)
        {
            if (totalPrice == 0)
            {
                MessageBox.Show("Пожалуйста, выберите размер пиццы!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string message = $"Заказ оформлен!\n\n" +
                           $"Итоговая сумма: {totalPrice} руб.\n\n" +
                           $"Спасибо за заказ! Ваша пицца будет готова через 30 минут.";

            MessageBox.Show(message, "Заказ подтвержден",
                MessageBoxButton.OK, MessageBoxImage.Information);

            ResetForm();
        }
        private void ResetForm()
        {
            if (rbMedium != null) rbMedium.IsChecked = true;
            if (rbThin != null) rbThin.IsChecked = true;
            if (rbTomato != null) rbTomato.IsChecked = true;

            if (cbCut != null) cbCut.IsChecked = true;
            if (cbDelivery != null) cbDelivery.IsChecked = false;
            if (cbUrgent != null)
            {
                cbUrgent.IsChecked = false;
                cbUrgent.IsEnabled = false;
            }
            if (cbSaucePack != null) cbSaucePack.IsChecked = false;

            var checkBoxes = new[] { cbPepperoni, cbHam, cbMushrooms, cbOlives,
                                   cbOnion, cbPineapple, cbJalapeno, cbExtraCheese };

            foreach (var cb in checkBoxes)
            {
                if (cb != null)
                    cb.IsChecked = false;
            }

            selectedToppings.Clear();
            toppingsCount = 0;

            UpdateOrderSummary();

            if (txtStatus != null)
                txtStatus.Text = "Форма сброшена. Вы можете оформить новый заказ.";
        }
    }
}
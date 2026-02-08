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

namespace Practic_17
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private double firstNumber = 0;
        private double secondNumber = 0;
        private string currentOperation = "";
        private bool isNewOperation = true;
        private bool isResultDisplayed = false;
        private bool isOperationInProgress = false;

        public MainWindow()
        {
            InitializeComponent();
        }
        private void NumberButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string number = button.Content.ToString();

            if (isNewOperation || DisplayTextBox.Text == "0" || isResultDisplayed)
            {
                DisplayTextBox.Text = number;
                isNewOperation = false;
                isResultDisplayed = false;
                isOperationInProgress = false;
            }
            else
            {
                DisplayTextBox.Text += number;
            }
        }
        private void DecimalButton_Click(object sender, RoutedEventArgs e)
        {
            if (!DisplayTextBox.Text.Contains(",") && !DisplayTextBox.Text.Contains("."))
            {
                DisplayTextBox.Text += ",";
                isNewOperation = false;
                isResultDisplayed = false;
            }
        }
        private void OperationButton_Click(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;
            string operation = button.Content.ToString();

            if (isOperationInProgress && !string.IsNullOrEmpty(currentOperation))
            {
                Calculate();
            }

            try
            {
                firstNumber = Convert.ToDouble(DisplayTextBox.Text);
                currentOperation = operation;

                DisplayTextBox.Text = $"{firstNumber} {GetOperationSymbol(currentOperation)}";
                isNewOperation = true;
                isOperationInProgress = true;
                isResultDisplayed = false;
            }
            catch
            {
                DisplayTextBox.Text = "ОШИБКА";
            }
        }
        private void EqualsButton_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(currentOperation))
            {
                Calculate();
                currentOperation = "";
                isOperationInProgress = false;
            }
        }
        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            DisplayTextBox.Text = "0";
            firstNumber = 0;
            secondNumber = 0;
            currentOperation = "";
            isNewOperation = true;
            isResultDisplayed = false;
            isOperationInProgress = false;
        }
        private void NegateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double number = Convert.ToDouble(DisplayTextBox.Text);
                number = -number;
                DisplayTextBox.Text = number.ToString();
                isNewOperation = true;
            }
            catch
            {
                DisplayTextBox.Text = "ОШИБКА";
            }
        }
        private void PercentButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double number = Convert.ToDouble(DisplayTextBox.Text);
                number = number / 100;
                DisplayTextBox.Text = number.ToString();
                isNewOperation = true;
            }
            catch
            {
                DisplayTextBox.Text = "ОШИБКА";
            }
        }
        private void SqrtButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double number = Convert.ToDouble(DisplayTextBox.Text);
                if (number < 0)
                {
                    DisplayTextBox.Text = "ОШИБКА: Отрицательное число";
                    return;
                }

                double result = Math.Sqrt(number);
                DisplayTextBox.Text = result.ToString("G15").TrimEnd('0').TrimEnd(',');
                isResultDisplayed = true;
                isNewOperation = true;
            }
            catch (Exception ex)
            {
                DisplayTextBox.Text = "ОШИБКА";
            }
        }
        private void PowerButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                firstNumber = Convert.ToDouble(DisplayTextBox.Text);
                currentOperation = "^";
                DisplayTextBox.Text = $"{firstNumber} ^ ";
                isNewOperation = true;
                isOperationInProgress = true;
            }
            catch
            {
                DisplayTextBox.Text = "ОШИБКА";
            }
        }
        private void SquareButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double number = Convert.ToDouble(DisplayTextBox.Text);
                double result = Math.Pow(number, 2);
                DisplayTextBox.Text = result.ToString("G15").TrimEnd('0').TrimEnd(',');
                isResultDisplayed = true;
                isNewOperation = true;
            }
            catch (OverflowException)
            {
                DisplayTextBox.Text = "ОШИБКА: Слишком большое число";
            }
            catch
            {
                DisplayTextBox.Text = "ОШИБКА";
            }
        }
        private void BackspaceButton_Click(object sender, RoutedEventArgs e)
        {
            if (DisplayTextBox.Text.Length > 1)
            {
                DisplayTextBox.Text = DisplayTextBox.Text.Substring(0, DisplayTextBox.Text.Length - 1);
            }
            else
            {
                DisplayTextBox.Text = "0";
            }
        }
        private void Calculate()
        {
            try
            {
                string displayText = DisplayTextBox.Text;

                if (displayText.Contains(" "))
                {
                    string[] parts = displayText.Split(' ');
                    if (parts.Length >= 3)
                    {
                        secondNumber = Convert.ToDouble(parts[2]);
                    }
                    else if (parts.Length == 2)
                    {
                        return;
                    }
                }
                else
                {
                    secondNumber = Convert.ToDouble(displayText);
                }

                double result = 0;

                switch (currentOperation)
                {
                    case "+":
                        result = firstNumber + secondNumber;
                        break;
                    case "-":
                        result = firstNumber - secondNumber;
                        break;
                    case "×":
                        result = firstNumber * secondNumber;
                        break;
                    case "÷":
                        if (secondNumber == 0)
                        {
                            DisplayTextBox.Text = "ОШИБКА: Деление на 0";
                            return;
                        }
                        result = firstNumber / secondNumber;
                        break;
                    case "^":
                        result = Math.Pow(firstNumber, secondNumber);
                        if (double.IsInfinity(result) || double.IsNaN(result))
                        {
                            DisplayTextBox.Text = "ОШИБКА: Некорректная операция";
                            return;
                        }
                        break;
                }

                DisplayTextBox.Text = result.ToString("G15").TrimEnd('0').TrimEnd(',');
                isResultDisplayed = true;
                isNewOperation = true;

                firstNumber = result;
            }
            catch (FormatException)
            {
                DisplayTextBox.Text = "ОШИБКА: Некорректный ввод";
            }
            catch (OverflowException)
            {
                DisplayTextBox.Text = "ОШИБКА: Слишком большое число";
            }
            catch (Exception)
            {
                DisplayTextBox.Text = "ОШИБКА";
            }
        }
        private string GetOperationSymbol(string operation)
        {
            switch (operation)
            {
                case "+": return "+";
                case "-": return "-";
                case "×": return "×";
                case "÷": return "÷";
                case "^": return "^";
                default: return operation;
            }
        }
    }
}
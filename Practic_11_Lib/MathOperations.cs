using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_11_Lib
{
    public static class MathOperations
    {
        private const double ERROR_VALUE = double.NaN;

        private static bool IsError(double value)
        {
            return double.IsNaN(value);
        }

        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (b == 0.0)
            {
                return ERROR_VALUE;
            }
            return a / b;
        }

        public static double Power(double baseNumber, double exponent)
        {
            if (baseNumber == 0.0 && exponent <= 0.0)
            {
                return ERROR_VALUE;
            }

            if (exponent == (int)exponent && exponent >= 0 && exponent < 20)
            {
                double result = 1.0;
                for (int i = 0; i < (int)exponent; i++)
                {
                    result *= baseNumber;
                }
                return result;
            }

            return Math.Pow(baseNumber, exponent);
        }

        public static double NthRoot(double number, double n)
        {
            if (n == 0.0)
            {
                return ERROR_VALUE;
            }

            if (number < 0.0 && n % 2 == 0)
            {
                return ERROR_VALUE;
            }

            if (number == 0.0)
            {
                return 0.0;
            }

            if (number < 0.0)
            {
                return -Math.Pow(-number, 1.0 / n);
            }

            return Math.Pow(number, 1.0 / n);
        }

        public static double Factorial(int n)
        {
            if (n < 0)
            {
                return ERROR_VALUE;
            }

            double result = 1.0;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        public static bool IsValidResult(double result)
        {
            return !IsError(result);
        }

        public static string GetErrorMessage(double result)
        {
            if (IsError(result))
            {
                return "Ошибка: операция не может быть выполнена!";
            }
            return "Операция выполнена успешно";
        }
    }
}

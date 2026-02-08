using Practic_11_Lib;

namespace Practic_11_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;


            bool exit = false;

            while (!exit)
            {
                DisplayMenu();
                Console.Write("\nВаш выбор: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Ошибка: введите число от 0 до 7!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        PerformAddition();
                        break;
                    case 2:
                        PerformSubtraction();
                        break;
                    case 3:
                        PerformMultiplication();
                        break;
                    case 4:
                        PerformDivision();
                        break;
                    case 5:
                        PerformPower();
                        break;
                    case 6:
                        PerformNthRoot();
                        break;
                    case 7:
                        PerformFactorial();
                        break;
                    case 0:
                        exit = true;
                        Console.WriteLine("\nВыход из программы. До свидания!");
                        break;
                    default:
                        Console.WriteLine("Ошибка: неверный выбор операции!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("МЕНЮ ОПЕРАЦИЙ:");
            Console.WriteLine("1. Сложение (a + b)");
            Console.WriteLine("2. Вычитание (a - b)");
            Console.WriteLine("3. Умножение (a * b)");
            Console.WriteLine("4. Деление (a / b)");
            Console.WriteLine("5. Возведение в степень (a^n)");
            Console.WriteLine("6. Корень n-й степени из числа");
            Console.WriteLine("7. Факториал числа");
            Console.WriteLine("0. Выход");
        }

        static void PerformAddition()
        {
            Console.WriteLine("\n=== СЛОЖЕНИЕ ===");
            double a = ReadDouble("Введите число a: ");
            double b = ReadDouble("Введите число b: ");

            double result = MathOperations.Add(a, b);
            PrintResult($"{a} + {b}", result);
        }

        static void PerformSubtraction()
        {
            Console.WriteLine("\n=== ВЫЧИТАНИЕ ===");
            double a = ReadDouble("Введите число a: ");
            double b = ReadDouble("Введите число b: ");

            double result = MathOperations.Subtract(a, b);
            PrintResult($"{a} - {b}", result);
        }

        static void PerformMultiplication()
        {
            Console.WriteLine("\n=== УМНОЖЕНИЕ ===");
            double a = ReadDouble("Введите число a: ");
            double b = ReadDouble("Введите число b: ");

            double result = MathOperations.Multiply(a, b);
            PrintResult($"{a} * {b}", result);
        }

        static void PerformDivision()
        {
            Console.WriteLine("\n=== ДЕЛЕНИЕ ===");
            double a = ReadDouble("Введите число a: ");
            double b = ReadDouble("Введите число b: ");

            double result = MathOperations.Divide(a, b);
            PrintResult($"{a} / {b}", result);
        }

        static void PerformPower()
        {
            Console.WriteLine("\n=== ВОЗВЕДЕНИЕ В СТЕПЕНЬ ===");
            double a = ReadDouble("Введите основание (a): ");
            double n = ReadDouble("Введите степень (n): ");

            double result = MathOperations.Power(a, n);
            PrintResult($"{a}^{n}", result);
        }

        static void PerformNthRoot()
        {
            Console.WriteLine("\n=== КОРЕНЬ N-Й СТЕПЕНИ ===");
            double a = ReadDouble("Введите число: ");
            double n = ReadDouble("Введите степень корня (n): ");

            double result = MathOperations.NthRoot(a, n);
            PrintResult($"корень степени {n} из {a}", result);
        }

        static void PerformFactorial()
        {
            Console.WriteLine("\n=== ФАКТОРИАЛ ===");
            int n = ReadInt("Введите целое неотрицательное число n: ");

            double result = MathOperations.Factorial(n);
            PrintResult($"{n}!", result);
        }

        static double ReadDouble(string prompt)
        {
            double value;
            while (true)
            {
                Console.Write(prompt);
                if (double.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }
                Console.WriteLine("Ошибка: введите корректное число!");
            }
        }

        static int ReadInt(string prompt)
        {
            int value;
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out value))
                {
                    return value;
                }
                Console.WriteLine("Ошибка: введите целое число!");
            }
        }

        static void PrintResult(string operation, double result)
        {
            Console.WriteLine();
            if (MathOperations.IsValidResult(result))
            {
                Console.WriteLine($"Результат: {operation} = {result:F4}");
                Console.WriteLine(MathOperations.GetErrorMessage(result));
            }
            else
            {
                Console.WriteLine(MathOperations.GetErrorMessage(result));
                Console.WriteLine($"Операция: {operation}");
            }
        }
    }
}

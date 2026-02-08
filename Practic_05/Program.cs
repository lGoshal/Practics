using System;
using System.Threading;
namespace Practic_05
{
    internal class Program
    {

        private static double currentValue = 0;
        private static bool isThread2Running = true;
        private static bool emergencyStop = false;
        private static readonly object lockObj = new object();
        private static AutoResetEvent pauseEvent = new AutoResetEvent(false);
        private static ManualResetEventSlim thread2Ready = new ManualResetEventSlim(false);

        private const double INITIAL_VALUE = 2.0;
        private const double MULTIPLIER = 2.0;
        private const double PAUSE_THRESHOLD = 256.0;
        private const double CRITICAL_THRESHOLD = 65536.0;
        private const int PAUSE_DURATION = 3000;

        static void Main(string[] args)
        {
            Console.WriteLine("=== ВЗАИМОДЕЙСТВИЕ ПОТОКОВ: ГЕНЕРАЦИЯ И ОТОБРАЖЕНИЕ ГЕОМЕТРИЧЕСКОЙ ПРОГРЕССИИ ===\n");
            Console.WriteLine($"Начальное значение: {INITIAL_VALUE}");
            Console.WriteLine($"Множитель: {MULTIPLIER}");
            Console.WriteLine($"Порог паузы: {PAUSE_THRESHOLD}");
            Console.WriteLine($"Критический порог: {CRITICAL_THRESHOLD}");
            Console.WriteLine($"Длительность паузы: {PAUSE_DURATION} мс\n");

            Console.WriteLine("Нажмите любую клавишу для запуска потоков...");
            Console.ReadKey();
            Console.WriteLine();

            Thread thread2 = new Thread(GenerateGeometricProgression);
            Thread thread1 = new Thread(DisplayData);

            thread2.Name = "GeneratorThread";
            thread1.Name = "DisplayThread";

            thread2.Start();
            thread1.Start();

            thread2.Join();
            thread1.Join();

            Console.WriteLine("\nПрограмма завершена. Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void GenerateGeometricProgression()
        {
            try
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Запущен");
                currentValue = INITIAL_VALUE;

                while (isThread2Running && !emergencyStop)
                {
                    lock (lockObj)
                    {
                        if (currentValue >= CRITICAL_THRESHOLD)
                        {
                            Console.WriteLine($"[{Thread.CurrentThread.Name}] Критическое значение достигнуто: {currentValue}");
                            Console.WriteLine($"[{Thread.CurrentThread.Name}] Инициируется аварийное завершение...");
                            emergencyStop = true;
                            break;
                        }

                        currentValue *= MULTIPLIER;
                        Console.WriteLine($"[{Thread.CurrentThread.Name}] Сгенерировано: {currentValue}");

                        if (Math.Abs(currentValue - PAUSE_THRESHOLD) < 0.001)
                        {
                            Console.WriteLine($"[{Thread.CurrentThread.ThreadState}] [{Thread.CurrentThread.Name}] Достигнут порог паузы: {PAUSE_THRESHOLD}");
                            Console.WriteLine($"[{Thread.CurrentThread.Name}] Поток будет приостановлен на {PAUSE_DURATION} мс");

                            thread2Ready.Set();

                            if (pauseEvent.WaitOne(PAUSE_DURATION))
                            {
                                Console.WriteLine($"[{Thread.CurrentThread.Name}] Пауза прервана досрочно");
                            }
                            else
                            {
                                Console.WriteLine($"[{Thread.CurrentThread.Name}] Пауза завершена, возобновление работы");
                            }
                        }
                    }

                    Thread.Sleep(500);
                }

                if (emergencyStop)
                {
                    Console.WriteLine($"[{Thread.CurrentThread.Name}] Аварийное завершение потока");
                }
            }
            catch (ThreadAbortException)
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Получено исключение ThreadAbortException");
                Thread.ResetAbort();
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Аварийное завершение отменено");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Ошибка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"[{Thread.CurrentThread.Name}] Завершен");
            }
        }

        static void DisplayData()
        {
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Запущен");

            double lastDisplayedValue = 0;

            while (isThread2Running && !emergencyStop)
            {
                if (thread2Ready.Wait(100))
                {
                    HandleThread2Pause();
                    thread2Ready.Reset();
                }

                lock (lockObj)
                {
                    if (currentValue != lastDisplayedValue)
                    {
                        Console.ForegroundColor = GetColorForValue(currentValue);
                        Console.WriteLine($"[{Thread.CurrentThread.Name}] Отображаю: {currentValue} (шаг: {Math.Log(currentValue / INITIAL_VALUE, MULTIPLIER):F0})");
                        Console.ResetColor();
                        lastDisplayedValue = currentValue;
                    }
                }

                Thread.Sleep(300);
            }

            Console.WriteLine($"[{Thread.CurrentThread.Name}] Завершен");
        }

        static void HandleThread2Pause()
        {
            Console.WriteLine($"[{Thread.CurrentThread.Name}] Обрабатываю паузу генератора...");

            Console.WriteLine($"[{Thread.CurrentThread.Name}] Генератор приостановлен");

            Thread.Sleep(1000);

            Console.WriteLine($"[{Thread.CurrentThread.Name}] Отправляю сигнал на возобновление работы...");

            pauseEvent.Set();
        }

        static ConsoleColor GetColorForValue(double value)
        {
            if (value >= CRITICAL_THRESHOLD)
                return ConsoleColor.Red;
            else if (value >= PAUSE_THRESHOLD)
                return ConsoleColor.Yellow;
            else if (value >= PAUSE_THRESHOLD / 4)
                return ConsoleColor.Green;
            else
                return ConsoleColor.White;
        }
    }
}
using System;
using System.Threading;
namespace Practic_04
{
    internal class Program
    {

        public static Database db = new Database();

        static void Main(string[] args)
        {
            Console.WriteLine("=== МНОГОПОТОЧНЫЙ ДОСТУП К РАЗДЕЛЯЕМОМУ РЕСУРСУ ===\n");

            while (true)
            {
                Console.Clear();
                Console.WriteLine("Выберите режим работы:");
                Console.WriteLine("1. С блокировкой");
                Console.WriteLine("2. Без блокировки");
                Console.WriteLine("3. С 5 потоками и блокировкой");
                Console.WriteLine("4. С 5 потоками без блокировки");
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                string choice = Console.ReadLine();

                if (choice == "0")
                {
                    Console.WriteLine("Выход из программы...");
                    break;
                }

                Console.WriteLine("\nЗапуск потоков...\n");

                switch (choice)
                {
                    case "1":
                        RunWithLock();
                        break;
                    case "2":
                        RunWithoutLock();
                        break;
                    case "3":
                        RunMultipleThreadsWithLock();
                        break;
                    case "4":
                        RunMultipleThreadsWithoutLock();
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
            static void WorkerThreadMethod1()
            {
                Console.WriteLine($"Поток 1 [{Thread.CurrentThread.ManagedThreadId}] запущен");
                db.SaveData("Данные от потока 1");
                Console.WriteLine($"Поток 1 [{Thread.CurrentThread.ManagedThreadId}] завершен");
            }

            static void WorkerThreadMethod2()
            {
                Console.WriteLine($"Поток 2 [{Thread.CurrentThread.ManagedThreadId}] запущен");
                db.SaveData("Данные от потока 2");
                Console.WriteLine($"Поток 2 [{Thread.CurrentThread.ManagedThreadId}] завершен");
            }

            static void WorkerThreadMethod(string threadName)
            {
                Console.WriteLine($"{threadName} [{Thread.CurrentThread.ManagedThreadId}] запущен");
                db.SaveData($"Данные от {threadName}");
                Console.WriteLine($"{threadName} [{Thread.CurrentThread.ManagedThreadId}] завершен");
            }

            static void RunWithLock()
            {
                Console.WriteLine("=== РЕЖИМ С БЛОКИРОВКОЙ (lock) ===\n");

                Thread t1 = new Thread(new ThreadStart(WorkerThreadMethod1));
                Thread t2 = new Thread(new ThreadStart(WorkerThreadMethod2));

                t1.Name = "Thread-1";
                t2.Name = "Thread-2";

                t1.Start();
                t2.Start();

                t1.Join();
                t2.Join();

                Console.WriteLine("\n=== Оба потока завершили работу ===");
            }

            static void RunWithoutLock()
            {
                Console.WriteLine("=== РЕЖИМ БЕЗ БЛОКИРОВКИ ===\n");

                Thread t1 = new Thread(() => WorkerThreadMethod("Поток 1 (без блокировки)"));
                Thread t2 = new Thread(() => WorkerThreadMethod("Поток 2 (без блокировки)"));

                t1.Name = "Thread-1-NoLock";
                t2.Name = "Thread-2-NoLock";

                t1.Start();
                t2.Start();

                t1.Join();
                t2.Join();

                Console.WriteLine("\n=== Оба потока завершили работу ===");
            }

            static void RunMultipleThreadsWithLock()
            {
                Console.WriteLine("=== 5 ПОТОКОВ С БЛОКИРОВКОЙ ===\n");

                Thread[] threads = new Thread[5];

                for (int i = 0; i < 5; i++)
                {
                    int threadNum = i + 1;
                    threads[i] = new Thread(() => WorkerThreadMethod($"Поток {threadNum}"));
                    threads[i].Name = $"Thread-{threadNum}";
                }

                foreach (var thread in threads)
                {
                    thread.Start();
                }

                foreach (var thread in threads)
                {
                    thread.Join();
                }

                Console.WriteLine("\n=== Все 5 потоков завершили работу ===");
            }

            static void RunMultipleThreadsWithoutLock()
            {
                Console.WriteLine("=== 5 ПОТОКОВ БЕЗ БЛОКИРОВКИ ===\n");

                Thread[] threads = new Thread[5];

                for (int i = 0; i < 5; i++)
                {
                    int threadNum = i + 1;
                    threads[i] = new Thread(() =>
                    {
                        Console.WriteLine($"Поток {threadNum} [{Thread.CurrentThread.ManagedThreadId}] запущен");
                        db.SaveDataWithoutLock($"Данные от потока {threadNum}");
                        Console.WriteLine($"Поток {threadNum} [{Thread.CurrentThread.ManagedThreadId}] завершен");
                    });
                    threads[i].Name = $"Thread-{threadNum}-NoLock";
                }

                foreach (var thread in threads)
                {
                    thread.Start();
                }

                foreach (var thread in threads)
                {
                    thread.Join();
                }

                Console.WriteLine("\n=== Все 5 потоков завершили работу ===");
            }
        }
        public class Database
        {
            private object lockObject = new object();

            public void SaveData(string text)
            {
                lock (lockObject)
                {
                    Console.WriteLine($"\n[Начало записи] {text}");
                    Console.WriteLine($"Поток: {Thread.CurrentThread.Name} [{Thread.CurrentThread.ManagedThreadId}]");
                    Console.WriteLine($"Время: {DateTime.Now:HH:mm:ss.fff}");

                    for (int i = 1; i <= 5; i++)
                    {
                        Console.WriteLine($"{text} - шаг {i}/5");
                        Thread.Sleep(100);
                    }

                    Console.WriteLine($"[Конец записи] {text}");
                }
            }

            public void SaveDataWithoutLock(string text)
            {
                Console.WriteLine($"\n[Начало записи БЕЗ блокировки] {text}");
                Console.WriteLine($"Поток: {Thread.CurrentThread.Name} [{Thread.CurrentThread.ManagedThreadId}]");
                Console.WriteLine($"Время: {DateTime.Now:HH:mm:ss.fff}");

                for (int i = 1; i <= 5; i++)
                {
                    Console.WriteLine($"{text} - шаг {i}/5");
                    Thread.Sleep(100);
                }

                Console.WriteLine($"[Конец записи БЕЗ блокировки] {text}");
            }
        }
    }
}

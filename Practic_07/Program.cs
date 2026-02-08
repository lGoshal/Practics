using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Collections.Generic;

namespace Practic_07
{
    internal class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr HeapCreate(uint flOptions, UIntPtr dwInitialSize, UIntPtr dwMaximumSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr HeapAlloc(IntPtr hHeap, uint dwFlags, UIntPtr dwBytes);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool HeapFree(IntPtr hHeap, uint dwFlags, IntPtr lpMem);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool HeapDestroy(IntPtr hHeap);

        private static IntPtr customHeap = IntPtr.Zero;
        private static List<IntPtr> allocatedBlocks = new List<IntPtr>();

        static void Main(string[] args)
        {
            Console.WriteLine("Приложение запущено. PID: " + Environment.ProcessId);
            Console.WriteLine("1.Cостояние памяти");
            Console.WriteLine("Нажмите Enter для продолжения...");
            Console.ReadLine();

            Thread thread1 = new Thread(Thread1Work);
            Thread thread2 = new Thread(Thread2Work);

            thread1.Start();
            thread2.Start();

            Console.WriteLine("\n2. Потоки запущены");
            Console.WriteLine("Нажмите Enter для создания дополнительной кучи...");
            Console.ReadLine();

            CreateAdditionalHeap();

            Console.WriteLine("\n3. Дополнительная куча создана");
            Console.WriteLine("Нажмите Enter для выделения памяти в новой куче...");
            Console.ReadLine();

            AllocateInCustomHeap();

            Console.WriteLine("\n4. Память выделена");
            Console.WriteLine("Нажмите Enter для очистки и выхода...");
            Console.ReadLine();

            Cleanup();
        }

        static void Thread1Work()
        {
            List<byte[]> memoryChunks = new List<byte[]>();
            int counter = 0;

            while (true)
            {
                Thread.Sleep(5000);

                if (counter % 2 == 0)
                {
                    byte[] chunk = new byte[1024 * 1024];
                    memoryChunks.Add(chunk);
                    Console.WriteLine($"Поток 1: Выделил 1 MB. Всего: {memoryChunks.Count} MB");
                }
                else
                {
                    if (memoryChunks.Count > 2)
                    {
                        memoryChunks.RemoveAt(0);
                        GC.Collect();
                        Console.WriteLine("Поток 1: Освободил 1 MB");
                    }
                }

                counter++;
                if (counter > 1000) counter = 0;
            }
        }

        static void Thread2Work()
        {
            List<string> stringList = new List<string>();
            int counter = 0;

            while (true)
            {
                Thread.Sleep(3000);

                string newString = new string('X', 10000 * (counter % 10 + 1));
                stringList.Add(newString);

                if (stringList.Count > 50)
                {
                    stringList.RemoveAt(0);
                }

                counter++;
                if (counter % 20 == 0)
                {
                    Console.WriteLine($"Поток 2: Работает, строк в памяти: {stringList.Count}");
                }
            }
        }

        static void CreateAdditionalHeap()
        {
            try
            {
                UIntPtr initialSize = new UIntPtr(10 * 1024 * 1024);
                UIntPtr maxSize = new UIntPtr(0);

                customHeap = HeapCreate(0, initialSize, maxSize);

                if (customHeap == IntPtr.Zero)
                {
                    int error = Marshal.GetLastWin32Error();
                    Console.WriteLine($"Ошибка создания кучи: {error}");
                }
                else
                {
                    Console.WriteLine($"Дополнительная куча создана: 0x{customHeap.ToInt64():X}");

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void AllocateInCustomHeap()
        {
            if (customHeap == IntPtr.Zero)
            {
                Console.WriteLine("Куча не создана!");
                return;
            }

            for (int i = 1; i <= 5; i++)
            {
                UIntPtr size = new UIntPtr((uint)(i * 1024 * 1024));

                IntPtr block = HeapAlloc(customHeap, 0x00000008, size);

                if (block != IntPtr.Zero)
                {
                    allocatedBlocks.Add(block);
                    Console.WriteLine($"Выделен блок {i}: {i} MB по адресу 0x{block.ToInt64():X}");

                }
                else
                {
                    Console.WriteLine($"Не удалось выделить {i} MB");
                }
            }
        }

        static void Cleanup()
        {
            Console.WriteLine("Очистка ресурсов...");

            foreach (var block in allocatedBlocks)
            {
                HeapFree(customHeap, 0, block);
            }
            allocatedBlocks.Clear();

            if (customHeap != IntPtr.Zero)
            {
                HeapDestroy(customHeap);
                customHeap = IntPtr.Zero;
            }

            Console.WriteLine("Завершено. Процесс продолжит работу в фоне.");
            Console.WriteLine("Закройте окно для завершения приложения.");
        }
    }
}

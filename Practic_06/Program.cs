using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
namespace Practic_06
{
    internal class Program
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUS
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public uint dwTotalPhys;
            public uint dwAvailPhys;
            public uint dwTotalPageFile;
            public uint dwAvailPageFile;
            public uint dwTotalVirtual;
            public uint dwAvailVirtual;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MEMORYSTATUSEX
        {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;

            public MEMORYSTATUSEX()
            {
                dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll")]
        public static extern void GlobalMemoryStatus(ref MEMORYSTATUS lpBuffer);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GlobalMemoryStatusEx(ref MEMORYSTATUSEX lpBuffer);


        static void Main(string[] args)
        {
            Console.WriteLine("=== АНАЛИЗ ПАМЯТИ ТЕКУЩЕГО ПРОЦЕССА ===\n");

            DisplayMemoryInfo();

            DisplayProcessMemoryInfo();

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void DisplayMemoryInfo()
        {
            Console.WriteLine("=== ОБЩАЯ ИНФОРМАЦИЯ О ПАМЯТИ СИСТЕМЫ ===\n");

            try
            {
                MEMORYSTATUSEX memStatusEx = new MEMORYSTATUSEX();

                if (GlobalMemoryStatusEx(ref memStatusEx))
                {
                    Console.WriteLine($"Загрузка памяти: {memStatusEx.dwMemoryLoad}%");
                    Console.WriteLine();

                    Console.WriteLine("Физическая память (RAM):");
                    Console.WriteLine($"  Всего: {FormatBytes(memStatusEx.ullTotalPhys)}");
                    Console.WriteLine($"  Доступно: {FormatBytes(memStatusEx.ullAvailPhys)}");
                    Console.WriteLine($"  Используется: {FormatBytes(memStatusEx.ullTotalPhys - memStatusEx.ullAvailPhys)}");
                    Console.WriteLine();

                    Console.WriteLine("Файл подкачки (Page File):");
                    Console.WriteLine($"  Всего: {FormatBytes(memStatusEx.ullTotalPageFile)}");
                    Console.WriteLine($"  Доступно: {FormatBytes(memStatusEx.ullAvailPageFile)}");
                    Console.WriteLine($"  Используется: {FormatBytes(memStatusEx.ullTotalPageFile - memStatusEx.ullAvailPageFile)}");
                    Console.WriteLine();

                    Console.WriteLine("Виртуальная память:");
                    Console.WriteLine($"  Всего: {FormatBytes(memStatusEx.ullTotalVirtual)}");
                    Console.WriteLine($"  Доступно: {FormatBytes(memStatusEx.ullAvailVirtual)}");
                    Console.WriteLine($"  Используется: {FormatBytes(memStatusEx.ullTotalVirtual - memStatusEx.ullAvailVirtual)}");
                    Console.WriteLine();
                }
                else
                {
                    Console.WriteLine("Ошибка при вызове GlobalMemoryStatusEx. Пробуем старую версию...");
                    DisplayMemoryInfoLegacy();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void DisplayMemoryInfoLegacy()
        {
            MEMORYSTATUS memStatus = new MEMORYSTATUS();
            memStatus.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUS));

            GlobalMemoryStatus(ref memStatus);

            Console.WriteLine($"Загрузка памяти: {memStatus.dwMemoryLoad}%");
            Console.WriteLine();

            Console.WriteLine("Физическая память (RAM):");
            Console.WriteLine($"  Всего: {FormatBytes(memStatus.dwTotalPhys)}");
            Console.WriteLine($"  Доступно: {FormatBytes(memStatus.dwAvailPhys)}");
            Console.WriteLine();

            Console.WriteLine("Файл подкачки (Page File):");
            Console.WriteLine($"  Всего: {FormatBytes(memStatus.dwTotalPageFile)}");
            Console.WriteLine($"  Доступно: {FormatBytes(memStatus.dwAvailPageFile)}");
            Console.WriteLine();

            Console.WriteLine("Виртуальная память:");
            Console.WriteLine($"  Всего: {FormatBytes(memStatus.dwTotalVirtual)}");
            Console.WriteLine($"  Доступно: {FormatBytes(memStatus.dwAvailVirtual)}");
        }

        static void DisplayProcessMemoryInfo()
        {
            Console.WriteLine("=== ИНФОРМАЦИЯ О ПАМЯТИ ТЕКУЩЕГО ПРОЦЕССА ===\n");

            try
            {
                Process currentProcess = Process.GetCurrentProcess();

                Console.WriteLine($"Процесс: {currentProcess.ProcessName} (ID: {currentProcess.Id})");
                Console.WriteLine();

                Console.WriteLine("Рабочий набор (Working Set):");
                Console.WriteLine($"  Текущий: {FormatBytes((ulong)currentProcess.WorkingSet64)}");
                Console.WriteLine($"  Пиковый: {FormatBytes((ulong)currentProcess.PeakWorkingSet64)}");
                Console.WriteLine();

                Console.WriteLine("Частный рабочий набор (Private Memory):");
                Console.WriteLine($"  Текущий: {FormatBytes((ulong)currentProcess.PrivateMemorySize64)}");
                Console.WriteLine();

                Console.WriteLine("Виртуальная память процесса:");
                Console.WriteLine($"  Текущая: {FormatBytes((ulong)currentProcess.VirtualMemorySize64)}");
                Console.WriteLine($"  Пиковая: {FormatBytes((ulong)currentProcess.PeakVirtualMemorySize64)}");
                Console.WriteLine();

                Console.WriteLine("Paged/Non-Paged память:");
                Console.WriteLine($"  Paged System Memory: {FormatBytes((ulong)currentProcess.PagedSystemMemorySize64)}");
                Console.WriteLine($"  Non-paged System Memory: {FormatBytes((ulong)currentProcess.NonpagedSystemMemorySize64)}");
                Console.WriteLine();

                Console.WriteLine("Дескрипторы и потоки:");
                Console.WriteLine($"  Дескрипторы: {currentProcess.HandleCount}");
                Console.WriteLine($"  Потоки: {currentProcess.Threads.Count}");
                Console.WriteLine($"  Время работы: {currentProcess.TotalProcessorTime}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении информации о процессе: {ex.Message}");
            }
        }

        static string FormatBytes(ulong bytes)
        {
            string[] suffixes = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
            int suffixIndex = 0;
            double size = bytes;

            while (size >= 1024 && suffixIndex < suffixes.Length - 1)
            {
                size /= 1024;
                suffixIndex++;
            }

            return $"{size:F2} {suffixes[suffixIndex]}";
        }

        static string FormatBytes(uint bytes)
        {
            return FormatBytes((ulong)bytes);
        }
    }
}

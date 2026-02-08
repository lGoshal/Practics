using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
namespace Practic_03
{
    internal class Program
    {

        [DllImport("kernel32.dll")]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr hObject);

        [DllImport("psapi.dll")]
        private static extern uint GetModuleFileNameEx(IntPtr hProcess, IntPtr hModule, StringBuilder lpFilename, int nSize);

        [DllImport("psapi.dll")]
        private static extern uint GetModuleBaseName(IntPtr hProcess, IntPtr hModule, StringBuilder lpBaseName, int nSize);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool DuplicateHandle(IntPtr hSourceProcessHandle, IntPtr hSourceHandle,
            IntPtr hTargetProcessHandle, out IntPtr lpTargetHandle, uint dwDesiredAccess, bool bInheritHandle, uint dwOptions);

        private const uint PROCESS_QUERY_INFORMATION = 0x0400;
        private const uint PROCESS_VM_READ = 0x0010;
        private const uint DUPLICATE_SAME_ACCESS = 0x00000002;
        private const int MAX_PATH = 260;

        static void Main(string[] args)
        {
            Console.Title = "Менеджер процессов и модулей";

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЕДЖЕР ПРОЦЕССОВ И МОДУЛЕЙ ===\n");
                Console.WriteLine(
                    "1: Вывести все модули текущего процесса\n" +
                    "2: Получить информацию по имени модуля\n" +
                    "3: Получить информацию по полному имени модуля\n" +
                    "4: Получить информацию по дескриптору модуля\n" +
                    "5: Информация о текущем процессе\n" +
                    "6: Информация о процессах, потоках, модулях\n" +
                    "0: Выход\n"
                );

                Console.Write("Выберите пункт меню: ");
                var input = Console.ReadLine();

                if (input == "0")
                {
                    Console.WriteLine("Выход из программы...");
                    break;
                }

                if (!int.TryParse(input, out int pressedKey))
                {
                    Console.WriteLine("Неверный ввод!");
                    Console.ReadKey();
                    continue;
                }

                switch (pressedKey)
                {
                    case 1:
                        ShowAllModules();
                        break;

                    case 2:
                        GetModuleByName();
                        break;

                    case 3:
                        GetModuleByFullName();
                        break;

                    case 4:
                        GetModuleByHandle();
                        break;

                    case 5:
                        ShowProcessInfo();
                        break;

                    case 6:
                        ShowSystemInfo();
                        break;

                    default:
                        Console.WriteLine("Неверный пункт меню!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }

            static void ShowAllModules()
            {
                try
                {
                    Process currentProcess = Process.GetCurrentProcess();
                    Console.WriteLine($"\n=== МОДУЛИ ПРОЦЕССА: {currentProcess.ProcessName} (ID: {currentProcess.Id}) ===\n");

                    var modules = currentProcess.Modules;
                    foreach (ProcessModule module in modules)
                    {
                        Console.WriteLine($"Имя: {module.ModuleName}");
                        Console.WriteLine($"Полное имя: {module.FileName}");
                        Console.WriteLine($"Дескриптор: {module.BaseAddress.ToInt64():X}");
                        Console.WriteLine($"Размер: {module.ModuleMemorySize} байт");
                        Console.WriteLine("---");
                    }

                    Console.WriteLine($"\nВсего модулей: {modules.Count}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            static void GetModuleByName()
            {
                Console.Write("\nВведите имя модуля (например: kernel32.dll): ");
                string moduleName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(moduleName))
                {
                    Console.WriteLine("Имя модуля не может быть пустым!");
                    return;
                }

                try
                {
                    Process currentProcess = Process.GetCurrentProcess();
                    bool found = false;

                    foreach (ProcessModule module in currentProcess.Modules)
                    {
                        if (module.ModuleName.Equals(moduleName, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("\n=== НАЙДЕННЫЙ МОДУЛЬ ===");
                            Console.WriteLine($"Имя: {module.ModuleName}");
                            Console.WriteLine($"Полное имя: {module.FileName}");
                            Console.WriteLine($"Дескриптор: {module.BaseAddress.ToInt64():X}");
                            Console.WriteLine($"Размер: {module.ModuleMemorySize} байт");
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine($"Модуль с именем '{moduleName}' не найден в текущем процессе.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            static void GetModuleByFullName()
            {
                Console.Write("\nВведите полное имя модуля (путь к файлу): ");
                string fullPath = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(fullPath))
                {
                    Console.WriteLine("Путь не может быть пустым!");
                    return;
                }

                try
                {
                    Process currentProcess = Process.GetCurrentProcess();
                    bool found = false;

                    foreach (ProcessModule module in currentProcess.Modules)
                    {
                        if (module.FileName.Equals(fullPath, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.WriteLine("\n=== НАЙДЕННЫЙ МОДУЛЬ ===");
                            Console.WriteLine($"Имя: {module.ModuleName}");
                            Console.WriteLine($"Полное имя: {module.FileName}");
                            Console.WriteLine($"Дескриптор: {module.BaseAddress.ToInt64():X}");
                            Console.WriteLine($"Размер: {module.ModuleMemorySize} байт");
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine($"Модуль по пути '{fullPath}' не найден в текущем процессе.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            static void GetModuleByHandle()
            {
                Console.Write("\nВведите дескриптор модуля в HEX (например, 7FFA12345678): ");
                string handleStr = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(handleStr))
                {
                    Console.WriteLine("Дескриптор не может быть пустым!");
                    return;
                }

                try
                {
                    IntPtr handle;
                    if (handleStr.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                    {
                        handle = new IntPtr(Convert.ToInt64(handleStr, 16));
                    }
                    else
                    {
                        handle = new IntPtr(Convert.ToInt64(handleStr, 16));
                    }

                    Process currentProcess = Process.GetCurrentProcess();
                    bool found = false;

                    foreach (ProcessModule module in currentProcess.Modules)
                    {
                        if (module.BaseAddress == handle)
                        {
                            Console.WriteLine("\n=== НАЙДЕННЫЙ МОДУЛЬ ===");
                            Console.WriteLine($"Имя: {module.ModuleName}");
                            Console.WriteLine($"Полное имя: {module.FileName}");
                            Console.WriteLine($"Дескриптор: {module.BaseAddress.ToInt64():X}");
                            Console.WriteLine($"Размер: {module.ModuleMemorySize} байт");
                            found = true;
                            break;
                        }
                    }

                    if (!found)
                    {
                        Console.WriteLine($"Модуль с дескриптором 0x{handle.ToInt64():X} не найден в текущем процессе.");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Неверный формат дескриптора! Используйте HEX формат.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            static void ShowProcessInfo()
            {
                try
                {
                    Process currentProcess = Process.GetCurrentProcess();

                    Console.WriteLine("\n=== ИНФОРМАЦИЯ О ТЕКУЩЕМ ПРОЦЕССЕ ===");
                    Console.WriteLine($"Имя процесса: {currentProcess.ProcessName}");
                    Console.WriteLine($"ID процесса: {currentProcess.Id}");
                    Console.WriteLine($"Основной модуль: {currentProcess.MainModule?.FileName ?? "N/A"}");
                    Console.WriteLine($"Время запуска: {currentProcess.StartTime}");
                    Console.WriteLine($"Объем памяти: {currentProcess.WorkingSet64 / 1024} КБ");
                    Console.WriteLine($"Приоритет: {currentProcess.BasePriority}");
                    Console.WriteLine($"Отвечает ли: {currentProcess.Responding}");
                    Console.WriteLine($"Сессия: {currentProcess.SessionId}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }

            static void ShowSystemInfo()
            {
                try
                {
                    Console.WriteLine("\n=== СИСТЕМНАЯ ИНФОРМАЦИЯ ===");

                    Process[] processes = Process.GetProcesses();
                    Console.WriteLine($"\nВсего процессов: {processes.Length}");

                    int totalThreads = 0;
                    int totalModules = 0;

                    var topProcesses = processes
                        .OrderByDescending(p => p.WorkingSet64)
                        .Take(10)
                        .ToArray();

                    Console.WriteLine("\nТоп-10 процессов по использованию памяти:");
                    Console.WriteLine("_____________________________________________________________");
                    Console.WriteLine("│ №   │ Имя процесса             │ ID         │ Память (МБ) |");
                    Console.WriteLine("|_____|__________________________|____________|_____________|");

                    for (int i = 0; i < topProcesses.Length; i++)
                    {
                        var p = topProcesses[i];
                        try
                        {
                            totalThreads += p.Threads.Count;
                            totalModules += p.Modules.Count;

                            Console.WriteLine($"│ {i + 1,-3} │ {p.ProcessName,-24} │ {p.Id,-10} │ {(p.WorkingSet64 / 1024 / 1024),11:F2} │");
                        }
                        catch
                        {

                        }
                    }

                    Console.WriteLine("|_____|__________________________|____________|_____________|");

                    Console.WriteLine("\n=== СТАТИСТИКА ===");
                    Console.WriteLine($"Всего процессов: {processes.Length}");
                    Console.WriteLine($"Всего потоков: {totalThreads}");
                    Console.WriteLine($"Всего модулей: {totalModules}");

                    Console.WriteLine($"\nИнформация о системе:");
                    Console.WriteLine($"Имя компьютера: {Environment.MachineName}");
                    Console.WriteLine($"Пользователь: {Environment.UserName}");
                    Console.WriteLine($"ОС: {Environment.OSVersion}");
                    Console.WriteLine($"Количество ядер: {Environment.ProcessorCount}");
                    Console.WriteLine($"64-битная система: {Environment.Is64BitOperatingSystem}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Practic_10
{
    class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAlloc(
            IntPtr lpAddress,
            UIntPtr dwSize,
            AllocationType flAllocationType,
            MemoryProtection flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualFree(
            IntPtr lpAddress,
            UIntPtr dwSize,
            FreeType dwFreeType);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualQuery(
            IntPtr lpAddress,
            out MEMORY_BASIC_INFORMATION lpBuffer,
            UIntPtr dwLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualProtect(
            IntPtr lpAddress,
            UIntPtr dwSize,
            MemoryProtection flNewProtect,
            out MemoryProtection lpflOldProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern int GetLastError();

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        static extern int FormatMessage(
            FormatMessageFlags dwFlags,
            IntPtr lpSource,
            int dwMessageId,
            int dwLanguageId,
            StringBuilder lpBuffer,
            int nSize,
            IntPtr arguments);

        [DllImport("kernel32.dll")]
        static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool ReadProcessMemory(
            IntPtr hProcess,
            IntPtr lpBaseAddress,
            byte[] lpBuffer,
            UIntPtr nSize,
            out UIntPtr lpNumberOfBytesRead);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool WriteProcessMemory(
            IntPtr hProcess,
            IntPtr lpBaseAddress,
            byte[] lpBuffer,
            UIntPtr nSize,
            out UIntPtr lpNumberOfBytesWritten);

        [DllImport("kernel32.dll")]
        static extern IntPtr GetCurrentProcess();

        [Flags]
        enum FormatMessageFlags : uint
        {
            FORMAT_MESSAGE_ALLOCATE_BUFFER = 0x00000100,
            FORMAT_MESSAGE_IGNORE_INSERTS = 0x00000200,
            FORMAT_MESSAGE_FROM_SYSTEM = 0x00001000,
            FORMAT_MESSAGE_ARGUMENT_ARRAY = 0x00002000,
            FORMAT_MESSAGE_FROM_HMODULE = 0x00000800,
            FORMAT_MESSAGE_FROM_STRING = 0x00000400
        }

        [Flags]
        enum AllocationType : uint
        {
            COMMIT = 0x1000,
            RESERVE = 0x2000,
            RESET = 0x80000,
            LARGE_PAGES = 0x20000000,
            PHYSICAL = 0x400000,
            TOP_DOWN = 0x100000,
            WRITE_WATCH = 0x200000
        }

        [Flags]
        enum MemoryProtection : uint
        {
            EXECUTE = 0x10,
            EXECUTE_READ = 0x20,
            EXECUTE_READWRITE = 0x40,
            EXECUTE_WRITECOPY = 0x80,
            NOACCESS = 0x01,
            READONLY = 0x02,
            READWRITE = 0x04,
            WRITECOPY = 0x08,
            GUARD_Modifierflag = 0x100,
            NOCACHE_Modifierflag = 0x200,
            WRITECOMBINE_Modifierflag = 0x400
        }

        [Flags]
        enum FreeType : uint
        {
            MEM_DECOMMIT = 0x4000,
            MEM_RELEASE = 0x8000
        }

        [StructLayout(LayoutKind.Sequential)]
        struct SYSTEM_INFO
        {
            public ushort wProcessorArchitecture;
            public ushort wReserved;
            public uint dwPageSize;
            public IntPtr lpMinimumApplicationAddress;
            public IntPtr lpMaximumApplicationAddress;
            public IntPtr dwActiveProcessorMask;
            public uint dwNumberOfProcessors;
            public uint dwProcessorType;
            public uint dwAllocationGranularity;
            public ushort wProcessorLevel;
            public ushort wProcessorRevision;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct MEMORY_BASIC_INFORMATION
        {
            public IntPtr BaseAddress;
            public IntPtr AllocationBase;
            public uint AllocationProtect;
            public UIntPtr RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
        }

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== РАБОТА С ВИРТУАЛЬНОЙ ПАМЯТЬЮ С ОБРАБОТКОЙ ОШИБОК ===\n");

            IntPtr regionAddress = IntPtr.Zero;
            ulong pageSize = 0;

            try
            {
                GetSystemInfo(out SYSTEM_INFO sysInfo);
                pageSize = sysInfo.dwPageSize;
                UIntPtr regionSize = (UIntPtr)pageSize;

                Console.WriteLine($"Размер страницы памяти: {pageSize} байт\n");

                Console.WriteLine("1. Резерв региона памяти в 1 страница...");
                regionAddress = VirtualAlloc(
                    IntPtr.Zero,
                    regionSize,
                    AllocationType.RESERVE | AllocationType.COMMIT,
                    MemoryProtection.READWRITE);

                if (regionAddress == IntPtr.Zero)
                {
                    ShowLastError("VirtualAlloc");
                    return;
                }

                Console.WriteLine($"Регион зарезервирован по адресу: 0x{regionAddress.ToInt64():X16}\n");

                Console.WriteLine("2. Содержимое памяти до заполнения:");
                DisplayMemoryContentSafe(regionAddress, (int)pageSize, 32);

                Console.WriteLine("\n3. Заполняем регион значением 0x7F...");
                FillMemorySafe(regionAddress, (int)pageSize, 0x7F);

                Console.WriteLine("Содержимое памяти после заполнения:");
                DisplayMemoryContentSafe(regionAddress, (int)pageSize, 32);

                Console.WriteLine("\n4. Информацию о регионе памяти...\n");

                MEMORY_BASIC_INFORMATION memInfo;
                bool queryResult = VirtualQuery(
                    regionAddress,
                    out memInfo,
                    (UIntPtr)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION)));

                if (!queryResult)
                {
                    ShowLastError("VirtualQuery");
                }
                else
                {
                    DisplayMemoryInfo(memInfo, pageSize);
                }

                Console.WriteLine("\n5. VirtualProtect...");
                DemonstrateVirtualProtect(regionAddress, regionSize);

                Console.WriteLine("\n6. Попытка чтения защищенной памяти (READONLY)...");
                TestReadProtectedMemory(regionAddress, pageSize);

                Console.WriteLine("\n7. Попытка записи в защищенную память (READONLY)...");
                TestWriteToProtectedMemory(regionAddress, pageSize);

                Console.WriteLine("\n8. Возвращаем права доступа READWRITE...");
                MemoryProtection oldProtect;
                if (!VirtualProtect(regionAddress, regionSize, MemoryProtection.READWRITE, out oldProtect))
                {
                    ShowLastError("VirtualProtect (восстановление)");
                }
                else
                {
                    Console.WriteLine($"Права восстановлены: {DecodeProtectionFlags((uint)oldProtect)} -> READWRITE");
                }

                Console.WriteLine("\n9. Проверяем запись после восстановления прав...");
                byte[] testData = new byte[] { 0xAA, 0xBB, 0xCC, 0xDD };
                if (WriteMemorySafe(regionAddress, testData))
                {
                    Console.WriteLine("Запись успешна!");
                    Console.WriteLine("Проверяем записанные данные:");
                    DisplayMemoryContentSafe(regionAddress, 16, 16);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nНеожиданная ошибка: {ex.Message}");
                Console.WriteLine($"Тип ошибки: {ex.GetType().Name}");
                if (ex.StackTrace != null)
                {
                    Console.WriteLine($"StackTrace: {ex.StackTrace}");
                }
            }
            finally
            {
                if (regionAddress != IntPtr.Zero)
                {
                    Console.WriteLine("\n10. Освобождаем память...");
                    bool freed = VirtualFree(regionAddress, UIntPtr.Zero, FreeType.MEM_RELEASE);
                    if (!freed)
                    {
                        ShowLastError("VirtualFree");
                    }
                    else
                    {
                        Console.WriteLine("Память успешно освобождена.");
                    }
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void DemonstrateVirtualProtect(IntPtr address, UIntPtr size)
        {
            Console.WriteLine("\na) Текущая защита памяти:");
            MEMORY_BASIC_INFORMATION memInfo;
            if (VirtualQuery(address, out memInfo, (UIntPtr)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION))))
            {
                Console.WriteLine($"   {DecodeProtectionFlags(memInfo.Protect)}");
            }

            Console.WriteLine("\nb) Изменяем защиту памяти с READWRITE на READONLY...");

            MemoryProtection oldProtect;
            bool result = VirtualProtect(address, size, MemoryProtection.READONLY, out oldProtect);

            if (!result)
            {
                ShowLastError("VirtualProtect");
                return;
            }

            Console.WriteLine($"VirtualProtect успешно выполнен!");
            Console.WriteLine($"   Старая защита: {DecodeProtectionFlags((uint)oldProtect)}");
            Console.WriteLine($"   Новая защита: {DecodeProtectionFlags((uint)MemoryProtection.READONLY)}");

            Console.WriteLine("\nc) Проверяем новую защиту через VirtualQuery:");
            if (VirtualQuery(address, out memInfo, (UIntPtr)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION))))
            {
                Console.WriteLine($"   {DecodeProtectionFlags(memInfo.Protect)}");
                if (memInfo.Protect == (uint)MemoryProtection.READONLY)
                {
                    Console.WriteLine("   Защита успешно изменена на READONLY!");
                }
            }
            else
            {
                ShowLastError("VirtualQuery (после VirtualProtect)");
            }
        }

        static void TestReadProtectedMemory(IntPtr address, ulong pageSize)
        {
            try
            {
                Console.WriteLine("Попытка прочитать 16 байт из защищенной памяти...");
                byte[] buffer = ReadMemorySafe(address, 16);
                if (buffer != null)
                {
                    Console.Write("Прочитанные данные: ");
                    for (int i = 0; i < Math.Min(buffer.Length, 16); i++)
                    {
                        Console.Write($"{buffer[i]:X2} ");
                    }
                    Console.WriteLine();
                    Console.WriteLine("✓ Чтение из READONLY памяти успешно!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Ошибка чтения: {ex.GetType().Name}: {ex.Message}");
            }
        }

        static void TestWriteToProtectedMemory(IntPtr address, ulong pageSize)
        {
            try
            {
                MEMORY_BASIC_INFORMATION memInfo;
                if (VirtualQuery(address, out memInfo, (UIntPtr)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION))))
                {
                    Console.WriteLine($"Текущая защита: {DecodeProtectionFlags(memInfo.Protect)}");
                }

                byte[] testData = new byte[] { 0xFF };
                Console.WriteLine("Попытка записать байт 0xFF...");

                if (WriteMemorySafe(address, testData))
                {
                    Console.WriteLine("✗ Запись успешна");
                }
                else
                {
                    Console.WriteLine("✓ Запись заблокирована");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✓ AccessViolationException поймана: {ex.Message}");
                Console.WriteLine("  Память защищена от записи!");
            }
        }

        static bool FillMemorySafe(IntPtr address, int size, byte value)
        {
            try
            {
                byte[] data = new byte[size];
                for (int i = 0; i < size; i++)
                {
                    data[i] = value;
                }

                UIntPtr bytesWritten;
                bool result = WriteProcessMemory(
                    GetCurrentProcess(),
                    address,
                    data,
                    (UIntPtr)size,
                    out bytesWritten);

                if (result)
                {
                    Console.WriteLine($"Успешно заполнено {bytesWritten} байт значением 0x{value:X2}");
                    return true;
                }
                else
                {
                    ShowLastError("WriteProcessMemory");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при заполнении памяти: {ex.Message}");
                return false;
            }
        }

        static bool WriteMemorySafe(IntPtr address, byte[] data)
        {
            try
            {
                UIntPtr bytesWritten;
                bool result = WriteProcessMemory(
                    GetCurrentProcess(),
                    address,
                    data,
                    (UIntPtr)data.Length,
                    out bytesWritten);

                if (!result)
                {
                    ShowLastError("WriteProcessMemory");
                }
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в память: {ex.Message}");
                return false;
            }
        }

        static byte[] ReadMemorySafe(IntPtr address, int size)
        {
            try
            {
                byte[] buffer = new byte[size];
                UIntPtr bytesRead;

                bool result = ReadProcessMemory(
                    GetCurrentProcess(),
                    address,
                    buffer,
                    (UIntPtr)size,
                    out bytesRead);

                if (result)
                {
                    return buffer;
                }
                else
                {
                    ShowLastError("ReadProcessMemory");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения из памяти: {ex.Message}");
                return null;
            }
        }

        static void DisplayMemoryContentSafe(IntPtr address, int size, int bytesPerLine)
        {
            try
            {
                byte[] buffer = ReadMemorySafe(address, Math.Min(size, 128));
                if (buffer == null) return;

                int linesToShow = Math.Min(4, (buffer.Length + bytesPerLine - 1) / bytesPerLine);

                for (int line = 0; line < linesToShow; line++)
                {
                    int offset = line * bytesPerLine;
                    int bytesToRead = Math.Min(bytesPerLine, buffer.Length - offset);

                    Console.Write($"0x{(address.ToInt64() + offset):X16}: ");

                    for (int i = 0; i < bytesToRead; i++)
                    {
                        Console.Write($"{buffer[offset + i]:X2} ");
                        if (i == 15) Console.Write(" ");
                    }

                    for (int i = bytesToRead; i < bytesPerLine; i++)
                    {
                        Console.Write("   ");
                        if (i == 15) Console.Write(" ");
                    }

                    Console.Write(" | ");
                    for (int i = 0; i < bytesToRead; i++)
                    {
                        byte b = buffer[offset + i];
                        Console.Write(b >= 32 && b <= 126 ? (char)b : '.');
                    }
                    Console.WriteLine();
                }

                if (size > linesToShow * bytesPerLine)
                {
                    Console.WriteLine($"... и еще {size - (linesToShow * bytesPerLine)} байт");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при отображении памяти: {ex.Message}");
            }
        }

        static void ShowLastError(string functionName)
        {
            int errorCode = GetLastError();
            if (errorCode == 0)
            {
                Console.WriteLine($"Функция {functionName} завершилась без ошибок");
                return;
            }

            string errorMessage = GetErrorMessage(errorCode);

            Console.WriteLine($"\n=== ОШИБКА В ФУНКЦИИ {functionName.ToUpper()} ===");
            Console.WriteLine($"Код ошибки: {errorCode} (0x{errorCode:X8})");
            Console.WriteLine($"Описание: {errorMessage}");

            ShowErrorAdvice(errorCode, functionName);
        }

        static string GetErrorMessage(int errorCode)
        {
            StringBuilder message = new StringBuilder(255);

            int result = FormatMessage(
                FormatMessageFlags.FORMAT_MESSAGE_FROM_SYSTEM |
                FormatMessageFlags.FORMAT_MESSAGE_IGNORE_INSERTS,
                IntPtr.Zero,
                errorCode,
                0,
                message,
                message.Capacity,
                IntPtr.Zero);

            if (result == 0)
            {
                return $"Не удалось получить описание ошибки (код: {errorCode})";
            }

            return message.ToString().Trim();
        }

        static void ShowErrorAdvice(int errorCode, string functionName)
        {
            Console.WriteLine("\nВозможные причины и решения:");

            switch (errorCode)
            {
                case 5:
                    Console.WriteLine("• Отказано в доступе");
                    break;

                case 8:
                    Console.WriteLine("• Недостаточно памяти");
                    break;

                case 87:
                    Console.WriteLine("• Неверный параметр");
                    if (functionName.Contains("Protect"))
                        Console.WriteLine("• Убедитесь, что указаны корректные флаги защиты");
                    break;

                case 487:
                    Console.WriteLine("• Неверный адрес памяти");
                    break;

                case 1450:
                    Console.WriteLine("• Недостаточно системных ресурсов");
                    break;

                case 998:
                    Console.WriteLine("• Нет доступа к указанному адресу памяти");
                    Console.WriteLine("• Возможно, память защищена или освобождена");
                    break;

                default:
                    Console.WriteLine("• Убедитесь, что указаны правильные параметры");
                    break;
            }
        }

        static void DisplayMemoryInfo(MEMORY_BASIC_INFORMATION memInfo, ulong pageSize)
        {
            ulong regionSize = memInfo.RegionSize.ToUInt64();

            Console.WriteLine("=== ИНФОРМАЦИЯ О РЕГИОНЕ ПАМЯТИ ===");
            Console.WriteLine($"BaseAddress:       0x{memInfo.BaseAddress.ToInt64():X16}");
            Console.WriteLine($"AllocationBase:    0x{memInfo.AllocationBase.ToInt64():X16}");
            Console.WriteLine($"RegionSize:        {regionSize} байт");
            Console.WriteLine($"                     ({regionSize / 1024} KB)");

            if (regionSize >= 1024 * 1024)
            {
                Console.WriteLine($"                     ({regionSize / (1024 * 1024)} MB)");
            }

            Console.WriteLine($"\nAllocationProtect: 0x{memInfo.AllocationProtect:X8}");
            Console.WriteLine("                     " + DecodeProtectionFlags(memInfo.AllocationProtect));

            Console.WriteLine($"\nState:             0x{memInfo.State:X8}");

            string stateDescription = "";
            switch (memInfo.State)
            {
                case 0x1000:
                    stateDescription = "MEM_COMMIT - Страницы выделены";
                    break;
                case 0x2000:
                    stateDescription = "MEM_RESERVE - Страницы зарезервированы";
                    break;
                case 0x10000:
                    stateDescription = "MEM_FREE - Страницы свободны";
                    break;
                default:
                    stateDescription = "Неизвестное состояние";
                    break;
            }
            Console.WriteLine($"                     {stateDescription}");

            Console.WriteLine($"\nProtect:           0x{memInfo.Protect:X8}");
            Console.WriteLine("                     " + DecodeProtectionFlags(memInfo.Protect));

            Console.WriteLine($"\nType:              0x{memInfo.Type:X8}");

            string typeDescription = "";
            switch (memInfo.Type)
            {
                case 0x1000000:
                    typeDescription = "MEM_IMAGE - Память отображает файл образа";
                    break;
                case 0x40000:
                    typeDescription = "MEM_MAPPED - Память отображает файл данных";
                    break;
                case 0x20000:
                    typeDescription = "MEM_PRIVATE - Приватная память процесса";
                    break;
                case 0:
                    typeDescription = "0 - Свободная память";
                    break;
                default:
                    typeDescription = "Неизвестный тип";
                    break;
            }
            Console.WriteLine($"                     {typeDescription}");
        }

        static string DecodeProtectionFlags(uint protect)
        {
            StringBuilder sb = new StringBuilder();

            switch (protect & 0xFF)
            {
                case 0x01:
                    sb.Append("PAGE_NOACCESS");
                    break;
                case 0x02:
                    sb.Append("PAGE_READONLY");
                    break;
                case 0x04:
                    sb.Append("PAGE_READWRITE");
                    break;
                case 0x08:
                    sb.Append("PAGE_WRITECOPY");
                    break;
                case 0x10:
                    sb.Append("PAGE_EXECUTE");
                    break;
                case 0x20:
                    sb.Append("PAGE_EXECUTE_READ");
                    break;
                case 0x40:
                    sb.Append("PAGE_EXECUTE_READWRITE");
                    break;
                case 0x80:
                    sb.Append("PAGE_EXECUTE_WRITECOPY");
                    break;
                default:
                    sb.Append($"0x{protect & 0xFF:X2}");
                    break;
            }

            if ((protect & 0x100) != 0) sb.Append(" | PAGE_GUARD");
            if ((protect & 0x200) != 0) sb.Append(" | PAGE_NOCACHE");
            if ((protect & 0x400) != 0) sb.Append(" | PAGE_WRITECOMBINE");

            return sb.ToString();
        }
    }
}

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Practic_09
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

        [DllImport("kernel32.dll")]
        static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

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

        enum AllocationState : uint
        {
            MEM_COMMIT = 0x1000,
            MEM_FREE = 0x10000,
            MEM_RESERVE = 0x2000
        }

        enum MemoryType : uint
        {
            MEM_IMAGE = 0x1000000,
            MEM_MAPPED = 0x40000,
            MEM_PRIVATE = 0x20000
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
            Console.WriteLine("=== РАБОТА С ВИРТУАЛЬНОЙ ПАМЯТЬЮ ===\n");

            GetSystemInfo(out SYSTEM_INFO sysInfo);
            ulong pageSize = sysInfo.dwPageSize;
            UIntPtr regionSize = (UIntPtr)pageSize;

            Console.WriteLine($"Размер страницы памяти: {pageSize} байт\n");

            Console.WriteLine("1.Резерв региона памяти в 1 страницу");
            IntPtr regionAddress = VirtualAlloc(
                IntPtr.Zero,
                regionSize,
                AllocationType.RESERVE | AllocationType.COMMIT,
                MemoryProtection.READWRITE);

            if (regionAddress == IntPtr.Zero)
            {
                int error = Marshal.GetLastWin32Error();
                Console.WriteLine($"Ошибка выделения памяти! Код ошибки: {error}");
                return;
            }

            Console.WriteLine($"Регион зарезервирован по адресу: 0x{regionAddress.ToInt64():X16}\n");

            Console.WriteLine("2. Содержимое памяти до заполнения:");
            DisplayMemoryContent(regionAddress, (int)pageSize, 32);

            Console.WriteLine("\n3. Заполняем регион значением 0x7F...");
            FillMemory(regionAddress, (int)pageSize, 0x7F);

            Console.WriteLine("Содержимое памяти после заполнения:");
            DisplayMemoryContent(regionAddress, (int)pageSize, 32);

            Console.WriteLine("\n4. Информацию о регионе памяти...\n");

            MEMORY_BASIC_INFORMATION memInfo;
            bool queryResult = VirtualQuery(
                regionAddress,
                out memInfo,
                (UIntPtr)Marshal.SizeOf(typeof(MEMORY_BASIC_INFORMATION)));

            if (!queryResult)
            {
                int error = Marshal.GetLastWin32Error();
                Console.WriteLine($"Ошибка VirtualQuery! Код ошибки: {error}");
            }
            else
            {
                DisplayMemoryInfo(memInfo, pageSize);
            }

            Console.WriteLine("\n5. Освобождаем память...");
            bool freed = VirtualFree(regionAddress, UIntPtr.Zero, FreeType.MEM_RELEASE);
            Console.WriteLine($"Память освобождена: {freed}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void FillMemory(IntPtr address, int size, byte value)
        {
            byte[] data = new byte[size];
            for (int i = 0; i < size; i++)
            {
                data[i] = value;
            }
            Marshal.Copy(data, 0, address, size);
        }

        static void DisplayMemoryContent(IntPtr address, int size, int bytesPerLine)
        {
            byte[] buffer = new byte[bytesPerLine];
            int linesToShow = 4;

            for (int line = 0; line < linesToShow && line * bytesPerLine < size; line++)
            {
                int offset = line * bytesPerLine;
                int bytesToRead = Math.Min(bytesPerLine, size - offset);

                Marshal.Copy(new IntPtr(address.ToInt64() + offset), buffer, 0, bytesToRead);

                Console.Write($"0x{(address.ToInt64() + offset):X16}: ");

                for (int i = 0; i < bytesToRead; i++)
                {
                    Console.Write($"{buffer[i]:X2} ");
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
                    byte b = buffer[i];
                    Console.Write(b >= 32 && b <= 126 ? (char)b : '.');
                }
                Console.WriteLine();

                if ((line + 1) * bytesPerLine >= size)
                    break;
            }

            if (size > linesToShow * bytesPerLine)
            {
                Console.WriteLine($"... и еще {size - (linesToShow * bytesPerLine)} байт");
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
                    stateDescription = "MEM_COMMIT - Страницы выделены (commit)";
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
                    typeDescription = "MEM_IMAGE - Память отображает файл образа (EXE, DLL)";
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

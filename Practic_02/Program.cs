using System.Text;
using System.Runtime.InteropServices;
namespace Practic_02
{
    internal class Program
    {

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetComputerName(StringBuilder nameBuffer, ref int bufferSize);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern uint GetVersion();

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetSystemDirectory(StringBuilder buffer, int size);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowsDirectory(StringBuilder buffer, int size);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        public struct OSVERSIONINFOEX
        {
            public int dwOSVersionInfoSize;
            public int dwMajorVersion;
            public int dwMinorVersion;
            public int dwBuildNumber;
            public int dwPlatformId;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szCSDVersion;
            public ushort wServicePackMajor;
            public ushort wServicePackMinor;
            public ushort wSuiteMask;
            public byte wProductType;
            public byte wReserved;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМНАЯ ИНФОРМАЦИЯ ===\n");

            GetComputerNameInfo();

            GetSystemDirectories();

            GetOSVersionInfo();
        }

        static void GetComputerNameInfo()
        {
            try
            {
                int bufferSize = 256;
                StringBuilder nameBuffer = new StringBuilder(bufferSize);
                GetComputerName(nameBuffer, ref bufferSize);
                Console.WriteLine($"Имя компьютера: {nameBuffer.ToString()}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении имени компьютера: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void GetSystemDirectories()
        {
            try
            {
                StringBuilder systemDir = new StringBuilder(256);
                GetSystemDirectory(systemDir, systemDir.Capacity);
                Console.WriteLine($"Системная директория (System32): {systemDir.ToString()}");

                StringBuilder windowsDir = new StringBuilder(256);
                GetWindowsDirectory(windowsDir, windowsDir.Capacity);
                Console.WriteLine($"Директория Windows: {windowsDir.ToString()}");

                Console.WriteLine($"\nДополнительные системные пути:");
                Console.WriteLine($"SystemDirectory: {Environment.SystemDirectory}");
                Console.WriteLine($"Windows Directory: {Environment.GetFolderPath(Environment.SpecialFolder.Windows)}");
                Console.WriteLine($"Program Files: {Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)}");
                Console.WriteLine($"Program Files (x86): {Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении системных директорий: {ex.Message}");
            }
            Console.WriteLine();
        }

        static void GetOSVersionInfo()
        {
            try
            {
                uint version = GetVersion();

                uint majorVersion = version & 0x000000FF;
                uint minorVersion = (version & 0x0000FF00) >> 8;
                uint build = 0;

                if (version < 0x80000000)
                {
                    build = (version & 0xFFFF0000) >> 16;
                }

                Console.WriteLine($"Версия ОС:");
                Console.WriteLine($"  Major: {majorVersion}");
                Console.WriteLine($"  Minor: {minorVersion}");
                Console.WriteLine($"  Build: {build}");

                Console.WriteLine($"\nПолная информация о версии:");
                Console.WriteLine($"  Version: {Environment.OSVersion.Version}");
                Console.WriteLine($"  VersionString: {Environment.OSVersion.VersionString}");
                Console.WriteLine($"  Platform: {Environment.OSVersion.Platform}");

                Console.WriteLine($"\nДополнительная информация:");
                Console.WriteLine($"  64-битная ОС: {Environment.Is64BitOperatingSystem}");
                Console.WriteLine($"  Имя ОС: {GetOSName(majorVersion, minorVersion, build)}");
                Console.WriteLine($"  Service Pack: {Environment.OSVersion.ServicePack}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении версии ОС: {ex.Message}");
            }
        }

        static string GetOSName(uint major, uint minor, uint build)
        {

            if (major == 10 && minor == 0)
            {
                if (build >= 22000) return "Windows 11";
                return "Windows 10";
            }
            else if (major == 6 && minor == 3) return "Windows 8.1";
            else if (major == 6 && minor == 2) return "Windows 8";
            else if (major == 6 && minor == 1) return "Windows 7";
            else if (major == 6 && minor == 0) return "Windows Vista";
            else if (major == 5 && minor == 2) return "Windows Server 2003";
            else if (major == 5 && minor == 1) return "Windows XP";
            else if (major == 5 && minor == 0) return "Windows 2000";

            return "Неизвестная версия Windows";
        }
    }
}
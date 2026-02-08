using System;
using System.Runtime.InteropServices;
using System.Text;

namespace Practic_08
{
    internal class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr VirtualAlloc(IntPtr lpAddress, UIntPtr dwSize,
            uint flAllocationType, uint flProtect);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool VirtualFree(IntPtr lpAddress, UIntPtr dwSize, uint dwFreeType);

        [DllImport("kernel32.dll")]
        static extern void GetSystemInfo(out SYSTEM_INFO lpSystemInfo);

        [StructLayout(LayoutKind.Sequential)]
        struct SYSTEM_INFO
        {
            public uint dwPageSize;
        }

        static void Main(string[] args)
        {
            GetSystemInfo(out SYSTEM_INFO sysInfo);
            uint pageSize = sysInfo.dwPageSize;
            UIntPtr regionSize = (UIntPtr)(pageSize * 2);

            IntPtr region1 = VirtualAlloc(IntPtr.Zero, regionSize,
                0x2000 | 0x1000, 0x04);

            IntPtr region2 = VirtualAlloc(IntPtr.Zero, regionSize,
                0x2000 | 0x1000, 0x04);

            Console.WriteLine("Адрес региона 1: 0x{0:X}", region1.ToInt64());
            Console.WriteLine("Адрес региона 2: 0x{0:X}", region2.ToInt64());

            ZeroMemoryCS(region1, regionSize);

            Console.Write("Введите число (0-127): ");
            byte value = byte.Parse(Console.ReadLine());
            FillMemoryCS(region2, regionSize, value);

            Console.WriteLine("\nРегион 1:");
            PrintMemory(region1, (int)regionSize.ToUInt64());

            Console.WriteLine("\nРегион 2:");
            PrintMemory(region2, (int)regionSize.ToUInt64());

            VirtualFree(region1, UIntPtr.Zero, 0x8000);
            VirtualFree(region2, UIntPtr.Zero, 0x8000);

            Console.ReadKey();
        }

        static void ZeroMemoryCS(IntPtr ptr, UIntPtr size)
        {
            byte[] zeros = new byte[(int)size.ToUInt64()];
            Marshal.Copy(zeros, 0, ptr, zeros.Length);
        }

        static void FillMemoryCS(IntPtr ptr, UIntPtr size, byte value)
        {
            byte[] data = new byte[(int)size.ToUInt64()];
            for (int i = 0; i < data.Length; i++) data[i] = value;
            Marshal.Copy(data, 0, ptr, data.Length);
        }

        static void PrintMemory(IntPtr ptr, int size)
        {
            byte[] buffer = new byte[Math.Min(size, 64)];
            Marshal.Copy(ptr, buffer, 0, buffer.Length);

            for (int i = 0; i < buffer.Length; i++)
            {
                if (i % 16 == 0) Console.Write("\n0x{0:X4}: ", i);
                Console.Write("{0:X2} ", buffer[i]);
            }
            Console.WriteLine();
        }
    }
}

using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Practic_21
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern int GetComputerName(StringBuilder buffer, ref uint size);

        [DllImport("advapi32.dll", SetLastError = true)]
        public static extern bool GetUserName(StringBuilder buffer, ref uint size);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern uint GetWindowsDirectory(StringBuilder buffer, uint size);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern uint GetSystemDirectory(StringBuilder buffer, uint size);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern uint GetTempPath(uint size, StringBuilder buffer);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern void GetSystemInfo(ref SYSTEM_INFO info);

        [DllImport("kernel32.dll")]
        public static extern void GetLocalTime(ref SYSTEMTIME time);

        [DllImport("kernel32.dll")]
        public static extern void GetSystemTime(ref SYSTEMTIME time);

        [DllImport("kernel32.dll")]
        public static extern uint GetTickCount();

        [DllImport("kernel32.dll")]
        public static extern uint GetLastError();

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SystemParametersInfo(uint uiAction, uint uiParam, ref bool pvParam, uint fWinIni);

        [DllImport("user32.dll")]
        public static extern uint GetSysColor(int nIndex);

        [DllImport("user32.dll")]
        public static extern bool SetSysColors(int cElements, int[] lpaElements, uint[] lpaRgbValues);

        [DllImport("kernel32.dll")]
        public static extern bool GetVersionEx(ref OSVERSIONINFOEX osvi);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern bool MessageBeep(uint uType);

        [DllImport("user32.dll")]
        public static extern int ShowCursor(bool bShow);

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEM_INFO
        {
            public ushort processorArchitecture;
            public ushort reserved;
            public uint pageSize;
            public IntPtr minimumApplicationAddress;
            public IntPtr maximumApplicationAddress;
            public IntPtr activeProcessorMask;
            public uint numberOfProcessors;
            public uint processorType;
            public uint allocationGranularity;
            public ushort processorLevel;
            public ushort processorRevision;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SYSTEMTIME
        {
            public ushort Year;
            public ushort Month;
            public ushort DayOfWeek;
            public ushort Day;
            public ushort Hour;
            public ushort Minute;
            public ushort Second;
            public ushort Milliseconds;
        }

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

        private const int SM_CXSCREEN = 0;
        private const int SM_CYSCREEN = 1;
        private const int SM_CXBORDER = 5;
        private const int SM_CYBORDER = 6;
        private const int SM_CYCAPTION = 4;
        private const int SM_CMOUSEBUTTONS = 43;
        private const int SM_MOUSEWHEELPRESENT = 75;
        private const int SM_SWAPBUTTON = 23;
        private const int SM_CYMENU = 15;
        private const int SM_CXMIN = 28;

        private const uint SPI_GETBEEP = 0x0001;
        private const uint SPI_GETDRAGFULLWINDOWS = 0x0026;
        private const uint SPI_GETFILTERKEYS = 0x0032;
        private const uint SPI_GETFONTSMOOTHING = 0x004A;
        private const uint SPI_GETMOUSECLICKLOCK = 0x101E;
        private const uint SPIF_UPDATEINIFILE = 0x01;
        private const uint SPIF_SENDCHANGE = 0x02;

        private const int COLOR_ACTIVECAPTION = 2;
        private const int COLOR_DESKTOP = 1;
        private const int COLOR_WINDOWTEXT = 8;
        private const int COLOR_HIGHLIGHT = 13;
        private const int COLOR_BTNFACE = 15;

        private const int VK_SPACE = 0x20;
        private const int VK_CONTROL = 0x11;
        private const int VK_MENU = 0x12;
        private const int VK_SHIFT = 0x10;
        private const int VK_RETURN = 0x0D;

        private DispatcherTimer keyMonitorTimer;
        private bool isKeyMonitoring = false;

        private Dictionary<int, uint> originalColors = new Dictionary<int, uint>();

        public MainWindow()
        {
            InitializeComponent();

            SaveOriginalColors();

            LoadSystemInfo();

            keyMonitorTimer = new DispatcherTimer();
            keyMonitorTimer.Interval = TimeSpan.FromMilliseconds(100);
            keyMonitorTimer.Tick += KeyMonitorTimer_Tick;
        }

        private void SaveOriginalColors()
        {
            int[] colorIndices = { COLOR_ACTIVECAPTION, COLOR_DESKTOP, COLOR_WINDOWTEXT, COLOR_HIGHLIGHT, COLOR_BTNFACE };

            foreach (int index in colorIndices)
            {
                originalColors[index] = GetSysColor(index);
            }
        }

        private void LoadSystemInfo()
        {
            try
            {
                uint size = 255;
                StringBuilder computerName = new StringBuilder((int)size);
                GetComputerName(computerName, ref size);
                txtComputerName.Text = computerName.ToString();

                size = 255;
                StringBuilder userName = new StringBuilder((int)size);
                GetUserName(userName, ref size);
                txtUserName.Text = userName.ToString();

                OSVERSIONINFOEX osvi = new OSVERSIONINFOEX();
                osvi.dwOSVersionInfoSize = Marshal.SizeOf(typeof(OSVERSIONINFOEX));

                if (GetVersionEx(ref osvi))
                {
                    string osName = GetOSName(osvi.dwMajorVersion, osvi.dwMinorVersion);
                    txtOSVersion.Text = $"{osName} (Build {osvi.dwBuildNumber})";
                }

                SYSTEM_INFO sysInfo = new SYSTEM_INFO();
                GetSystemInfo(ref sysInfo);

                txtOSArchitecture.Text = GetArchitectureName(sysInfo.processorArchitecture);
                txtProcessorCount.Text = sysInfo.numberOfProcessors.ToString();
                txtPageSize.Text = $"{sysInfo.pageSize} байт";

                StringBuilder windowsDir = new StringBuilder(260);
                GetWindowsDirectory(windowsDir, 260);
                txtWindowsDir.Text = windowsDir.ToString();

                StringBuilder systemDir = new StringBuilder(260);
                GetSystemDirectory(systemDir, 260);
                txtSystemDir.Text = systemDir.ToString();

                StringBuilder tempPath = new StringBuilder(260);
                GetTempPath(260, tempPath);
                txtTempPath.Text = tempPath.ToString();

                txtCurrentDir.Text = Directory.GetCurrentDirectory();

                UpdateTimeInfo();

                LoadSystemMetrics();

                LoadSystemParameters();

                LoadSystemColors();

                UpdateLastError();

                UpdateTickCountDetail();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке информации: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetOSName(int major, int minor)
        {
            return (major, minor) switch
            {
                (10, 0) => "Windows 10/11",
                (6, 3) => "Windows 8.1",
                (6, 2) => "Windows 8",
                (6, 1) => "Windows 7",
                (6, 0) => "Windows Vista",
                (5, 2) => "Windows Server 2003",
                (5, 1) => "Windows XP",
                (5, 0) => "Windows 2000",
                _ => $"Windows {major}.{minor}"
            };
        }

        private string GetArchitectureName(ushort architecture)
        {
            return architecture switch
            {
                0 => "x86",
                9 => "x64 (AMD or Intel)",
                5 => "ARM",
                12 => "ARM64",
                6 => "Intel Itanium-based",
                _ => $"Неизвестно ({architecture})"
            };
        }

        private void UpdateTimeInfo()
        {
            SYSTEMTIME localTime = new SYSTEMTIME();
            GetLocalTime(ref localTime);
            txtLocalTime.Text = $"{localTime.Hour:D2}:{localTime.Minute:D2}:{localTime.Second:D2}.{localTime.Milliseconds:D3}";

            SYSTEMTIME systemTime = new SYSTEMTIME();
            GetSystemTime(ref systemTime);
            txtSystemTime.Text = $"{systemTime.Hour:D2}:{systemTime.Minute:D2}:{systemTime.Second:D2}.{systemTime.Milliseconds:D3}";

            uint tickCount = GetTickCount();
            TimeSpan uptime = TimeSpan.FromMilliseconds(tickCount);
            txtTickCount.Text = $"{uptime.Days} дней, {uptime.Hours} часов, {uptime.Minutes} минут, {uptime.Seconds} секунд";

            TimeZoneInfo localZone = TimeZoneInfo.Local;
            txtTimeZone.Text = $"{localZone.DisplayName} (UTC{localZone.BaseUtcOffset.Hours:+0;-0})";
        }

        private void LoadSystemMetrics()
        {
            int screenWidth = GetSystemMetrics(SM_CXSCREEN);
            int screenHeight = GetSystemMetrics(SM_CYSCREEN);
            txtScreenResolution.Text = $"{screenWidth} x {screenHeight} пикселей";

            int borderWidth = GetSystemMetrics(SM_CXBORDER);
            int borderHeight = GetSystemMetrics(SM_CYBORDER);
            txtBorderSize.Text = $"{borderWidth} x {borderHeight} пикселей";

            txtCaptionHeight.Text = $"{GetSystemMetrics(SM_CYCAPTION)} пикселей";

            txtMouseButtons.Text = $"{GetSystemMetrics(SM_CMOUSEBUTTONS)} кнопки";

            bool hasMouseWheel = GetSystemMetrics(SM_MOUSEWHEELPRESENT) != 0;
            txtMouseWheel.Text = hasMouseWheel ? "Да" : "Нет";

            bool mouseSwapped = GetSystemMetrics(SM_SWAPBUTTON) != 0;
            txtMouseSwap.Text = mouseSwapped ? "Да (для левшей)" : "Нет";

            txtMenuHeight.Text = $"{GetSystemMetrics(SM_CYMENU)} пикселей";

            txtMinWindowWidth.Text = $"{GetSystemMetrics(SM_CXMIN)} пикселей";
        }

        private void LoadSystemParameters()
        {
            bool beepEnabled = false;
            SystemParametersInfo(SPI_GETBEEP, 0, ref beepEnabled, 0);
            txtBeepEnabled.Text = beepEnabled ? "Включены" : "Выключены";

            bool dragFullWindows = false;
            SystemParametersInfo(SPI_GETDRAGFULLWINDOWS, 0, ref dragFullWindows, 0);
            txtDragFullWindows.Text = dragFullWindows ? "Включено" : "Выключено";

            bool filterKeys = false;
            SystemParametersInfo(SPI_GETFILTERKEYS, 0, ref filterKeys, 0);
            txtFilterKeys.Text = filterKeys ? "Включена" : "Выключена";

            bool fontSmoothing = false;
            SystemParametersInfo(SPI_GETFONTSMOOTHING, 0, ref fontSmoothing, 0);
            txtFontSmoothing.Text = fontSmoothing ? "Включено" : "Выключено";

            txtDoubleClickTime.Text = "500 мс (по умолчанию)";
        }

        private void LoadSystemColors()
        {
            UpdateColorDisplay(COLOR_ACTIVECAPTION, colorActiveCaption, txtActiveCaptionColor);
            UpdateColorDisplay(COLOR_DESKTOP, colorDesktop, txtDesktopColor);
            UpdateColorDisplay(COLOR_WINDOWTEXT, colorWindowText, txtWindowTextColor);
            UpdateColorDisplay(COLOR_HIGHLIGHT, colorHighlight, txtHighlightColor);
            UpdateColorDisplay(COLOR_BTNFACE, colorBtnFace, txtBtnFaceColor);
        }

        private void UpdateColorDisplay(int colorIndex, Border colorDisplay, TextBlock colorText)
        {
            uint colorValue = GetSysColor(colorIndex);

            byte r = (byte)(colorValue & 0xFF);
            byte g = (byte)((colorValue >> 8) & 0xFF);
            byte b = (byte)((colorValue >> 16) & 0xFF);

            Color color = Color.FromRgb(r, g, b);
            colorDisplay.Background = new SolidColorBrush(color);
            colorText.Text = $"RGB({r}, {g}, {b})";
        }

        private void UpdateLastError()
        {
            uint lastError = GetLastError();
            txtLastError.Text = $"Код: 0x{lastError:X8} ({lastError})";
        }

        private void UpdateTickCountDetail()
        {
            uint tickCount = GetTickCount();
            txtTickCountDetail.Text = $"{tickCount:N0} мс ({TimeSpan.FromMilliseconds(tickCount).TotalDays:F2} дней)";
        }
        private void btnChangeActiveCaption_Click(object sender, RoutedEventArgs e)
        {
            ChangeSystemColor(COLOR_ACTIVECAPTION, colorActiveCaption, txtActiveCaptionColor);
        }

        private void btnChangeDesktop_Click(object sender, RoutedEventArgs e)
        {
            ChangeSystemColor(COLOR_DESKTOP, colorDesktop, txtDesktopColor);
        }

        private void btnChangeWindowText_Click(object sender, RoutedEventArgs e)
        {
            ChangeSystemColor(COLOR_WINDOWTEXT, colorWindowText, txtWindowTextColor);
        }

        private void btnChangeHighlight_Click(object sender, RoutedEventArgs e)
        {
            ChangeSystemColor(COLOR_HIGHLIGHT, colorHighlight, txtHighlightColor);
        }

        private void btnChangeBtnFace_Click(object sender, RoutedEventArgs e)
        {
            ChangeSystemColor(COLOR_BTNFACE, colorBtnFace, txtBtnFaceColor);
        }

        private void ChangeSystemColor(int colorIndex, Border colorDisplay, TextBlock colorText)
        {
            try
            {
                Random rand = new Random();
                byte r = (byte)rand.Next(256);
                byte g = (byte)rand.Next(256);
                byte b = (byte)rand.Next(256);

                uint colorValue = (uint)(r | (g << 8) | (b << 16));

                int[] elements = { colorIndex };
                uint[] colors = { colorValue };

                bool success = SetSysColors(1, elements, colors);

                if (success)
                {
                    UpdateColorDisplay(colorIndex, colorDisplay, colorText);

                    MessageBox.Show($"Цвет успешно изменен на RGB({r}, {g}, {b})",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Не удалось изменить цвет", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при изменении цвета: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnResetColors_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                List<int> elements = new List<int>();
                List<uint> colors = new List<uint>();

                foreach (var kvp in originalColors)
                {
                    elements.Add(kvp.Key);
                    colors.Add(kvp.Value);
                }

                bool success = SetSysColors(elements.Count, elements.ToArray(), colors.ToArray());

                if (success)
                {
                    LoadSystemColors();

                    MessageBox.Show("Все цвета сброшены к оригинальным значениям",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Не удалось сбросить цвета", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сбросе цветов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSaveColors_Click(object sender, RoutedEventArgs e)
        {
            SaveOriginalColors();
            MessageBox.Show("Текущие цвета сохранены как оригинальные",
                "Сохранено", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        private void btnGetLastError_Click(object sender, RoutedEventArgs e)
        {
            UpdateLastError();
        }

        private void btnUpdateTickCount_Click(object sender, RoutedEventArgs e)
        {
            UpdateTickCountDetail();
        }

        private void btnStartKeyMonitor_Click(object sender, RoutedEventArgs e)
        {
            if (!isKeyMonitoring)
            {
                isKeyMonitoring = true;
                keyMonitorTimer.Start();
                btnStartKeyMonitor.Content = "Остановить мониторинг";
            }
            else
            {
                isKeyMonitoring = false;
                keyMonitorTimer.Stop();
                btnStartKeyMonitor.Content = "Запустить мониторинг";
            }
        }

        private void KeyMonitorTimer_Tick(object sender, EventArgs e)
        {
            chkSpace.IsChecked = (GetAsyncKeyState(VK_SPACE) & 0x8000) != 0;
            chkCtrl.IsChecked = (GetAsyncKeyState(VK_CONTROL) & 0x8000) != 0;
            chkAlt.IsChecked = (GetAsyncKeyState(VK_MENU) & 0x8000) != 0;
            chkShift.IsChecked = (GetAsyncKeyState(VK_SHIFT) & 0x8000) != 0;
            chkEnter.IsChecked = (GetAsyncKeyState(VK_RETURN) & 0x8000) != 0;
        }

        private void btnBeepOk_Click(object sender, RoutedEventArgs e)
        {
            MessageBeep(0);
        }

        private void btnBeepError_Click(object sender, RoutedEventArgs e)
        {
            MessageBeep(0x10);
        }

        private void btnBeepQuestion_Click(object sender, RoutedEventArgs e)
        {
            MessageBeep(0x20);
        }

        private void btnShowCursor_Click(object sender, RoutedEventArgs e)
        {
            int count = ShowCursor(true);
            txtCursorCount.Text = $"Счетчик курсора: {count}";
        }

        private void btnHideCursor_Click(object sender, RoutedEventArgs e)
        {
            int count = ShowCursor(false);
            txtCursorCount.Text = $"Счетчик курсора: {count}";
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSystemInfo();
            MessageBox.Show("Информация обновлена", "Обновлено",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void btnSaveToFile_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string fileName = $"system_info_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                StringBuilder sb = new StringBuilder();

                sb.AppendLine("=== СИСТЕМНАЯ ИНФОРМАЦИЯ ===");
                sb.AppendLine($"Дата создания: {DateTime.Now}");
                sb.AppendLine();

                sb.AppendLine("1. ОСНОВНАЯ ИНФОРМАЦИЯ:");
                sb.AppendLine($"   Имя компьютера: {txtComputerName.Text}");
                sb.AppendLine($"   Имя пользователя: {txtUserName.Text}");
                sb.AppendLine($"   Версия ОС: {txtOSVersion.Text}");
                sb.AppendLine($"   Архитектура: {txtOSArchitecture.Text}");
                sb.AppendLine($"   Процессоры: {txtProcessorCount.Text}");
                sb.AppendLine($"   Размер страницы: {txtPageSize.Text}");
                sb.AppendLine();

                sb.AppendLine("2. КАТАЛОГИ:");
                sb.AppendLine($"   Windows: {txtWindowsDir.Text}");
                sb.AppendLine($"   System: {txtSystemDir.Text}");
                sb.AppendLine($"   Temp: {txtTempPath.Text}");
                sb.AppendLine($"   Current: {txtCurrentDir.Text}");
                sb.AppendLine();

                File.WriteAllText(fileName, sb.ToString());

                MessageBox.Show($"Информация сохранена в файл: {fileName}",
                    "Сохранено", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            if (isKeyMonitoring)
            {
                keyMonitorTimer.Stop();
            }

            this.Close();
        }
    }
}
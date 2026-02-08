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

namespace Practic_18
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Semaphore _gasStationSemaphore;
        private List<Car> _cars;
        private List<Pump> _pumps;
        private bool _isRunning = false;
        private Random _random = new Random();
        private DispatcherTimer _timer;

        private const int MAX_PUMPS = 4;
        private const int TOTAL_CARS = 10;

        public MainWindow()
        {
            InitializeComponent();
            InitializeSimulation();
        }

        private void InitializeSimulation()
        {
            _gasStationSemaphore = new Semaphore(MAX_PUMPS, MAX_PUMPS);

            _pumps = new List<Pump>();
            for (int i = 1; i <= MAX_PUMPS; i++)
            {
                _pumps.Add(new Pump
                {
                    Id = i,
                    Name = $"Колонка {i}",
                    Status = "Свободна",
                    StatusColor = Brushes.LightGreen,
                    CarInfo = "",
                    Progress = 0
                });
            }
            PumpsItemsControl.ItemsSource = _pumps;

            _cars = new List<Car>();
            var carModels = new[]
            {
                "Toyota Camry", "Honda Civic", "Ford Focus", "BMW X5",
                "Mercedes C-Class", "Audi A4", "Volkswagen Golf", "Hyundai Sonata",
                "Kia Rio", "Lada Vesta", "Skoda Octavia", "Volvo XC60"
            };

            for (int i = 1; i <= TOTAL_CARS; i++)
            {
                string model = carModels[_random.Next(carModels.Length)];
                _cars.Add(new Car(i, model));
            }

            UpdateQueueDisplay();

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(100);
            _timer.Tick += Timer_Tick;
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < _pumps.Count; i++)
            {
                if (_pumps[i].IsBusy && _pumps[i].Progress < 100)
                {
                    _pumps[i].Progress += 2;
                    if (_pumps[i].Progress >= 100)
                    {
                        _pumps[i].Progress = 100;
                        _pumps[i].Status = "Заправка завершена";
                        _pumps[i].StatusColor = Brushes.LightGreen;
                        _pumps[i].IsBusy = false;

                        _gasStationSemaphore.Release();
                        AddLog($"Машина покинула {_pumps[i].Name}");

                        var pumpId = i;
                        ThreadPool.QueueUserWorkItem(_ =>
                        {
                            Thread.Sleep(1000);
                            Dispatcher.Invoke(() =>
                            {
                                _pumps[pumpId].Status = "Свободна";
                                _pumps[pumpId].StatusColor = Brushes.LightGreen;
                                _pumps[pumpId].CarInfo = "";
                                _pumps[pumpId].Progress = 0;
                            });
                        });
                    }
                }
            }
        }

        private void StartButton_Click(object sender, RoutedEventArgs e)
        {
            if (!_isRunning)
            {
                _isRunning = true;
                StartButton.IsEnabled = false;
                StopButton.IsEnabled = true;

                AddLog("=== СИМУЛЯЦИЯ НАЧАТА ===");

                foreach (var car in _cars)
                {
                    car.Status = "В очереди";
                    ThreadPool.QueueUserWorkItem(StartCarRefueling, car);
                }

                _timer.Start();
                AddLog($"Запущено {TOTAL_CARS} машин. Максимум {MAX_PUMPS} одновременно.");
            }
        }

        private void StopButton_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                _isRunning = false;
                StartButton.IsEnabled = true;
                StopButton.IsEnabled = false;

                _timer.Stop();
                AddLog("=== СИМУЛЯЦИЯ ОСТАНОВЛЕНА ===");
            }
        }

        private void StartCarRefueling(object state)
        {
            var car = (Car)state;

            Dispatcher.Invoke(() =>
            {
                car.Status = "Ожидает заправки";
                UpdateQueueDisplay();
                AddLog($"{car.CarName} ожидает в очереди...");
            });

            bool acquired = _gasStationSemaphore.WaitOne(Timeout.Infinite);

            if (acquired)
            {
                int pumpId = -1;
                lock (_pumps)
                {
                    for (int i = 0; i < _pumps.Count; i++)
                    {
                        if (!_pumps[i].IsBusy)
                        {
                            pumpId = i;
                            _pumps[i].IsBusy = true;
                            _pumps[i].CurrentCar = car;
                            break;
                        }
                    }
                }

                if (pumpId >= 0)
                {
                    Dispatcher.Invoke(() =>
                    {
                        car.Status = $"Заправляется на колонке {pumpId + 1}";
                        UpdateQueueDisplay();

                        _pumps[pumpId].Status = "Заправка...";
                        _pumps[pumpId].StatusColor = Brushes.LightCoral;
                        _pumps[pumpId].CarInfo = car.CarName;
                        _pumps[pumpId].Progress = 0;

                        AddLog($"{car.CarName} начал заправку на {_pumps[pumpId].Name}");
                    });

                    int refuelTime = _random.Next(3000, 7000);
                    Thread.Sleep(100);

                    Dispatcher.Invoke(() =>
                    {
                        car.Status = "Заправлена и уехала";
                        UpdateQueueDisplay();
                    });

                }
            }
        }

        private void UpdateQueueDisplay()
        {
            QueueItemsControl.ItemsSource = null;
            QueueItemsControl.ItemsSource = _cars;
        }

        private void AddLog(string message)
        {
            Dispatcher.Invoke(() =>
            {
                var logEntry = new LogEntry
                {
                    Time = DateTime.Now.ToString("HH:mm:ss"),
                    Message = message
                };

                if (LogListView.Items.Count > 100)
                {
                    LogListView.Items.RemoveAt(0);
                }

                LogListView.Items.Add(logEntry);
                LogListView.ScrollIntoView(logEntry);
            });
        }
    }
    public class Car
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public string CarName => $"Машина {Id} ({Model})";
        public string Status { get; set; } = "В очереди";

        public Car(int id, string model)
        {
            Id = id;
            Model = model;
        }
    }

    public class Pump
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }
        public Brush StatusColor { get; set; }
        public string CarInfo { get; set; }
        public double Progress { get; set; }
        public bool IsBusy { get; set; }
        public Car CurrentCar { get; set; }
    }

    public class LogEntry
    {
        public string Time { get; set; }
        public string Message { get; set; }
    }
}
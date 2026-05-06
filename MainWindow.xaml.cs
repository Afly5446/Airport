using AirportFlightsBaggageSystemWpf.Models;
using AirportFlightsBaggageSystemWpf.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;

namespace AirportFlightsBaggageSystemWpf;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private readonly AirportRepository _repo;

    public event PropertyChangedEventHandler? PropertyChanged;

    public UserSession Session { get; }

    public ObservableCollection<Flight> Flights { get; } = new();
    public ObservableCollection<BaggageItem> BaggageItems { get; } = new();

    private Flight? _selectedFlight;
    public Flight? SelectedFlight
    {
        get => _selectedFlight;
        set
        {
            if (Equals(_selectedFlight, value)) return;
            _selectedFlight = value;
            OnPropertyChanged();
        }
    }

    private string _flightsInfo = "";
    public string FlightsInfo
    {
        get => _flightsInfo;
        set
        {
            if (_flightsInfo == value) return;
            _flightsInfo = value;
            OnPropertyChanged();
        }
    }

    private string _passengerInfo = "";
    public string PassengerInfo
    {
        get => _passengerInfo;
        set
        {
            if (_passengerInfo == value) return;
            _passengerInfo = value;
            OnPropertyChanged();
        }
    }

    private string _baggageInfo = "";
    public string BaggageInfo
    {
        get => _baggageInfo;
        set
        {
            if (_baggageInfo == value) return;
            _baggageInfo = value;
            OnPropertyChanged();
        }
    }

    public MainWindow(AirportRepository repo, UserSession session)
    {
        _repo = repo;
        Session = session;

        InitializeComponent();
        DataContext = this;

        LoadFlights();
    }

    private void LoadFlights()
    {
        try
        {
            Flights.Clear();
            foreach (var f in _repo.ShowFlights())
                Flights.Add(f);
            FlightsInfo = "Рейсы загружены.";
        }
        catch (Exception ex)
        {
            FlightsInfo = "Ошибка загрузки рейсов: " + ex.Message;
        }
    }

    private void RefreshFlights_Click(object sender, RoutedEventArgs e)
    {
        FlightsInfo = "";
        LoadFlights();
    }

    private void SearchFlights_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var q = SearchNumberBox.Text;
            var result = _repo.SearchFlight(q);

            Flights.Clear();
            foreach (var f in result)
                Flights.Add(f);

            FlightsInfo = result.Count == 0 ? "Рейсы не найдены." : $"Найдено: {result.Count}";
        }
        catch (Exception ex)
        {
            FlightsInfo = "Ошибка поиска: " + ex.Message;
        }
    }

    private void AddPassenger_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            PassengerInfo = "";
            var flightNumber = PassengerFlightNumberBox.Text?.Trim() ?? "";
            var fullName = PassengerNameBox.Text?.Trim() ?? "";

            if (flightNumber.Length == 0 || fullName.Length == 0)
            {
                PassengerInfo = "Заполните номер рейса и ФИО пассажира.";
                return;
            }

            var flights = _repo.SearchFlight(flightNumber);
            var flight = flights.Count > 0 ? flights[0] : null;
            if (flight == null)
            {
                PassengerInfo = "Рейс не найден.";
                return;
            }

            _repo.PendingFlightId = flight.FlightId;
            _repo.PendingPassengerFullName = fullName;

            var newPassengerId = _repo.AddPassenger();
            PassengerInfo = $"Пассажир добавлен. ID: {newPassengerId}";
        }
        catch (Exception ex)
        {
            PassengerInfo = "Ошибка добавления: " + ex.Message;
        }
    }

    private void GenerateBaggageReport_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            BaggageInfo = "";
            BaggageItems.Clear();

            var flightNumber = BaggageFlightNumberBox.Text?.Trim() ?? "";
            if (flightNumber.Length == 0)
            {
                BaggageInfo = "Введите номер рейса.";
                return;
            }

            var flights = _repo.SearchFlight(flightNumber);
            var flight = flights.Count > 0 ? flights[0] : null;
            if (flight == null)
            {
                BaggageInfo = "Рейс не найден.";
                return;
            }

            var items = _repo.BaggageReport(flight.FlightId);
            foreach (var item in items)
                BaggageItems.Add(item);

            BaggageInfo = items.Count == 0 ? "Багажа нет." : $"Найдено позиций: {items.Count}";
        }
        catch (Exception ex)
        {
            BaggageInfo = "Ошибка отчёта: " + ex.Message;
        }
    }

    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        _repo.Dispose();
        var login = new LoginWindow();
        login.Show();
        Close();
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}


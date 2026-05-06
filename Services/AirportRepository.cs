using AirportFlightsBaggageSystemWpf.Models;
using System.Data;
using System.Data.SqlClient;

namespace AirportFlightsBaggageSystemWpf.Services;

public sealed class AirportRepository : IDisposable
{
    private readonly string _serverInstance;
    private readonly string _databaseName;

    private SqlConnection? _connection;
    private string? _pendingLoginUsername;
    private string? _pendingLoginPassword;

    public UserSession? CurrentSession { get; private set; }

    // Used by AddPassenger() method without parameters (as required by the assignment).
    public int PendingFlightId { get; set; }
    public string? PendingPassengerFullName { get; set; }

    public AirportRepository(string serverInstance, string databaseName)
    {
        _serverInstance = serverInstance;
        _databaseName = databaseName;
    }

    // ConnectDb(string user, string password) – установление соединения с БД.
    public void ConnectDb(string user, string password)
    {
        _pendingLoginUsername = user;
        _pendingLoginPassword = password;

        var connectionString =
            $"Server={_serverInstance};Database={_databaseName};Integrated Security=True;" +
            "TrustServerCertificate=True;MultipleActiveResultSets=True;";

        _connection = new SqlConnection(connectionString);
        _connection.Open();
        CurrentSession = null;
    }

    // Login() – проверка логина и пароля пользователя (таблица Users).
    public bool Login()
    {
        if (_connection == null) throw new InvalidOperationException("Call ConnectDb() first.");

        var sql = """
                  SELECT Username, Role
                  FROM Users
                  WHERE Username = @username AND Password = @password
                  """;

        using var cmd = new SqlCommand(sql, _connection);
        cmd.Parameters.Add("@username", SqlDbType.NVarChar, 50).Value = _pendingLoginUsername ?? "";
        cmd.Parameters.Add("@password", SqlDbType.NVarChar, 100).Value = _pendingLoginPassword ?? "";

        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return false;

        CurrentSession = new UserSession
        {
            Username = reader["Username"]?.ToString() ?? (_pendingLoginUsername ?? "unknown"),
            Role = reader["Role"]?.ToString()
        };

        return true;
    }

    // ShowFlights() – вывод всех рейсов.
    public List<Flight> ShowFlights()
    {
        if (_connection == null) throw new InvalidOperationException("Call ConnectDb() first.");

        var sql = """
                  SELECT
                    f.flight_id AS FlightId,
                    f.flight_number AS FlightNumber
                  FROM Flight f
                  ORDER BY f.flight_number
                  """;

        using var cmd = new SqlCommand(sql, _connection);
        using var reader = cmd.ExecuteReader();

        var result = new List<Flight>();
        while (reader.Read())
        {
            result.Add(new Flight
            {
                FlightId = Convert.ToInt32(reader["FlightId"]),
                FlightNumber = reader["FlightNumber"]?.ToString() ?? ""
            });
        }

        return result;
    }

    // SearchFlight(string number) – поиск рейса.
    public List<Flight> SearchFlight(string number)
    {
        if (_connection == null) throw new InvalidOperationException("Call ConnectDb() first.");
        number = number?.Trim() ?? "";
        if (number.Length == 0) return ShowFlights();

        var sql = """
                  SELECT
                    f.flight_id AS FlightId,
                    f.flight_number AS FlightNumber
                  FROM Flight f
                  WHERE f.flight_number LIKE '%' + @q + '%'
                  ORDER BY f.flight_number
                  """;

        using var cmd = new SqlCommand(sql, _connection);
        cmd.Parameters.Add("@q", SqlDbType.VarChar, 20).Value = number;

        using var reader = cmd.ExecuteReader();
        var result = new List<Flight>();
        while (reader.Read())
        {
            result.Add(new Flight
            {
                FlightId = Convert.ToInt32(reader["FlightId"]),
                FlightNumber = reader["FlightNumber"]?.ToString() ?? ""
            });
        }

        return result;
    }

    // AddPassenger() – добавление пассажира на рейс.
    public int AddPassenger()
    {
        if (_connection == null) throw new InvalidOperationException("Call ConnectDb() first.");

        if (PendingFlightId <= 0) throw new InvalidOperationException("PendingFlightId must be set before calling AddPassenger().");
        if (string.IsNullOrWhiteSpace(PendingPassengerFullName))
            throw new InvalidOperationException("PendingPassengerFullName must be set before calling AddPassenger().");

        var (lastName, firstName) = SplitName(PendingPassengerFullName!);
        var ticketNumber = GenerateTicketNumber();

        var sql = """
                  INSERT INTO Passenger (last_name, first_name, ticket_number, flight_id)
                  OUTPUT INSERTED.passenger_id
                  VALUES (@lastName, @firstName, @ticketNumber, @flightId)
                  """;

        using var cmd = new SqlCommand(sql, _connection);
        cmd.Parameters.Add("@lastName", SqlDbType.VarChar, 50).Value = lastName;
        cmd.Parameters.Add("@firstName", SqlDbType.VarChar, 50).Value = firstName;
        cmd.Parameters.Add("@ticketNumber", SqlDbType.VarChar, 20).Value = ticketNumber;
        cmd.Parameters.Add("@flightId", SqlDbType.Int).Value = PendingFlightId;

        var idObj = cmd.ExecuteScalar();
        if (idObj == null || idObj == DBNull.Value)
        {
            throw new InvalidOperationException("Failed to insert passenger.");
        }

        return Convert.ToInt32(idObj);
    }

    // BaggageReport(int flightId) – отчёт по багажу.
    public List<BaggageItem> BaggageReport(int flightId)
    {
        if (_connection == null) throw new InvalidOperationException("Call ConnectDb() first.");
        var sql = """
                  SELECT
                    b.baggage_id AS BaggageId,
                    (p.last_name + ' ' + p.first_name) AS PassengerName,
                    b.weight_kg AS WeightKg
                  FROM Baggage b
                  INNER JOIN Passenger p ON p.passenger_id = b.passenger_id
                  WHERE p.flight_id = @flightId
                  ORDER BY b.baggage_id
                  """;

        using var cmd = new SqlCommand(sql, _connection);
        cmd.Parameters.Add("@flightId", SqlDbType.Int).Value = flightId;
        return ReadBaggageItems(cmd);
    }

    private List<BaggageItem> ReadBaggageItems(SqlCommand cmd)
    {
        using var reader = cmd.ExecuteReader();
        var result = new List<BaggageItem>();

        while (reader.Read())
        {
            var item = new BaggageItem
            {
                BaggageId = Convert.ToInt32(reader["BaggageId"]),
                PassengerName = reader["PassengerName"] == DBNull.Value ? null : reader["PassengerName"]?.ToString(),
                WeightKg = reader["WeightKg"] == DBNull.Value ? null : (decimal?)Convert.ToDecimal(reader["WeightKg"]),
                Pieces = null,
                Notes = null
            };
            result.Add(item);
        }

        return result;
    }

    private static (string lastName, string firstName) SplitName(string fullName)
    {
        var parts = fullName
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0) return ("Unknown", "Unknown");
        if (parts.Length == 1) return (parts[0], "Unknown");
        return (parts[0], string.Join(" ", parts.Skip(1)));
    }

    private static string GenerateTicketNumber()
    {
        // 9 digits, fits VARCHAR(20), low collision for training use.
        var now = DateTime.UtcNow.Ticks.ToString();
        return now.Substring(now.Length - 9, 9);
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }
}


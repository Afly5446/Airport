namespace AirportFlightsBaggageSystemWpf.Models;

public sealed class Passenger
{
    public int PassengerId { get; init; }
    public required string FullName { get; init; }
}


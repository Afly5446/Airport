namespace AirportFlightsBaggageSystemWpf.Models;

public sealed class UserSession
{
    public required string Username { get; init; }
    public string? Role { get; init; }
}


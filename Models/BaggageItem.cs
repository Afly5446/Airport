namespace AirportFlightsBaggageSystemWpf.Models;

public sealed class BaggageItem
{
    public int BaggageId { get; init; }
    public string? PassengerName { get; init; }
    public decimal? WeightKg { get; init; }
    public int? Pieces { get; init; }
    public string? Notes { get; init; }
}


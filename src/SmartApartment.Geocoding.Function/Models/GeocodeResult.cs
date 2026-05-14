namespace SmartApartment.Geocoding.Function.Models;

public sealed class GeocodeResult
{
    public string ResponseJson { get; init; } = string.Empty;
    public bool ServedFromCache { get; init; }
}
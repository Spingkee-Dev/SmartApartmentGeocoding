namespace SmartApartment.Geocoding.Function.Interfaces;

public interface IGoogleGeocodingClient
{
    Task<string> GeocodeAsync(string address, CancellationToken cancellationToken);
}
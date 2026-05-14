using SmartApartment.Geocoding.Function.Models;

namespace SmartApartment.Geocoding.Function.Interfaces;

public interface IGeocodingService
{
    Task<GeocodeResult> GetGeocodeAsync(string address, CancellationToken cancellationToken);
}
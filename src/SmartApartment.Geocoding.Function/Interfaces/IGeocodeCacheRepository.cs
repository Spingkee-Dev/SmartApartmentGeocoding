using SmartApartment.Geocoding.Function.Models;

namespace SmartApartment.Geocoding.Function.Interfaces;

public interface IGeocodeCacheRepository
{
    Task<GeocodeCacheItem?> GetAsync(string cacheKey, CancellationToken cancellationToken);
    Task SaveAsync(GeocodeCacheItem item, CancellationToken cancellationToken);
}
namespace SmartApartment.Geocoding.Function.Models;

public sealed class GeocodeCacheItem
{
    public string CacheKey { get; init; } = string.Empty;
    public string Address { get; init; } = string.Empty;
    public string NormalizedAddress { get; init; } = string.Empty;
    public string GoogleResponseJson { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public DateTime ExpiresAtUtc { get; init; }
    public long TtlEpochSeconds { get; init; }
}
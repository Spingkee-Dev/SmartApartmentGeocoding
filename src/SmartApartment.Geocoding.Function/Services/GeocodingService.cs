using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using SmartApartment.Geocoding.Function.Configuration;
using SmartApartment.Geocoding.Function.Interfaces;
using SmartApartment.Geocoding.Function.Models;

namespace SmartApartment.Geocoding.Function.Services;

public sealed class GeocodingService : IGeocodingService
{
    private readonly IGeocodeCacheRepository _cacheRepository;
    private readonly IGoogleGeocodingClient _googleClient;
    private readonly AppOptions _options;
    private readonly ILogger<GeocodingService> _logger;

    public GeocodingService(
        IGeocodeCacheRepository cacheRepository,
        IGoogleGeocodingClient googleClient,
        AppOptions options,
        ILogger<GeocodingService> logger)
    {
        _cacheRepository = cacheRepository;
        _googleClient = googleClient;
        _options = options;
        _logger = logger;
    }

    public async Task<GeocodeResult> GetGeocodeAsync(string address, CancellationToken cancellationToken)
    {
        var normalizedAddress = NormalizeAddress(address);
        var cacheKey = CreateCacheKey(normalizedAddress);

        var cachedItem = await _cacheRepository.GetAsync(cacheKey, cancellationToken);

        if (cachedItem != null && cachedItem.ExpiresAtUtc > DateTime.UtcNow)
        {
            _logger.LogInformation("Cache hit for address.");
            return new GeocodeResult
            {
                ResponseJson = cachedItem.GoogleResponseJson,
                ServedFromCache = true
            };
        }

        if (cachedItem == null)
        {
            _logger.LogInformation("Cache miss for address.");
        }
        else
        {
            _logger.LogInformation("Cache expired for address. Calling Google again.");
        }

        var googleResponseJson = await _googleClient.GeocodeAsync(address, cancellationToken);

        var now = DateTime.UtcNow;
        var expiresAt = now.AddDays(_options.CacheDays);

        var newCacheItem = new GeocodeCacheItem
        {
            CacheKey = cacheKey,
            Address = address,
            NormalizedAddress = normalizedAddress,
            GoogleResponseJson = googleResponseJson,
            CreatedAtUtc = now,
            ExpiresAtUtc = expiresAt,
            TtlEpochSeconds = new DateTimeOffset(expiresAt).ToUnixTimeSeconds()
        };

        await _cacheRepository.SaveAsync(newCacheItem, cancellationToken);

        return new GeocodeResult
        {
            ResponseJson = googleResponseJson,
            ServedFromCache = false
        };
    }

    private static string NormalizeAddress(string address)
    {
        return address.Trim().ToLowerInvariant();
    }

    private static string CreateCacheKey(string normalizedAddress)
    {
        var bytes = Encoding.UTF8.GetBytes(normalizedAddress);
        var hashBytes = SHA256.HashData(bytes);

        return Convert.ToHexString(hashBytes).ToLowerInvariant();
    }
}
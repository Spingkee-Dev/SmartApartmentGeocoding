namespace SmartApartment.Geocoding.Function.Configuration;

public sealed class AppOptions
{
    public string GoogleApiKey { get; init; } = string.Empty;
    public string GoogleGeocodingBaseUrl { get; init; } = "https://maps.googleapis.com/maps/api/geocode/json";
    public string DynamoDbTableName { get; init; } = "GeocodeCache";
    public int CacheDays { get; init; } = 30;
    public bool UseMockGeocoding { get; init; }

    public static AppOptions FromEnvironment()
    {
        var useMockRaw = Environment.GetEnvironmentVariable("USE_MOCK_GEOCODING");
        var useMockGeocoding = string.Equals(useMockRaw, "true", StringComparison.OrdinalIgnoreCase);

        var googleApiKey = Environment.GetEnvironmentVariable("GOOGLE_GEOCODING_API_KEY") ?? string.Empty;
        var tableName = Environment.GetEnvironmentVariable("DYNAMODB_TABLE_NAME") ?? "GeocodeCache";
        var baseUrl = Environment.GetEnvironmentVariable("GOOGLE_GEOCODING_BASE_URL")
                      ?? "https://maps.googleapis.com/maps/api/geocode/json";

        var cacheDaysRaw = Environment.GetEnvironmentVariable("CACHE_DAYS");
        var cacheDays = int.TryParse(cacheDaysRaw, out var parsedCacheDays)
            ? parsedCacheDays
            : 30;

        if (!useMockGeocoding && string.IsNullOrWhiteSpace(googleApiKey))
        {
            throw new InvalidOperationException(
                "GOOGLE_GEOCODING_API_KEY environment variable is required when USE_MOCK_GEOCODING is false.");
        }

        return new AppOptions
        {
            GoogleApiKey = googleApiKey,
            GoogleGeocodingBaseUrl = baseUrl,
            DynamoDbTableName = tableName,
            CacheDays = cacheDays,
            UseMockGeocoding = useMockGeocoding
        };
    }
}
using System.Globalization;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Microsoft.Extensions.Logging;
using SmartApartment.Geocoding.Function.Configuration;
using SmartApartment.Geocoding.Function.Interfaces;
using SmartApartment.Geocoding.Function.Models;

namespace SmartApartment.Geocoding.Function.Repositories;

public sealed class DynamoDbGeocodeCacheRepository : IGeocodeCacheRepository
{
    private readonly IAmazonDynamoDB _dynamoDb;
    private readonly AppOptions _options;
    private readonly ILogger<DynamoDbGeocodeCacheRepository> _logger;

    public DynamoDbGeocodeCacheRepository(
        IAmazonDynamoDB dynamoDb,
        AppOptions options,
        ILogger<DynamoDbGeocodeCacheRepository> logger)
    {
        _dynamoDb = dynamoDb;
        _options = options;
        _logger = logger;
    }

    public async Task<GeocodeCacheItem?> GetAsync(string cacheKey, CancellationToken cancellationToken)
    {
        var request = new GetItemRequest
        {
            TableName = _options.DynamoDbTableName,
            Key = new Dictionary<string, AttributeValue>
            {
                ["CacheKey"] = new AttributeValue { S = cacheKey }
            }
        };

        var response = await _dynamoDb.GetItemAsync(request, cancellationToken);

        if (response.Item == null || response.Item.Count == 0)
        {
            return null;
        }

        var item = response.Item;

        return new GeocodeCacheItem
        {
            CacheKey = item["CacheKey"].S,
            Address = item["Address"].S,
            NormalizedAddress = item["NormalizedAddress"].S,
            GoogleResponseJson = item["GoogleResponseJson"].S,
            CreatedAtUtc = DateTime.Parse(item["CreatedAtUtc"].S, null, DateTimeStyles.RoundtripKind),
            ExpiresAtUtc = DateTime.Parse(item["ExpiresAtUtc"].S, null, DateTimeStyles.RoundtripKind),
            TtlEpochSeconds = long.Parse(item["TtlEpochSeconds"].N)
        };
    }

    public async Task SaveAsync(GeocodeCacheItem item, CancellationToken cancellationToken)
    {
        var request = new PutItemRequest
        {
            TableName = _options.DynamoDbTableName,
            Item = new Dictionary<string, AttributeValue>
            {
                ["CacheKey"] = new AttributeValue { S = item.CacheKey },
                ["Address"] = new AttributeValue { S = item.Address },
                ["NormalizedAddress"] = new AttributeValue { S = item.NormalizedAddress },
                ["GoogleResponseJson"] = new AttributeValue { S = item.GoogleResponseJson },
                ["CreatedAtUtc"] = new AttributeValue { S = item.CreatedAtUtc.ToString("O") },
                ["ExpiresAtUtc"] = new AttributeValue { S = item.ExpiresAtUtc.ToString("O") },
                ["TtlEpochSeconds"] = new AttributeValue { N = item.TtlEpochSeconds.ToString() }
            }
        };

        await _dynamoDb.PutItemAsync(request, cancellationToken);

        _logger.LogInformation("Geocode response saved to DynamoDB cache.");
    }
}
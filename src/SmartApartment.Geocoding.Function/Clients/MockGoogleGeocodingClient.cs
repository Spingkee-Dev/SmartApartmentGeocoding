using System.Text.Json;
using Microsoft.Extensions.Logging;
using SmartApartment.Geocoding.Function.Interfaces;

namespace SmartApartment.Geocoding.Function.Clients;

public sealed class MockGoogleGeocodingClient : IGoogleGeocodingClient
{
    private readonly ILogger<MockGoogleGeocodingClient> _logger;

    public MockGoogleGeocodingClient(ILogger<MockGoogleGeocodingClient> logger)
    {
        _logger = logger;
    }

    public Task<string> GeocodeAsync(string address, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Using mock Google Geocoding provider.");

        var response = new
        {
            results = new[]
            {
                new
                {
                    address_components = new object[]
                    {
                        new
                        {
                            long_name = "70",
                            short_name = "70",
                            types = new[] { "street_number" }
                        },
                        new
                        {
                            long_name = "Vanderbilt Avenue",
                            short_name = "Vanderbilt Ave",
                            types = new[] { "route" }
                        },
                        new
                        {
                            long_name = "New York",
                            short_name = "New York",
                            types = new[] { "locality", "political" }
                        },
                        new
                        {
                            long_name = "New York",
                            short_name = "NY",
                            types = new[] { "administrative_area_level_1", "political" }
                        },
                        new
                        {
                            long_name = "United States",
                            short_name = "US",
                            types = new[] { "country", "political" }
                        },
                        new
                        {
                            long_name = "10017",
                            short_name = "10017",
                            types = new[] { "postal_code" }
                        }
                    },
                    formatted_address = address,
                    geometry = new
                    {
                        location = new
                        {
                            lat = 40.7531823,
                            lng = -73.9776916
                        },
                        location_type = "ROOFTOP",
                        viewport = new
                        {
                            northeast = new
                            {
                                lat = 40.7545312802915,
                                lng = -73.97634261970849
                            },
                            southwest = new
                            {
                                lat = 40.7518333197085,
                                lng = -73.9790405802915
                            }
                        }
                    },
                    place_id = "mock-place-id-smart-apartment-assessment",
                    types = new[] { "street_address" }
                }
            },
            status = "OK",
            provider = "MOCK_GOOGLE_GEOCODING"
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        return Task.FromResult(json);
    }
}
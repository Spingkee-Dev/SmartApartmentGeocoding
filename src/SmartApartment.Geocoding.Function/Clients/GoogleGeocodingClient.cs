using Microsoft.Extensions.Logging;
using SmartApartment.Geocoding.Function.Configuration;
using SmartApartment.Geocoding.Function.Interfaces;

namespace SmartApartment.Geocoding.Function.Clients;

public sealed class GoogleGeocodingClient : IGoogleGeocodingClient
{
    private readonly HttpClient _httpClient;
    private readonly AppOptions _options;
    private readonly ILogger<GoogleGeocodingClient> _logger;

    public GoogleGeocodingClient(
        HttpClient httpClient,
        AppOptions options,
        ILogger<GoogleGeocodingClient> logger)
    {
        _httpClient = httpClient;
        _options = options;
        _logger = logger;
    }

    public async Task<string> GeocodeAsync(string address, CancellationToken cancellationToken)
    {
        var encodedAddress = Uri.EscapeDataString(address);

        var url =
            $"{_options.GoogleGeocodingBaseUrl}?address={encodedAddress}&key={Uri.EscapeDataString(_options.GoogleApiKey)}";

        _logger.LogInformation("Calling Google Geocoding API for address.");

        using var response = await _httpClient.GetAsync(url, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError(
                "Google Geocoding API failed. StatusCode: {StatusCode}. Body: {Body}",
                response.StatusCode,
                responseBody);

            throw new HttpRequestException("Google Geocoding API request failed.");
        }

        return responseBody;
    }
}
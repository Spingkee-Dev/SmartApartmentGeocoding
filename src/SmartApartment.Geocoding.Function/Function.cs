using System.Net;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Microsoft.Extensions.Logging;
using SmartApartment.Geocoding.Function.Interfaces;

namespace SmartApartment.Geocoding.Function;

public sealed class Function
{
    private readonly IGeocodingService _geocodingService;
    private readonly ILogger<Function> _logger;

    public Function(
        IGeocodingService geocodingService,
        ILogger<Function> logger)
    {
        _geocodingService = geocodingService;
        _logger = logger;
    }

    public async Task<APIGatewayProxyResponse> FunctionHandlerAsync(
        APIGatewayProxyRequest request,
        ILambdaContext context)
    {
        try
        {
            if (request.QueryStringParameters == null ||
                !request.QueryStringParameters.TryGetValue("address", out var address) ||
                string.IsNullOrWhiteSpace(address))
            {
                return CreateJsonResponse(
                    HttpStatusCode.BadRequest,
                    "{\"error\":\"Address query parameter is required.\"}");
            }

            _logger.LogInformation("Processing geocode request.");

            var result = await _geocodingService.GetGeocodeAsync(address, CancellationToken.None);

            var response = CreateJsonResponse(HttpStatusCode.OK, result.ResponseJson);
            response.Headers["X-Cache"] = result.ServedFromCache ? "HIT" : "MISS";

            return response;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Provider request failed.");

            return CreateJsonResponse(
                HttpStatusCode.BadGateway,
                "{\"error\":\"Unable to retrieve geocoding data from provider.\"}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while processing request.");

            return CreateJsonResponse(
                HttpStatusCode.InternalServerError,
                "{\"error\":\"Unexpected server error.\"}");
        }
    }

    private static APIGatewayProxyResponse CreateJsonResponse(HttpStatusCode statusCode, string body)
    {
        return new APIGatewayProxyResponse
        {
            StatusCode = (int)statusCode,
            Body = body,
            Headers = new Dictionary<string, string>
            {
                ["Content-Type"] = "application/json"
            }
        };
    }
}
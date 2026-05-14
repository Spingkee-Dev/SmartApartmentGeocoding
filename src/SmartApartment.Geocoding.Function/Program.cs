using Amazon.DynamoDBv2;
using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.Lambda.RuntimeSupport;
using Amazon.Lambda.Serialization.SystemTextJson;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SmartApartment.Geocoding.Function;
using SmartApartment.Geocoding.Function.Clients;
using SmartApartment.Geocoding.Function.Configuration;
using SmartApartment.Geocoding.Function.Interfaces;
using SmartApartment.Geocoding.Function.Repositories;
using SmartApartment.Geocoding.Function.Services;

var services = new ServiceCollection();

services.AddLogging(builder =>
{
    builder.AddConsole();
    builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
});

var options = AppOptions.FromEnvironment();

services.AddSingleton(options);
services.AddSingleton<IAmazonDynamoDB, AmazonDynamoDBClient>();

if (options.UseMockGeocoding)
{
    services.AddSingleton<IGoogleGeocodingClient, MockGoogleGeocodingClient>();
}
else
{
    services.AddHttpClient<IGoogleGeocodingClient, GoogleGeocodingClient>();
}

services.AddSingleton<IGeocodeCacheRepository, DynamoDbGeocodeCacheRepository>();
services.AddSingleton<IGeocodingService, GeocodingService>();
services.AddSingleton<Function>();

var serviceProvider = services.BuildServiceProvider();

var function = serviceProvider.GetRequiredService<Function>();

Func<APIGatewayProxyRequest, ILambdaContext, Task<APIGatewayProxyResponse>> handler =
    function.FunctionHandlerAsync;

await LambdaBootstrapBuilder
    .Create(handler, new DefaultLambdaJsonSerializer())
    .Build()
    .RunAsync();
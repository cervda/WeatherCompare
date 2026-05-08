using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WeatherCompare.Core;
using WeatherCompare.Infrastructure;
using WeatherCompare.UI;

// Build host with dependency injection container
var services = new ServiceCollection();

// Configure logging
services.AddLogging(builder =>
{
    builder
        .SetMinimumLevel(LogLevel.Warning)
        .AddConsole();
});

// Register HTTP client with timeout
services.AddHttpClient<OpenMeteoProvider>()
    .ConfigureHttpClient(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(10);
    });

services.AddHttpClient<OpenMeteoGeocodingService>()
    .ConfigureHttpClient(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(10);
    });

// Register weather providers
services.AddSingleton<IWeatherProvider>(sp =>
    new OpenMeteoProvider(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(OpenMeteoProvider)),
        sp.GetRequiredService<ILogger<OpenMeteoProvider>>()
    )
);

services.AddSingleton<ILocationGeocodingService>(sp =>
    new OpenMeteoGeocodingService(
        sp.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(OpenMeteoGeocodingService)),
        sp.GetRequiredService<ILogger<OpenMeteoGeocodingService>>()
    )
);

// Register factory and services
services.AddSingleton<IWeatherProviderFactory, WeatherProviderFactory>();
services.AddScoped<IWeatherService, WeatherService>();
services.AddScoped<ConsoleMenu>();

var serviceProvider = services.BuildServiceProvider();

// Run the application
try
{
    var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Starting WeatherCompare application");

    var menu = serviceProvider.GetRequiredService<ConsoleMenu>();
    await menu.RunAsync();

    logger.LogInformation("Application completed successfully");
}
catch (Exception ex)
{
    var logger = serviceProvider.GetRequiredService<ILogger<Program>>();
    logger.LogCritical(ex, "Application crashed");
    Console.WriteLine($"\n✗ Critical error: {ex.Message}");
    Environment.Exit(1);
}
finally
{
    await serviceProvider.DisposeAsync();
}


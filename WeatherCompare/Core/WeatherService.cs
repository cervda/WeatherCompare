namespace WeatherCompare.Core;

using Microsoft.Extensions.Logging;
using WeatherCompare.Infrastructure;
using WeatherCompare.Objects;

/// <summary>
/// Weather service implementation.
/// Orchestrates weather data fetching, comparison, and aggregation.
/// Demonstrates proper async/await patterns and exception handling.
/// </summary>
public class WeatherService : IWeatherService
{
    private readonly IWeatherProviderFactory _providerFactory;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(IWeatherProviderFactory providerFactory, ILogger<WeatherService> logger)
    {
        _providerFactory = providerFactory ?? throw new ArgumentNullException(nameof(providerFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<IReadOnlyList<Weather>> FetchWeatherAsync(Location location, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Fetching weather for {Location}", location);
        var providers = _providerFactory.GetAllProviders();

        if (providers.Count == 0)
        {
            _logger.LogWarning("No weather providers configured");
            throw new InvalidOperationException("No weather providers are configured");
        }

        // Fetch weather from all providers in parallel
        var tasks = providers
            .Select(p => FetchFromProviderAsync(p, location, cancellationToken))
            .ToList();

        try
        {
            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "One or more providers failed to fetch weather for {Location}", location);
            // Don't rethrow - we want partial results if some providers fail
        }

        // Extract successful results
        var results = new List<Weather>();
        for (int i = 0; i < tasks.Count; i++)
        {
            if (tasks[i].IsCompletedSuccessfully)
            {
                var result = tasks[i].Result;
                if (result is not null)
                {
                    results.Add(result);
                }
            }
        }

        if (results.Count == 0)
        {
            _logger.LogError("Failed to fetch weather from any provider for {Location}", location);
            throw new WeatherFetchException($"Could not fetch weather data from any provider for {location}");
        }

        _logger.LogInformation("Successfully fetched weather from {Count} providers for {Location}", results.Count, location);
        return results.AsReadOnly();
    }

    public async Task<WeatherComparison> CompareWeatherAsync(Location location, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Comparing weather for {Location}", location);

        var weatherData = await FetchWeatherAsync(location, cancellationToken);

        return new WeatherComparison
        {
            Location = location,
            WeatherData = weatherData,
            ComparedAt = DateTime.UtcNow
        };
    }

    public async Task<CityWeatherComparison> CompareCitiesAsync(Location firstLocation, Location secondLocation, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(firstLocation);
        ArgumentNullException.ThrowIfNull(secondLocation);

        _logger.LogInformation("Comparing weather between {FirstLocation} and {SecondLocation}", firstLocation, secondLocation);

        var firstTask = FetchRepresentativeWeatherAsync(firstLocation, cancellationToken);
        var secondTask = FetchRepresentativeWeatherAsync(secondLocation, cancellationToken);

        await Task.WhenAll(firstTask, secondTask);

        return new CityWeatherComparison
        {
            FirstLocation = firstLocation,
            SecondLocation = secondLocation,
            FirstWeather = await firstTask,
            SecondWeather = await secondTask,
            ComparedAt = DateTime.UtcNow
        };
    }

    public async Task<IReadOnlyList<ApiStatus>> CheckProvidersStatusAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Checking weather providers status");
        var providers = _providerFactory.GetAllProviders();

        // Check all providers in parallel
        var tasks = providers
            .Select(p => p.CheckStatusAsync(cancellationToken))
            .ToList();

        try
        {
            var statuses = await Task.WhenAll(tasks);
            _logger.LogInformation("Successfully checked status of {Count} providers", statuses.Length);
            return statuses.AsReadOnly();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking providers status");
            throw new WeatherFetchException("Failed to check provider status", ex);
        }
    }

    private async Task<Weather?> FetchFromProviderAsync(IWeatherProvider provider, Location location, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogDebug("Fetching from provider: {Provider}", provider.Name);
            return await provider.GetWeatherAsync(location, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Request to {Provider} was cancelled", provider.Name);
            return null;
        }
        catch (WeatherFetchException ex)
        {
            _logger.LogWarning(ex, "Provider {Provider} failed to fetch data", provider.Name);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error from provider {Provider}", provider.Name);
            return null;
        }
    }

    private async Task<Weather> FetchRepresentativeWeatherAsync(Location location, CancellationToken cancellationToken)
    {
        var weatherData = await FetchWeatherAsync(location, cancellationToken);
        var weather = weatherData.FirstOrDefault();

        if (weather is null)
        {
            throw new WeatherFetchException($"Could not fetch weather data for {location}");
        }

        return weather;
    }
}

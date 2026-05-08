namespace WeatherCompare.Infrastructure;

using WeatherCompare.Objects;

/// <summary>
/// Interface for weather data providers. Implements Strategy pattern for extensibility.
/// </summary>
public interface IWeatherProvider
{
    /// <summary>
    /// Gets the name of the weather provider.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Asynchronously retrieves weather data for a specific location.
    /// </summary>
    /// <param name="location">The location to fetch weather for.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>Weather data from this provider, or null if not available.</returns>
    Task<Weather?> GetWeatherAsync(Location location, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously checks if the provider is currently available.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>Status information for this API.</returns>
    Task<ApiStatus> CheckStatusAsync(CancellationToken cancellationToken = default);
}

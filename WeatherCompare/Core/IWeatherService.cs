namespace WeatherCompare.Core;

using WeatherCompare.Objects;

/// <summary>
/// Interface for weather service operations.
/// Defines contracts for fetching and comparing weather data.
/// Follows Interface Segregation Principle (ISP).
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// Asynchronously fetches weather data for a location from all available providers.
    /// </summary>
    /// <param name="location">The location to fetch weather for.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A collection of weather data from all providers.</returns>
    Task<IReadOnlyList<Weather>> FetchWeatherAsync(Location location, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously compares weather data from all providers for a location.
    /// </summary>
    /// <param name="location">The location to compare weather for.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>Aggregated comparison data.</returns>
    Task<WeatherComparison> CompareWeatherAsync(Location location, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously compares weather between two different cities.
    /// </summary>
    /// <param name="firstLocation">First city.</param>
    /// <param name="secondLocation">Second city.</param>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>Direct comparison between the two cities.</returns>
    Task<CityWeatherComparison> CompareCitiesAsync(Location firstLocation, Location secondLocation, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously checks the status of all weather providers in parallel.
    /// </summary>
    /// <param name="cancellationToken">Token to cancel the operation.</param>
    /// <returns>A collection of provider statuses.</returns>
    Task<IReadOnlyList<ApiStatus>> CheckProvidersStatusAsync(CancellationToken cancellationToken = default);
}

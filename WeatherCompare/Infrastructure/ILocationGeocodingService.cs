using WeatherCompare.Objects;

namespace WeatherCompare.Infrastructure;

/// <summary>
/// Resolves city and country input to geographic coordinates.
/// </summary>
public interface ILocationGeocodingService
{
    Task<Location?> ResolveAsync(string city, string countryCode, CancellationToken cancellationToken = default);
}
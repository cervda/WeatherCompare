namespace WeatherCompare.Infrastructure;

/// <summary>
/// Factory for creating weather provider instances.
/// Implements Factory pattern for centralized provider creation and configuration.
/// </summary>
public interface IWeatherProviderFactory
{
    /// <summary>
    /// Gets all registered weather providers.
    /// </summary>
    IReadOnlyList<IWeatherProvider> GetAllProviders();

    /// <summary>
    /// Gets a specific weather provider by name.
    /// </summary>
    IWeatherProvider? GetProvider(string name);
}

/// <summary>
/// Default implementation of weather provider factory using dependency injection.
/// </summary>
public class WeatherProviderFactory : IWeatherProviderFactory
{
    private readonly IReadOnlyList<IWeatherProvider> _providers;

    public WeatherProviderFactory(IEnumerable<IWeatherProvider> providers)
    {
        _providers = providers.ToList().AsReadOnly();
    }

    public IReadOnlyList<IWeatherProvider> GetAllProviders() => _providers;

    public IWeatherProvider? GetProvider(string name) =>
        _providers.FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}

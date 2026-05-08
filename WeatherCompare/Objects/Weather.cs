namespace WeatherCompare.Objects;

/// <summary>
/// Represents weather information from a specific provider.
/// </summary>
public class Weather
{
    public required Location Location { get; init; }
    public required string ProviderName { get; init; }
    public required double TemperatureCelsius { get; init; }
    public required double FeelsLikeCelsius { get; init; }
    public required int HumidityPercent { get; init; }
    public required double PressureHPa { get; init; }
    public required double WindSpeedMS { get; init; }
    public required string Description { get; init; }
    public required DateTime FetchedAt { get; init; }
    public int? CloudCoveragePercent { get; init; }
    public double? UVIndex { get; init; }

    /// <summary>
    /// Gets the age of the weather data in minutes.
    /// </summary>
    public double AgeMinutes => (DateTime.UtcNow - FetchedAt).TotalMinutes;

    /// <summary>
    /// Gets heat index (apparent temperature) using Steadman's formula.
    /// </summary>
    public double GetHeatIndex()
    {
        // Simplified heat index calculation
        double t = TemperatureCelsius;
        int rh = HumidityPercent;

        if (t < 27)
            return t;

        return -42.379
            + (2.04901523 * t)
            + (10.14333127 * rh)
            - (0.22475541 * t * rh)
            - (0.00683783 * t * t)
            - (0.05481717 * rh * rh)
            + (0.00122874 * t * t * rh)
            + (0.00085282 * t * rh * rh)
            - (0.00000199 * t * t * rh * rh);
    }

    public override string ToString()
    {
        return $"[{ProviderName}] {Location}: {TemperatureCelsius}°C, {Description} (feels {FeelsLikeCelsius}°C), Humidity: {HumidityPercent}%";
    }
}

namespace WeatherCompare.Objects;

/// <summary>
/// Represents a comparison result of weather data from multiple providers.
/// </summary>
public class WeatherComparison
{
    public required Location Location { get; init; }
    public required IReadOnlyList<Weather> WeatherData { get; init; }
    public required DateTime ComparedAt { get; init; }

    /// <summary>
    /// Gets the average temperature from all providers.
    /// </summary>
    public double AverageTemperature =>
        WeatherData.Count > 0
            ? WeatherData.Average(w => w.TemperatureCelsius)
            : 0;

    /// <summary>
    /// Gets the minimum temperature from all providers.
    /// </summary>
    public double MinTemperature =>
        WeatherData.Count > 0
            ? WeatherData.Min(w => w.TemperatureCelsius)
            : 0;

    /// <summary>
    /// Gets the maximum temperature from all providers.
    /// </summary>
    public double MaxTemperature =>
        WeatherData.Count > 0
            ? WeatherData.Max(w => w.TemperatureCelsius)
            : 0;

    /// <summary>
    /// Gets the temperature standard deviation across providers.
    /// </summary>
    public double TemperatureStandardDeviation
    {
        get
        {
            if (WeatherData.Count <= 1) return 0;

            double avg = AverageTemperature;
            double sumOfSquares = WeatherData.Sum(w => Math.Pow(w.TemperatureCelsius - avg, 2));
            return Math.Sqrt(sumOfSquares / WeatherData.Count);
        }
    }

    /// <summary>
    /// Gets the average relative humidity from all providers.
    /// </summary>
    public double AverageHumidity =>
        WeatherData.Count > 0
            ? WeatherData.Average(w => w.HumidityPercent)
            : 0;

    /// <summary>
    /// Gets the average wind speed from all providers.
    /// </summary>
    public double AverageWindSpeed =>
        WeatherData.Count > 0
            ? WeatherData.Average(w => w.WindSpeedMS)
            : 0;

    /// <summary>
    /// Finds the provider with the most reliable (middle) temperature reading.
    /// </summary>
    public Weather? GetMostConsensualReading()
    {
        if (WeatherData.Count == 0) return null;
        if (WeatherData.Count == 1) return WeatherData[0];

        var sorted = WeatherData.OrderBy(w => w.TemperatureCelsius).ToList();
        return sorted[sorted.Count / 2]; // Median reading
    }

    /// <summary>
    /// Gets outlier providers (those significantly different from consensus).
    /// </summary>
    public IEnumerable<(Weather weather, double deviation)> GetOutliers(double standardDeviationThreshold = 1.5)
    {
        double avg = AverageTemperature;
        double stdDev = TemperatureStandardDeviation;

        return WeatherData
            .Select(w => (w, Math.Abs(w.TemperatureCelsius - avg)))
            .Where(x => x.Item2 > stdDev * standardDeviationThreshold);
    }
}

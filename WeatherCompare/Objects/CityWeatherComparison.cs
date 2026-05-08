namespace WeatherCompare.Objects;

/// <summary>
/// Represents a direct comparison between two cities.
/// </summary>
public class CityWeatherComparison
{
    public required Location FirstLocation { get; init; }
    public required Location SecondLocation { get; init; }
    public required Weather FirstWeather { get; init; }
    public required Weather SecondWeather { get; init; }
    public required DateTime ComparedAt { get; init; }

    public double TemperatureDifferenceCelsius => FirstWeather.TemperatureCelsius - SecondWeather.TemperatureCelsius;

    public double AbsoluteTemperatureDifferenceCelsius => Math.Abs(TemperatureDifferenceCelsius);

    public double HumidityDifferencePercent => FirstWeather.HumidityPercent - SecondWeather.HumidityPercent;

    public double WindSpeedDifferenceMs => FirstWeather.WindSpeedMS - SecondWeather.WindSpeedMS;

    public double PressureDifferenceHPa => FirstWeather.PressureHPa - SecondWeather.PressureHPa;

    public string TemperatureRelation => TemperatureDifferenceCelsius switch
    {
        > 0 => $"{FirstLocation} is warmer by {AbsoluteTemperatureDifferenceCelsius:F1}°C",
        < 0 => $"{SecondLocation} is warmer by {AbsoluteTemperatureDifferenceCelsius:F1}°C",
        _ => "Both cities have the same temperature"
    };

    public string HumidityRelation => HumidityDifferencePercent switch
    {
        > 0 => $"{FirstLocation} is more humid by {Math.Abs(HumidityDifferencePercent):F0}%",
        < 0 => $"{SecondLocation} is more humid by {Math.Abs(HumidityDifferencePercent):F0}%",
        _ => "Both cities have the same humidity"
    };
}
namespace WeatherCompare.Infrastructure;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using WeatherCompare.Objects;

/// <summary>
/// Open-Meteo free weather API provider (no API key required).
/// Demonstrates proper async/await usage and exception handling.
/// </summary>
public class OpenMeteoProvider : IWeatherProvider
{
    private const string BaseUrl = "https://api.open-meteo.com/v1";
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenMeteoProvider> _logger;

    public string Name => "Open-Meteo";

    public OpenMeteoProvider(HttpClient httpClient, ILogger<OpenMeteoProvider> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Weather?> GetWeatherAsync(Location location, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Fetching weather from Open-Meteo for {Location}", location);

            // Build URL with query parameters - use InvariantCulture for correct decimal formatting
            var url = $"{BaseUrl}/forecast?latitude={location.Latitude.ToString("F4", System.Globalization.CultureInfo.InvariantCulture)}&longitude={location.Longitude.ToString("F4", System.Globalization.CultureInfo.InvariantCulture)}" +
                      "&current=temperature_2m,relative_humidity_2m,apparent_temperature,weather_code,pressure_msl,weather_code,cloud_cover,wind_speed_10m";

            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            var root = doc.RootElement;
            var current = root.GetProperty("current");

            string description = GetWeatherDescription(current.GetProperty("weather_code").GetInt32());
            double windSpeed = current.GetProperty("wind_speed_10m").GetDouble() / 3.6; // Convert km/h to m/s

            return new Weather
            {
                Location = location,
                ProviderName = Name,
                TemperatureCelsius = current.GetProperty("temperature_2m").GetDouble(),
                FeelsLikeCelsius = current.GetProperty("apparent_temperature").GetDouble(),
                HumidityPercent = current.GetProperty("relative_humidity_2m").GetInt32(),
                PressureHPa = current.GetProperty("pressure_msl").GetDouble(),
                WindSpeedMS = windSpeed,
                Description = description,
                FetchedAt = DateTime.UtcNow,
                CloudCoveragePercent = current.GetProperty("cloud_cover").GetInt32()
            };
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error fetching weather from Open-Meteo for {Location}", location);
            throw new WeatherFetchException($"Failed to fetch data from {Name}", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON parsing error from Open-Meteo for {Location}", location);
            throw new WeatherFetchException($"Invalid response format from {Name}", ex);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Request to Open-Meteo was cancelled for {Location}", location);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error fetching weather from Open-Meteo for {Location}", location);
            throw new WeatherFetchException($"Unexpected error from {Name}: {ex.Message}", ex);
        }
    }

    public async Task<ApiStatus> CheckStatusAsync(CancellationToken cancellationToken = default)
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/forecast?latitude=0&longitude=0&current=temperature_2m",
                cancellationToken);
            stopwatch.Stop();

            return new ApiStatus
            {
                ProviderName = Name,
                IsAvailable = response.IsSuccessStatusCode,
                StatusMessage = response.IsSuccessStatusCode ? "API is operational" : $"HTTP {response.StatusCode}",
                CheckedAt = DateTime.UtcNow,
                ResponseTimeMs = stopwatch.Elapsed.TotalMilliseconds
            };
        }
        catch (Exception ex)
        {
            stopwatch.Stop();
            _logger.LogWarning(ex, "Status check failed for {Provider}", Name);
            return new ApiStatus
            {
                ProviderName = Name,
                IsAvailable = false,
                StatusMessage = $"Error: {ex.Message}",
                CheckedAt = DateTime.UtcNow,
                ResponseTimeMs = stopwatch.Elapsed.TotalMilliseconds
            };
        }
    }

    private static string GetWeatherDescription(int weatherCode)
    {
        // WMO Weather interpretation codes
        return weatherCode switch
        {
            0 => "Clear sky",
            1 or 2 => "Mostly clear",
            3 => "Overcast",
            45 or 48 => "Foggy",
            51 or 53 or 55 => "Drizzle",
            61 or 63 or 65 => "Rain",
            71 or 73 or 75 => "Snow",
            77 => "Snow grains",
            80 or 81 or 82 => "Rain showers",
            85 or 86 => "Snow showers",
            95 or 96 or 99 => "Thunderstorm",
            _ => "Unknown"
        };
    }
}

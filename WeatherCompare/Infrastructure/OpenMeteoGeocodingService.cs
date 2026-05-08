using System.Text.Json;
using Microsoft.Extensions.Logging;
using WeatherCompare.Objects;

namespace WeatherCompare.Infrastructure;

/// <summary>
/// Resolves locations using Open-Meteo Geocoding API.
/// </summary>
public class OpenMeteoGeocodingService : ILocationGeocodingService
{
    private const string BaseUrl = "https://geocoding-api.open-meteo.com/v1";
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenMeteoGeocodingService> _logger;

    public OpenMeteoGeocodingService(HttpClient httpClient, ILogger<OpenMeteoGeocodingService> logger)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Location?> ResolveAsync(string city, string countryCode, CancellationToken cancellationToken = default)
    {
        try
        {
            string normalizedCity = city.Trim();
            string normalizedCountryCode = countryCode.Trim().ToUpperInvariant();

            _logger.LogInformation("Resolving location for {City}, {CountryCode}", normalizedCity, normalizedCountryCode);

            string url = $"{BaseUrl}/search?name={Uri.EscapeDataString(normalizedCity)}&count=10&language=en&format=json";
            using var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
            {
                return null;
            }

            foreach (var result in results.EnumerateArray())
            {
                string? resultCountryCode = result.TryGetProperty("country_code", out var countryCodeElement)
                    ? countryCodeElement.GetString()
                    : null;

                if (!string.IsNullOrWhiteSpace(resultCountryCode) &&
                    resultCountryCode.Equals(normalizedCountryCode, StringComparison.OrdinalIgnoreCase))
                {
                    return CreateLocation(normalizedCity, normalizedCountryCode, result);
                }
            }

            var firstMatch = results.EnumerateArray().FirstOrDefault();
            return firstMatch.ValueKind == JsonValueKind.Object
                ? CreateLocation(normalizedCity, normalizedCountryCode, firstMatch)
                : null;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP error resolving location for {City}, {CountryCode}", city, countryCode);
            throw new WeatherFetchException($"Failed to resolve location for {city}, {countryCode}", ex);
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "JSON parsing error resolving location for {City}, {CountryCode}", city, countryCode);
            throw new WeatherFetchException($"Invalid geocoding response for {city}, {countryCode}", ex);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Location resolution was cancelled for {City}, {CountryCode}", city, countryCode);
            throw;
        }
    }

    private static Location CreateLocation(string city, string countryCode, JsonElement result)
    {
        return new Location
        {
            City = result.TryGetProperty("name", out var nameElement) && !string.IsNullOrWhiteSpace(nameElement.GetString())
                ? nameElement.GetString()!
                : city,
            Country = countryCode,
            Latitude = result.GetProperty("latitude").GetDouble(),
            Longitude = result.GetProperty("longitude").GetDouble()
        };
    }
}
namespace WeatherCompare.UI;

using Microsoft.Extensions.Logging;
using WeatherCompare.Core;
using WeatherCompare.Infrastructure;
using WeatherCompare.Objects;

/// <summary>
/// Console-based user interface for weather comparison application.
/// Handles user input, displays results, and manages application flow.
/// </summary>
public class ConsoleMenu
{
    private readonly IWeatherService _weatherService;
    private readonly ILocationGeocodingService _locationGeocodingService;
    private readonly ILogger<ConsoleMenu> _logger;

    public ConsoleMenu(IWeatherService weatherService, ILocationGeocodingService locationGeocodingService, ILogger<ConsoleMenu> logger)
    {
        _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
        _locationGeocodingService = locationGeocodingService ?? throw new ArgumentNullException(nameof(locationGeocodingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Displays the main menu and handles user input.
    /// </summary>
    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        bool running = true;

        while (running && !cancellationToken.IsCancellationRequested)
        {
            ShowMainMenu();
            string? choice = Console.ReadLine()?.Trim();

            running = await HandleMenuChoiceAsync(choice, cancellationToken);
        }

        Console.WriteLine("\nGoodbye!");
    }

    private void ShowMainMenu()
    {
        Console.WriteLine("\nWeatherCompare");
        Console.WriteLine("1 - Check external APIs status");
        Console.WriteLine("2 - Compare weather between two cities");
        Console.WriteLine("3 - Exit");
        Console.Write("Enter your choice (1-3): ");
    }

    private async Task<bool> HandleMenuChoiceAsync(string? choice, CancellationToken cancellationToken)
    {
        try
        {
            return choice switch
            {
                "1" => await CheckApiStatusAsync(cancellationToken),
                "2" => await CompareWeatherAsync(cancellationToken),
                "3" => false,
                _ => InvalidChoice()
            };
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Operation was cancelled by user");
            Console.WriteLine("\nOperation cancelled.");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in menu handler");
            Console.WriteLine($"\n✗ Error: {ex.Message}");
            return true;
        }
    }

    private bool InvalidChoice()
    {
        Console.WriteLine("\n✗ Invalid choice. Please enter 1, 2, or 3.");
        return true;
    }

    private async Task<bool> CheckApiStatusAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("\nChecking API provider status...\n");

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(30)); // 30 second timeout

            var statuses = await _weatherService.CheckProvidersStatusAsync(cts.Token);

            Console.WriteLine($"Status Report ({DateTime.Now:g})\n");
            foreach (var status in statuses)
            {
                Console.WriteLine(status);
            }

            int available = statuses.Count(s => s.IsAvailable);
            Console.WriteLine($"\n✓ {available}/{statuses.Count} provider available");

            return true;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("✗ Status check timed out (30 seconds)");
            return true;
        }
    }

    private async Task<bool> CompareWeatherAsync(CancellationToken cancellationToken)
    {
        Location? firstLocation = await PromptForLocationAsync("first", cancellationToken);
        if (firstLocation is null)
            return true;

        Location? secondLocation = await PromptForLocationAsync("second", cancellationToken);
        if (secondLocation is null)
            return true;

        if (firstLocation.Equals(secondLocation))
        {
            Console.WriteLine("✗ Please choose two different cities.");
            return true;
        }

        Console.WriteLine("\nFetching weather data for both cities...\n");

        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(30)); // 30 second timeout

            var comparison = await _weatherService.CompareCitiesAsync(firstLocation, secondLocation, cts.Token);

            DisplayCityComparisonResults(comparison);
            return true;
        }
        catch (WeatherFetchException ex)
        {
            Console.WriteLine($"✗ Weather fetch failed: {ex.Message}");
            _logger.LogError(ex, "Weather fetch error");
            return true;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("✗ Weather fetch timed out (30 seconds)");
            return true;
        }
    }

    private async Task<Location?> PromptForLocationAsync(string ordinal, CancellationToken cancellationToken)
    {
        Console.Write($"Enter {ordinal} city name: ");
        string? city = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(city))
        {
            Console.WriteLine("✗ City name cannot be empty");
            return null;
        }

        Console.Write($"Enter {ordinal} country code (e.g., US, CZ): ");
        string? country = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(country))
        {
            Console.WriteLine("✗ Country code cannot be empty");
            return null;
        }

        var location = await _locationGeocodingService.ResolveAsync(city, country, cancellationToken);
        if (location is null)
        {
            Console.WriteLine("✗ City not found. Please try again.");
            return null;
        }

        return location;
    }

    private static void DisplayCityComparisonResults(CityWeatherComparison comparison)
    {
        Console.WriteLine($"Weather Comparison: {comparison.FirstLocation} vs {comparison.SecondLocation}");
        Console.WriteLine($"Compared at: {comparison.ComparedAt:g}\n");

        Console.WriteLine("City 1:");
        Console.WriteLine(new string('-', 100));
        Console.WriteLine($"  {comparison.FirstWeather}");

        Console.WriteLine("\nCity 2:");
        Console.WriteLine(new string('-', 100));
        Console.WriteLine($"  {comparison.SecondWeather}");

        Console.WriteLine("\n" + new string('=', 100));
        Console.WriteLine("Direct Comparison:");
        Console.WriteLine(new string('=', 100));
        Console.WriteLine(comparison.TemperatureRelation);
        Console.WriteLine(comparison.HumidityRelation);
        Console.WriteLine($"Temperature Difference: {comparison.TemperatureDifferenceCelsius:+0.0;-0.0;0.0}°C");
        Console.WriteLine($"Humidity Difference: {comparison.HumidityDifferencePercent:+0;-0;0}%");
        Console.WriteLine($"Wind Speed Difference: {comparison.WindSpeedDifferenceMs:+0.00;-0.00;0.00} m/s");
        Console.WriteLine($"Pressure Difference: {comparison.PressureDifferenceHPa:+0.0;-0.0;0.0} hPa");

        var warmerCity = comparison.TemperatureDifferenceCelsius switch
        {
            > 0 => comparison.FirstLocation,
            < 0 => comparison.SecondLocation,
            _ => null
        };

        if (warmerCity is not null)
        {
            Console.WriteLine($"Warmer city: {warmerCity}");
        }

        Console.WriteLine();
    }
}
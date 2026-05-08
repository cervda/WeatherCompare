namespace WeatherCompare.Objects;

/// <summary>
/// Represents the status of an external weather API provider.
/// </summary>
public class ApiStatus
{
    public required string ProviderName { get; init; }
    public required bool IsAvailable { get; init; }
    public required string StatusMessage { get; init; }
    public required DateTime CheckedAt { get; init; }
    public double? ResponseTimeMs { get; init; }

    public override string ToString()
    {
        string status = IsAvailable ? "✓ AVAILABLE" : "✗ UNAVAILABLE";
        string responseTime = ResponseTimeMs.HasValue ? $" ({ResponseTimeMs:F0}ms)" : "";
        return $"{status} - {ProviderName}{responseTime}: {StatusMessage}";
    }
}

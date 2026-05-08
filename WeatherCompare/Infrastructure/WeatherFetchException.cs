namespace WeatherCompare.Infrastructure;

/// <summary>
/// Custom exception for weather fetching operations.
/// Provides clear separation of weather-specific errors from other exceptions.
/// </summary>
public class WeatherFetchException : Exception
{
    public WeatherFetchException(string message) : base(message) { }

    public WeatherFetchException(string message, Exception innerException)
        : base(message, innerException) { }
}

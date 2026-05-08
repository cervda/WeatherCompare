namespace WeatherCompare.Objects;

/// <summary>
/// Represents a geographic location for weather data.
/// </summary>
public class Location
{
    public required string City { get; init; }
    public required string Country { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }

    public override string ToString() => $"{City}, {Country}";
    
    public override bool Equals(object? obj)
    {
        if (obj is not Location other) return false;
        return City.Equals(other.City, StringComparison.OrdinalIgnoreCase) &&
               Country.Equals(other.Country, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode() => HashCode.Combine(City.ToLower(), Country.ToLower());
}

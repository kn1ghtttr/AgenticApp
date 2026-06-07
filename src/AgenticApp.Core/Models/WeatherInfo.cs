namespace AgenticApp.Core.Models;

/// <summary>
/// Weather information used by agent tools.
/// </summary>
public class WeatherInfo
{
    public required string City { get; set; }
    public double Temperature { get; set; }
    public string? Condition { get; set; }
    public int Humidity { get; set; }
    public double WindSpeed { get; set; }
    public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;
}

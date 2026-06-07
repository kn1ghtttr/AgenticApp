using AgenticApp.Core.Models;
using AgenticApp.Core.Services;

namespace AgenticApp.Infrastructure.Services;

/// <summary>
/// Mock implementation of the weather service for the demo.
/// Replace it with a real API in production (OpenWeatherMap, WeatherAPI, and so on).
/// </summary>
public class MockWeatherService : IWeatherService
{
    private static readonly string[] Conditions = ["Sunny", "Cloudy", "Rainy", "Partly Cloudy", "Snowy", "Windy"];
    private static readonly Random Random = new();

    public Task<WeatherInfo> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(new WeatherInfo
        {
            City = city,
            Temperature = Random.Next(-10, 35),
            Condition = Conditions[Random.Next(Conditions.Length)],
            Humidity = Random.Next(30, 90),
            WindSpeed = Random.Next(0, 30),
            RetrievedAt = DateTime.UtcNow
        });
    }

    public Task<List<WeatherInfo>> GetForecastAsync(string city, int days, CancellationToken cancellationToken = default)
    {
        days = Math.Clamp(days, 1, 7);
        var forecast = new List<WeatherInfo>();

        for (var i = 1; i <= days; i++)
        {
            forecast.Add(new WeatherInfo
            {
                City = city,
                Temperature = Random.Next(-10, 35),
                Condition = Conditions[Random.Next(Conditions.Length)],
                Humidity = Random.Next(30, 90),
                WindSpeed = Random.Next(0, 30),
                RetrievedAt = DateTime.UtcNow.AddDays(i)
            });
        }

        return Task.FromResult(forecast);
    }
}

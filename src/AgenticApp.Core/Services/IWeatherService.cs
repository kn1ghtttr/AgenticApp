using AgenticApp.Core.Models;

namespace AgenticApp.Core.Services;

/// <summary>
/// Service for retrieving weather data.
/// </summary>
public interface IWeatherService
{
    Task<WeatherInfo> GetCurrentWeatherAsync(string city, CancellationToken cancellationToken = default);
    Task<List<WeatherInfo>> GetForecastAsync(string city, int days, CancellationToken cancellationToken = default);
}

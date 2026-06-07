using System.ComponentModel;
using System.Diagnostics;
using AgenticApp.Core.Models;
using AgenticApp.Core.Services;
using Microsoft.Extensions.Logging;

namespace AgenticApp.Infrastructure.Tools;

/// <summary>
/// Weather-related tools used by the agent when handling requests.
/// </summary>
public class WeatherTools
{
    private readonly IWeatherService _weatherService;
    private readonly ILogger<WeatherTools> _logger;

    public WeatherTools(IWeatherService weatherService, ILogger<WeatherTools> logger)
    {
        _weatherService = weatherService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the current weather for the specified city.
    /// The LLM uses the description to understand when to call this method.
    /// </summary>
    [Description("Gets the current weather conditions (temperature, humidity, wind) for a specified city.")]
    public async Task<WeatherInfo> GetCurrentWeather(
        [Description("The city name, e.g. 'Moscow', 'New York', 'London'")] 
        string city,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Agent tool called: GetCurrentWeather for {City}", city);
        
        var stopwatch = Stopwatch.StartNew();
        var result = await _weatherService.GetCurrentWeatherAsync(city, cancellationToken);
        stopwatch.Stop();
        
        _logger.LogInformation("Weather retrieved in {ElapsedMs}ms", stopwatch.ElapsedMilliseconds);
        return result;
    }

    /// <summary>
    /// Gets the weather forecast for several days.
    /// </summary>
    [Description("Gets weather forecast for the next N days (1-7) for a specified city.")]
    public async Task<List<WeatherInfo>> GetWeatherForecast(
        [Description("The city name, e.g. 'Moscow', 'New York'")]
        string city,
        [Description("Number of days to forecast (1-7), default is 3")]
        int days = 3,
        CancellationToken cancellationToken = default)
    {
        days = Math.Clamp(days, 1, 7);
        _logger.LogInformation("Agent tool called: GetWeatherForecast for {City}, {Days} days", city, days);
        
        return await _weatherService.GetForecastAsync(city, days, cancellationToken);
    }

    /// <summary>
    /// Compares weather across multiple cities at once.
    /// </summary>
    [Description("Compares current weather between multiple cities. Returns formatted comparison.")]
    public async Task<string> CompareWeather(
        [Description("Comma-separated list of cities, e.g. 'Moscow,London,New York'")]
        string cities,
        CancellationToken cancellationToken = default)
    {
        var cityList = cities.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        _logger.LogInformation("Agent tool called: CompareWeather for {Cities}", string.Join(", ", cityList));
        
        var tasks = cityList.Select(c => _weatherService.GetCurrentWeatherAsync(c, cancellationToken));
        var results = await Task.WhenAll(tasks);
        
        var comparisons = results.Select(r => 
            $"{r.City}: {r.Temperature}C, {r.Condition}, Humidity {r.Humidity}%, Wind {r.WindSpeed} km/h");
        
        return string.Join("\n", comparisons);
    }
}

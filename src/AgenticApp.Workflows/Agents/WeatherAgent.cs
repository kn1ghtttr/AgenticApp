using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;
using AgenticApp.Core.Services;
using AgenticApp.Infrastructure.Tools;

namespace AgenticApp.Workflows.Agents;

/// <summary>
/// Specialized agent for weather tasks.
/// Uses agent tools and optional AI summarization.
/// 
/// Pattern: Single-purpose Agent with Tool Calling
/// The agent receives a request, analyzes it, invokes the required tools, and forms a response.
/// </summary>
public class WeatherAgent
{
    private const string SystemPrompt = "You are a weather assistant. Summarize the provided weather data clearly, mention units in Celsius, and keep the answer concise but useful.";

    private readonly WeatherTools _weatherTools;
    private readonly IAiResponseGenerator _aiResponseGenerator;
    private readonly ILogger<WeatherAgent> _logger;

    public WeatherAgent(WeatherTools weatherTools, IAiResponseGenerator aiResponseGenerator, ILogger<WeatherAgent> logger)
    {
        _weatherTools = weatherTools;
        _aiResponseGenerator = aiResponseGenerator;
        _logger = logger;

        _logger.LogInformation("WeatherAgent initialized. External AI available: {IsAvailable}", _aiResponseGenerator.IsAvailable);
    }

    /// <summary>
    /// Executes a request through the agent.
    /// </summary>
    public async Task<string> ExecuteAsync(string query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("WeatherAgent processing query: {Query}", query);

        var cities = ExtractCities(query);
        var lowerQuery = query.ToLowerInvariant();

        if (cities.Count > 1 || lowerQuery.Contains("compare"))
        {
            var comparison = await _weatherTools.CompareWeather(string.Join(',', cities), cancellationToken);
            return await TryGenerateCloudResponseAsync(query, comparison, cancellationToken) ?? comparison;
        }

        var city = cities.FirstOrDefault() ?? "Moscow";
        if (lowerQuery.Contains("forecast") || lowerQuery.Contains("прогноз"))
        {
            var forecast = await _weatherTools.GetWeatherForecast(city, ExtractDays(query), cancellationToken);
            var lines = new List<string> { $"Weather forecast for {city}:" };
            lines.AddRange(forecast.Select((item, index) =>
                $"Day {index + 1}: {item.Temperature:F1}°C, {item.Condition}, humidity {item.Humidity}%, wind {item.WindSpeed:F1} km/h"));
            var summary = string.Join("\n", lines);
            return await TryGenerateCloudResponseAsync(query, summary, cancellationToken) ?? summary;
        }

        var current = await _weatherTools.GetCurrentWeather(city, cancellationToken);
        var currentSummary = $"Current weather in {current.City}: {current.Temperature:F1}°C, {current.Condition}, humidity {current.Humidity}%, wind {current.WindSpeed:F1} km/h.";
        return await TryGenerateCloudResponseAsync(query, currentSummary, cancellationToken) ?? currentSummary;
    }

    /// <summary>
    /// Executes a request with streaming output (SSE-like).
    /// </summary>
    public async IAsyncEnumerable<string> ExecuteStreamingAsync(string query, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("WeatherAgent streaming query: {Query}", query);

        yield return await ExecuteAsync(query, cancellationToken);
    }

    private static List<string> ExtractCities(string query)
    {
        var knownCities = new[]
        {
            "moscow", "london", "paris", "berlin", "tokyo", "new york", "singapore", "madrid"
        };

        var lowerQuery = query.ToLowerInvariant();
        var matches = knownCities
            .Where(city => lowerQuery.Contains(city))
            .Select(ToTitleCase)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (matches.Count == 0)
        {
            var afterIn = System.Text.RegularExpressions.Regex.Match(query, @"\bin\s+([A-Za-z ]+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (afterIn.Success)
            {
                matches.Add(ToTitleCase(afterIn.Groups[1].Value.Trim().Split('?', '.', ',', '!', ';')[0]));
            }
        }

        return matches;
    }

    private static int ExtractDays(string query)
    {
        var match = System.Text.RegularExpressions.Regex.Match(query, @"(\d+)\s*[- ]?day", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        return match.Success && int.TryParse(match.Groups[1].Value, out var days) ? days : 3;
    }

    private static string ToTitleCase(string value)
    {
        return string.Join(' ', value
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(part => char.ToUpperInvariant(part[0]) + part[1..].ToLowerInvariant()));
    }

    private Task<string?> TryGenerateCloudResponseAsync(string query, string context, CancellationToken cancellationToken)
    {
        return _aiResponseGenerator.GenerateAsync(SystemPrompt, query, context, cancellationToken);
    }
}

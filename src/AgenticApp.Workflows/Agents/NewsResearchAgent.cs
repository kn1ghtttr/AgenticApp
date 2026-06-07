using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;
using AgenticApp.Core.Services;
using AgenticApp.Infrastructure.Tools;

namespace AgenticApp.Workflows.Agents;

/// <summary>
/// Research agent for discovering and analyzing news.
/// 
/// Pattern: Research Agent — gathers information from external sources
/// and synthesizes a report.
/// </summary>
public class NewsResearchAgent
{
    private const string SystemPrompt = "You are a news research assistant. Summarize the provided news findings clearly, mention sources when available, and do not invent facts beyond the supplied context.";

    private readonly NewsTools _newsTools;
    private readonly IAiResponseGenerator _aiResponseGenerator;
    private readonly ILogger<NewsResearchAgent> _logger;

    public NewsResearchAgent(NewsTools newsTools, IAiResponseGenerator aiResponseGenerator, ILogger<NewsResearchAgent> logger)
    {
        _newsTools = newsTools;
        _aiResponseGenerator = aiResponseGenerator;
        _logger = logger;

        _logger.LogInformation("NewsResearchAgent initialized. External AI available: {IsAvailable}", _aiResponseGenerator.IsAvailable);
    }

    public async Task<string> ExecuteAsync(string query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("NewsResearchAgent researching: {Query}", query);

        var lowerQuery = query.ToLowerInvariant();
        if (lowerQuery.Contains("sentiment"))
        {
            var sentiment = await _newsTools.AnalyzeNewsSentiment(query, cancellationToken);
            return await TryGenerateCloudResponseAsync(query, sentiment, cancellationToken) ?? sentiment;
        }

        if (lowerQuery.Contains("latest") && !lowerQuery.Contains("about"))
        {
            var category = ExtractTopic(query) ?? "technology";
            var latest = await _newsTools.GetLatestNews(category, cancellationToken);
            return await TryGenerateCloudResponseAsync(query, latest, cancellationToken) ?? latest;
        }

        var searchResults = await _newsTools.SearchNews(ExtractTopic(query) ?? query, cancellationToken);
        return await TryGenerateCloudResponseAsync(query, searchResults, cancellationToken) ?? searchResults;
    }

    public async IAsyncEnumerable<string> ExecuteStreamingAsync(string query, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        yield return await ExecuteAsync(query, cancellationToken);
    }

    private static string? ExtractTopic(string query)
    {
        var aboutMatch = System.Text.RegularExpressions.Regex.Match(query, @"\b(?:about|on)\s+(.+)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (aboutMatch.Success)
        {
            return aboutMatch.Groups[1].Value.Trim().TrimEnd('.', '?', '!');
        }

        return null;
    }

    private Task<string?> TryGenerateCloudResponseAsync(string query, string context, CancellationToken cancellationToken)
    {
        return _aiResponseGenerator.GenerateAsync(SystemPrompt, query, context, cancellationToken);
    }
}

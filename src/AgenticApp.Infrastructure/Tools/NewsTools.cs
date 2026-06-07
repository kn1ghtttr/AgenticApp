using System.ComponentModel;
using AgenticApp.Core.Services;
using Microsoft.Extensions.Logging;

namespace AgenticApp.Infrastructure.Tools;

/// <summary>
/// Tools for searching and analyzing news.
/// Used by the research agent to gather information.
/// </summary>
public class NewsTools
{
    private readonly INewsService _newsService;
    private readonly ILogger<NewsTools> _logger;

    public NewsTools(INewsService newsService, ILogger<NewsTools> logger)
    {
        _newsService = newsService;
        _logger = logger;
    }

    /// <summary>
    /// Searches news by query.
    /// </summary>
    [Description("Searches for recent news articles on a given topic. Returns article titles, summaries and URLs.")]
    public async Task<string> SearchNews(
        [Description("Search query or topic, e.g. 'AI technology', 'stock market', 'climate change'")] 
        string query,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Agent tool called: SearchNews for '{Query}'", query);
        
        var articles = await _newsService.SearchNewsAsync(query, cancellationToken);
        
        if (articles.Count == 0)
            return $"No news found for '{query}'.";
        
        var lines = new List<string> { $"News Results for '{query}':", "============================" };
        foreach (var article in articles)
        {
            lines.Add($"- {article.Title}");
            lines.Add($"  Source: {article.Source} | Published: {article.PublishedAt:g}");
            lines.Add($"  Summary: {article.Summary}");
            lines.Add($"  URL: {article.Url}");
            lines.Add("");
        }
        
        return string.Join("\n", lines);
    }

    /// <summary>
    /// Gets the latest news by category.
    /// </summary>
    [Description("Gets the latest news for a specific category (technology, business, science, etc.).")]
    public async Task<string> GetLatestNews(
        [Description("News category, e.g. 'technology', 'business', 'science', 'health'")] 
        string category,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Agent tool called: GetLatestNews for category '{Category}'", category);
        
        var articles = await _newsService.GetLatestNewsAsync(category, cancellationToken);
        
        var lines = new List<string> { $"Latest {category} News:", "============================" };
        foreach (var article in articles.Take(5))
        {
            lines.Add($"- [{article.PublishedAt:g}] {article.Title} ({article.Source})");
            if (!string.IsNullOrEmpty(article.Summary))
                lines.Add($"  {article.Summary}");
        }
        
        return string.Join("\n", lines);
    }

    /// <summary>
    /// Analyzes news sentiment (simplified version).
    /// </summary>
    [Description("Performs sentiment analysis on news for a given topic. Returns positive/negative/neutral breakdown.")]
    public async Task<string> AnalyzeNewsSentiment(
        [Description("Topic or company name to analyze sentiment for, e.g. 'Apple', 'AI stocks', 'cryptocurrency'")] 
        string topic,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Agent tool called: AnalyzeNewsSentiment for '{Topic}'", topic);
        
        var articles = await _newsService.SearchNewsAsync(topic, cancellationToken);
        
        // Simplified heuristic for the demo
        var positive = articles.Count(a => a.Summary?.Contains("growth") == true || a.Summary?.Contains("rise") == true);
        var negative = articles.Count(a => a.Summary?.Contains("fall") == true || a.Summary?.Contains("decline") == true);
        var neutral = articles.Count - positive - negative;
        
        var dominant = positive > negative ? "Positive" : negative > positive ? "Negative" : "Neutral";
        
        return $"News Sentiment Analysis for '{topic}':\n" +
               $"Positive articles: {positive}\n" +
               $"Negative articles: {negative}\n" +
               $"Neutral articles: {neutral}\n" +
               $"Overall sentiment: {dominant}";
    }
}

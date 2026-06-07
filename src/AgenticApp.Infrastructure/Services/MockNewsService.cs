using AgenticApp.Core.Services;

namespace AgenticApp.Infrastructure.Services;

/// <summary>
/// Mock implementation of the news service.
/// </summary>
public class MockNewsService : INewsService
{
    public Task<List<NewsArticle>> SearchNewsAsync(string query, CancellationToken cancellationToken = default)
    {
        var articles = new List<NewsArticle>
        {
            new()
            {
                Title = $"Latest Developments in {query}",
                Url = $"https://example.com/news/{Uri.EscapeDataString(query)}-1",
                Summary = $"Recent news and developments regarding {query} have shown significant progress...",
                PublishedAt = DateTime.UtcNow.AddHours(-2),
                Source = "TechNews Daily"
            },
            new()
            {
                Title = $"Market Analysis: {query} Impact",
                Url = $"https://example.com/news/{Uri.EscapeDataString(query)}-2",
                Summary = $"Financial markets are reacting to the latest news about {query}...",
                PublishedAt = DateTime.UtcNow.AddHours(-5),
                Source = "Finance Weekly"
            },
            new()
            {
                Title = $"Expert Opinions on {query}",
                Url = $"https://example.com/news/{Uri.EscapeDataString(query)}-3",
                Summary = $"Industry experts weigh in on the implications of {query}...",
                PublishedAt = DateTime.UtcNow.AddHours(-8),
                Source = "Industry Insights"
            }
        };

        return Task.FromResult(articles);
    }

    public Task<List<NewsArticle>> GetLatestNewsAsync(string category, CancellationToken cancellationToken = default)
    {
        return SearchNewsAsync(category, cancellationToken);
    }
}

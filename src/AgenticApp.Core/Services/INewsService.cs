namespace AgenticApp.Core.Services;

/// <summary>
/// Service for searching news.
/// </summary>
public interface INewsService
{
    Task<List<NewsArticle>> SearchNewsAsync(string query, CancellationToken cancellationToken = default);
    Task<List<NewsArticle>> GetLatestNewsAsync(string category, CancellationToken cancellationToken = default);
}

public class NewsArticle
{
    public required string Title { get; set; }
    public required string Url { get; set; }
    public string? Summary { get; set; }
    public DateTime PublishedAt { get; set; }
    public string? Source { get; set; }
}

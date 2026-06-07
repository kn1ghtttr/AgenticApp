namespace AgenticApp.Core.Services;

/// <summary>
/// Vector store for agent RAG capabilities.
/// </summary>
public interface IVectorStore
{
    Task InitializeAsync(CancellationToken cancellationToken = default);
    Task AddDocumentAsync(string id, string content, Dictionary<string, object>? metadata = null, CancellationToken cancellationToken = default);
    Task<List<VectorSearchResult>> SearchAsync(string query, int topK = 5, CancellationToken cancellationToken = default);
}

public class VectorSearchResult
{
    public required string Id { get; set; }
    public required string Content { get; set; }
    public float Score { get; set; }
    public Dictionary<string, object> Metadata { get; set; } = new();
}

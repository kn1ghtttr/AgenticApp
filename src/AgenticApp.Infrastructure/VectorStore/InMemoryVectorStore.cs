using AgenticApp.Core.Services;
using Microsoft.Extensions.Logging;

namespace AgenticApp.Infrastructure.VectorStore;

/// <summary>
/// In-memory vector store for the RAG demo.
/// Replace with Azure AI Search, Pinecone, Qdrant, and so on in production.
/// </summary>
public class InMemoryVectorStore : IVectorStore
{
    private readonly ILogger<InMemoryVectorStore> _logger;
    
    private readonly List<DocumentEntry> _documents = new();
    private bool _initialized;

    public InMemoryVectorStore(ILogger<InMemoryVectorStore> logger)
    {
        _logger = logger;
    }

    public Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        if (_initialized) return Task.CompletedTask;
        
        _logger.LogInformation("Initializing in-memory vector store...");
        
        // Preload demo documents
        var seedDocs = new[]
        {
            ("faq-1", "How do I reset my password? Go to the sign-in page, click 'Forgot password', and follow the instructions sent to your email.", new Dictionary<string, object> { ["category"] = "account" }),
            ("faq-2", "How do I update payment information? Open Settings > Billing, choose 'Add payment method' or update the existing card details, and save your changes.", new Dictionary<string, object> { ["category"] = "billing" }),
            ("faq-3", "How do I cancel a subscription? Open Settings > Subscription and select 'Cancel subscription'. Access remains active until the end of the paid billing period.", new Dictionary<string, object> { ["category"] = "billing" }),
            ("faq-4", "How do I contact support? Email support@company.com or use the in-app chat in the bottom-right corner. Typical response time is within 24 hours.", new Dictionary<string, object> { ["category"] = "support" }),
            ("product-1", "Our product integrates with Microsoft 365, Google Workspace, and Slack. API access is available on Enterprise plans.", new Dictionary<string, object> { ["category"] = "product" }),
            ("product-2", "The Enterprise plan includes SSO via SAML 2.0, audit logs, priority support, and a 99.9% SLA.", new Dictionary<string, object> { ["category"] = "product" }),
        };

        foreach (var (id, content, meta) in seedDocs)
        {
            AddDocumentAsync(id, content, meta, cancellationToken).GetAwaiter().GetResult();
        }

        _initialized = true;
        _logger.LogInformation("Vector store initialized with {Count} documents", _documents.Count);
        
        return Task.CompletedTask;
    }

    public Task AddDocumentAsync(string id, string content, Dictionary<string, object>? metadata = null, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Adding document {Id} to vector store", id);
        
        var entry = new DocumentEntry
        {
            Id = id,
            Content = content,
            Metadata = metadata ?? new Dictionary<string, object>()
        };
        
        lock (_documents)
        {
            _documents.Add(entry);
        }

        return Task.CompletedTask;
    }

    public Task<List<VectorSearchResult>> SearchAsync(string query, int topK = 5, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Searching vector store for: {Query}", query);
        
        // Use simple keyword matching for the demo
        // In production, this should generate embeddings for the query and run cosine similarity search
        var results = _documents
            .Select(d => new VectorSearchResult
            {
                Id = d.Id,
                Content = d.Content,
                Score = CalculateRelevance(query, d.Content),
                Metadata = d.Metadata
            })
            .OrderByDescending(r => r.Score)
            .Take(topK)
            .ToList();
        
        return Task.FromResult(results);
    }

    private static float CalculateRelevance(string query, string content)
    {
        var queryWords = ExpandKeywords(Tokenize(query));
        var contentWords = ExpandKeywords(Tokenize(content));

        if (queryWords.Count == 0 || contentWords.Count == 0) return 0;

        var matches = queryWords.Count(qw => contentWords.Any(cw => cw.Contains(qw) || qw.Contains(cw)));
        return (float)matches / queryWords.Count;
    }

    private static HashSet<string> Tokenize(string value)
    {
        var cleaned = new string(value
            .ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : ' ')
            .ToArray());

        return cleaned
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(token => token.Length > 1)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static HashSet<string> ExpandKeywords(HashSet<string> tokens)
    {
        var synonyms = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["password"] = ["password", "reset", "forgot", "пароль", "сбросить"],
            ["reset"] = ["reset", "forgot", "recover", "сброс", "сбросить", "забыли"],
            ["billing"] = ["billing", "payment", "invoice", "card", "платеж", "оплата", "карта"],
            ["subscription"] = ["subscription", "cancel", "plan", "подписка", "отменить"],
            ["support"] = ["support", "help", "assist", "поддержка", "помощь"],
            ["account"] = ["account", "login", "sign-in", "аккаунт", "вход"],
            ["contact"] = ["contact", "email", "chat", "связаться", "чат"]
        };

        var expanded = new HashSet<string>(tokens, StringComparer.OrdinalIgnoreCase);
        foreach (var token in tokens)
        {
            foreach (var entry in synonyms)
            {
                if (entry.Key.Equals(token, StringComparison.OrdinalIgnoreCase) || entry.Value.Contains(token, StringComparer.OrdinalIgnoreCase))
                {
                    foreach (var synonym in entry.Value)
                    {
                        expanded.Add(synonym);
                    }
                }
            }
        }

        return expanded;
    }

    private class DocumentEntry
    {
        public required string Id { get; set; }
        public required string Content { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new();
    }
}

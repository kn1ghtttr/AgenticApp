using Microsoft.Extensions.Logging;
using AgenticApp.Core.Services;
using System.Runtime.CompilerServices;

namespace AgenticApp.Workflows.Agents;

/// <summary>
/// Customer support agent with RAG capabilities.
/// 
/// Pattern: RAG Agent — uses vector search to answer questions
/// based on the knowledge base.
/// </summary>
public class SupportAgent
{
    private const string SystemPrompt = "You are a customer support assistant. Answer only from the supplied knowledge-base context, be clear and actionable, and say when the KB does not contain the answer.";

    private readonly IVectorStore _vectorStore;
    private readonly IAiResponseGenerator _aiResponseGenerator;
    private readonly ILogger<SupportAgent> _logger;

    public SupportAgent(IVectorStore vectorStore, IAiResponseGenerator aiResponseGenerator, ILogger<SupportAgent> logger)
    {
        _vectorStore = vectorStore;
        _aiResponseGenerator = aiResponseGenerator;
        _logger = logger;

        _logger.LogInformation("SupportAgent initialized. External AI available: {IsAvailable}", _aiResponseGenerator.IsAvailable);
    }

    /// <summary>
    /// Knowledge base search tool (RAG).
    /// </summary>
    [System.ComponentModel.Description("Searches the knowledge base for relevant articles related to the user's question.")]
    public async Task<string> SearchKnowledgeBase(
        [System.ComponentModel.Description("The user's question or keywords to search for")]
        string query,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("RAG search: {Query}", query);
        
        var results = await _vectorStore.SearchAsync(query, topK: 3, cancellationToken);
        
        if (results.Count == 0)
            return "No relevant articles found in the knowledge base.";
        
        var lines = new List<string> { "Knowledge Base Results:", "=======================" };
        foreach (var result in results)
        {
            lines.Add($"[{result.Id}] Relevance: {result.Score:F2}");
            lines.Add(result.Content);
            lines.Add("");
        }
        
        return string.Join("\n", lines);
    }

    public async Task<string> ExecuteAsync(string query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("SupportAgent handling: {Query}", query);

        var kbResults = await SearchKnowledgeBase(query, cancellationToken);
        if (kbResults.Contains("No relevant articles found", StringComparison.OrdinalIgnoreCase))
        {
            return "I couldn't find an exact answer in the knowledge base. Please contact support@company.com for further assistance.";
        }

        var cloudResponse = await _aiResponseGenerator.GenerateAsync(SystemPrompt, query, kbResults, cancellationToken);
        return cloudResponse ?? $"I found the following information in the knowledge base:\n\n{kbResults}";
    }

    public async IAsyncEnumerable<string> ExecuteStreamingAsync(string query, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        yield return await ExecuteAsync(query, cancellationToken);
    }
}

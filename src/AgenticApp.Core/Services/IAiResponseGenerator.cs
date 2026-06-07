namespace AgenticApp.Core.Services;

/// <summary>
/// Service for generating a response through an external LLM provider.
/// </summary>
public interface IAiResponseGenerator
{
    bool IsAvailable { get; }

    Task<string?> GenerateAsync(
        string systemPrompt,
        string userPrompt,
        string context,
        CancellationToken cancellationToken = default);
}


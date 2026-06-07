using AgenticApp.Core.Services;

namespace AgenticApp.Infrastructure.Services;

/// <summary>
/// Stub implementation for running without an external LLM.
/// </summary>
public sealed class NullAiResponseGenerator : IAiResponseGenerator
{
    public bool IsAvailable => false;

    public Task<string?> GenerateAsync(
        string systemPrompt,
        string userPrompt,
        string context,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<string?>(null);
    }
}

using AgenticApp.Core.Models;

namespace AgenticApp.Core.Services;

/// <summary>
/// Agent system orchestrator — the main entry point.
/// </summary>
public interface IAgentOrchestrator
{
    /// <summary>
    /// Executes a request through the agent system (single-turn).
    /// </summary>
    Task<AgentResponse> ExecuteAsync(AgentRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a request with streaming output.
    /// </summary>
    IAsyncEnumerable<string> ExecuteStreamingAsync(AgentRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a complex multi-agent task (research, analysis).
    /// </summary>
    Task<ResearchReport> ExecuteResearchAsync(string topic, CancellationToken cancellationToken = default);
}

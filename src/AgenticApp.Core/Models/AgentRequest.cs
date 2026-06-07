namespace AgenticApp.Core.Models;

/// <summary>
/// Request to the agent system.
/// </summary>
public class AgentRequest
{
    /// <summary>
    /// User query text.
    /// </summary>
    public required string Query { get; set; }

    /// <summary>
    /// Optional session ID for continuing a conversation.
    /// </summary>
    public string? SessionId { get; set; }

    /// <summary>
    /// User context such as ID, role, and related metadata.
    /// </summary>
    public Dictionary<string, object> Context { get; set; } = new();
}

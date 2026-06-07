namespace AgenticApp.Core.Models;

/// <summary>
/// Response from the agent system.
/// </summary>
public class AgentResponse
{
    public required string Content { get; set; }
    public string? SessionId { get; set; }
    public List<ToolCallInfo> ToolCalls { get; set; } = new();
    public UsageInfo? Usage { get; set; }
    public TimeSpan ProcessingTime { get; set; }
}

public abstract class ToolCallInfo
{
    public required string ToolName { get; set; }
    public required string Arguments { get; set; }
    public string? Result { get; set; }
    public TimeSpan Duration { get; set; }
}

public abstract class UsageInfo
{
    public int InputTokens { get; set; }
    public int OutputTokens { get; set; }
    public int TotalTokens => InputTokens + OutputTokens;
}

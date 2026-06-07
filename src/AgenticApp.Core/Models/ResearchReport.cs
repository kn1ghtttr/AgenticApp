namespace AgenticApp.Core.Models;

/// <summary>
/// Research report result produced by the agent system.
/// </summary>
public class ResearchReport
{
    public required string Topic { get; set; }
    public string? Summary { get; set; }
    public List<string> KeyFindings { get; set; } = new();
    public List<string> Sources { get; set; } = new();
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
    public TimeSpan Duration { get; set; }
}

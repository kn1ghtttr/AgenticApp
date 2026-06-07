using System.Diagnostics;
using System.Runtime.CompilerServices;
using AgenticApp.Core.Models;
using AgenticApp.Core.Services;
using AgenticApp.Workflows.Agents;
using Microsoft.Extensions.Logging;

namespace AgenticApp.Workflows.Orchestration;

/// <summary>
/// Multi-agent orchestrator that coordinates several specialized agents.
/// 
/// Pattern: Supervisor + Specialists
/// - The router determines the request type
/// - Simple requests use one specialized agent
/// - Complex requests use parallel calls to multiple agents plus response synthesis
/// 
/// This is the central component of the agent system and implements
/// the concept of Agentic AI through autonomous planning and task execution.
/// </summary>
public class MultiAgentOrchestrator(
    WeatherAgent weatherAgent,
    FinancialAgent financialAgent,
    NewsResearchAgent newsResearchAgent,
    SupportAgent supportAgent,
    AgentRouter router,
    ILogger<MultiAgentOrchestrator> logger)
    : IAgentOrchestrator
{
    /// <summary>
    /// Main request execution method.
    /// Analyzes the request, selects a strategy, and executes it through the appropriate agents.
    /// </summary>
    public async Task<AgentResponse> ExecuteAsync(AgentRequest request, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        logger.LogInformation("=== Agentic Execution Started ===");
        logger.LogInformation("Query: {Query}", request.Query);

        var route = router.RouteQuery(request.Query);
        var isResearch = AgentRouter.IsMultiAgentResearch(request.Query);

        string content;
        var toolCalls = new List<ToolCallInfo>();

        if (isResearch)
        {
            // Complex request — multi-agent research
            logger.LogInformation("Strategy: Multi-Agent Research");
            content = await ExecuteMultiAgentResearchAsync(request.Query, cancellationToken);
        }
        else
        {
            // Simple request — single agent
            logger.LogInformation("Strategy: Single Agent ({Agent})", route);
            content = await ExecuteSingleAgentAsync(route, request.Query, cancellationToken);
        }

        stopwatch.Stop();

        var response = new AgentResponse
        {
            Content = content,
            SessionId = request.SessionId ?? Guid.NewGuid().ToString("N"),
            ToolCalls = toolCalls,
            ProcessingTime = stopwatch.Elapsed
        };

        logger.LogInformation("=== Agentic Execution Completed in {ElapsedMs}ms ===", stopwatch.ElapsedMilliseconds);
        
        return response;
    }

    /// <summary>
    /// Streaming execution (Server-Sent Events pattern).
    /// </summary>
    public async IAsyncEnumerable<string> ExecuteStreamingAsync(
        AgentRequest request, 
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var route = router.RouteQuery(request.Query);

        if (route == "weather")
        {
            await foreach (var chunk in weatherAgent.ExecuteStreamingAsync(request.Query, cancellationToken))
                yield return chunk;
        }
        else if (route == "finance")
        {
            await foreach (var chunk in financialAgent.ExecuteStreamingAsync(request.Query, cancellationToken))
                yield return chunk;
        }
        else if (route == "news")
        {
            await foreach (var chunk in newsResearchAgent.ExecuteStreamingAsync(request.Query, cancellationToken))
                yield return chunk;
        }
        else if (route == "support")
        {
            await foreach (var chunk in supportAgent.ExecuteStreamingAsync(request.Query, cancellationToken))
                yield return chunk;
        }
        else
        {
            yield return "I'm not sure how to help with that. Could you rephrase your question?";
        }
    }

    /// <summary>
    /// Executes deep research through the multi-agent system.
    /// 
    /// Pattern: Map-Reduce with agents
    /// 1. Map: Parallel calls to multiple agents to collect data
    /// 2. Reduce: Synthesize the results into a single report
    /// </summary>
    public async Task<ResearchReport> ExecuteResearchAsync(string topic, CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        logger.LogInformation("=== Research Workflow Started: {Topic} ===", topic);

        // Step 1: Determine which agents are needed
        var agentsToInvoke = DetermineResearchAgents(topic);
        
        // Step 2: Parallel agent invocation (Map)
        var researchTasks = agentsToInvoke.Select(name => 
            ExecuteNamedAgentAsync(name, topic, cancellationToken));
        
        var results = await Task.WhenAll(researchTasks);
        
        // Step 3: Result synthesis (Reduce)
        var report = new ResearchReport
        {
            Topic = topic,
            Summary = $"Research on '{topic}' completed using {agentsToInvoke.Count} specialized agents.",
            KeyFindings = results.ToList(),
            GeneratedAt = DateTime.UtcNow,
            Duration = stopwatch.Elapsed
        };

        stopwatch.Stop();
        logger.LogInformation("=== Research Workflow Completed in {ElapsedMs}ms ===", stopwatch.ElapsedMilliseconds);
        
        return report;
    }

    /// <summary>
    /// Executes a request through one specialized agent.
    /// </summary>
    private async Task<string> ExecuteSingleAgentAsync(string route, string query, CancellationToken cancellationToken)
    {
        var result = route switch
        {
            "weather" => await weatherAgent.ExecuteAsync(query, cancellationToken),
            "finance" => await financialAgent.ExecuteAsync(query, cancellationToken),
            "news" => await newsResearchAgent.ExecuteAsync(query, cancellationToken),
            "support" => await supportAgent.ExecuteAsync(query, cancellationToken),
            _ => "I understand you're asking about something I can't directly help with. " +
                 "I can help with weather, stocks, news research, and product support. " +
                 "What would you like to know?"
        };

        return result;
    }

    /// <summary>
    /// Executes multi-agent research with parallel calls.
    /// </summary>
    private async Task<string> ExecuteMultiAgentResearchAsync(string query, CancellationToken cancellationToken)
    {
        var tasks = new List<Task<(string AgentName, string Result)>>();

        // Determine which agents are needed for the research
        if (query.Contains("weather") || query.Contains("forecast"))
        {
            tasks.Add(ExecuteNamedAgentWithNameAsync("Weather", weatherAgent, query, cancellationToken));
        }
        
        if (query.Contains("stock") || query.Contains("market") || query.Contains("price"))
        {
            tasks.Add(ExecuteNamedAgentWithNameAsync("Financial", financialAgent, query, cancellationToken));
        }
        
        if (query.Contains("news") || query.Contains("recent") || query.Contains("latest"))
        {
            tasks.Add(ExecuteNamedAgentWithNameAsync("News", newsResearchAgent, query, cancellationToken));
        }

        // If no specific agents were identified, use news + finance
        if (tasks.Count == 0)
        {
            tasks.Add(ExecuteNamedAgentWithNameAsync("News Research", newsResearchAgent, query, cancellationToken));
            tasks.Add(ExecuteNamedAgentWithNameAsync("Financial Analysis", financialAgent, query, cancellationToken));
        }

        // Parallel execution
        var results = await Task.WhenAll(tasks);
        
        // Result synthesis
        var synthesis = "## Multi-Agent Research Results\n\n";
        
        foreach (var (agentName, result) in results)
        {
            synthesis += $"### {agentName} Analysis\n{result}\n\n";
        }

        synthesis += "---\n*This response was synthesized from multiple specialized AI agents working together.*";
        
        return synthesis;
    }

    /// <summary>
    /// Executes research through a named agent.
    /// </summary>
    private async Task<string> ExecuteNamedAgentAsync(string agentName, string topic, CancellationToken cancellationToken)
    {
        try
        {
            var result = agentName switch
            {
                "weather" => await weatherAgent.ExecuteAsync($"Research and provide detailed findings about: {topic}", cancellationToken),
                "finance" => await financialAgent.ExecuteAsync($"Research and provide detailed findings about: {topic}", cancellationToken),
                "news" => await newsResearchAgent.ExecuteAsync($"Research and provide detailed findings about: {topic}", cancellationToken),
                _ => $"Unknown agent: {agentName}"
            };
            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Agent {Agent} research failed for topic: {Topic}", agentName, topic);
            return $"[Error during {agentName} research: {ex.Message}]";
        }
    }

    /// <summary>
    /// Executes an agent and returns the result with its name.
    /// </summary>
    private async Task<(string AgentName, string Result)> ExecuteNamedAgentWithNameAsync(
        string name, WeatherAgent agent, string query, CancellationToken cancellationToken)
    {
        var result = await agent.ExecuteAsync(query, cancellationToken);
        return (name, result);
    }

    private static async Task<(string AgentName, string Result)> ExecuteNamedAgentWithNameAsync(
        string name, FinancialAgent agent, string query, CancellationToken cancellationToken)
    {
        var result = await agent.ExecuteAsync(query, cancellationToken);
        return (name, result);
    }

    private static async Task<(string AgentName, string Result)> ExecuteNamedAgentWithNameAsync(
        string name, NewsResearchAgent agent, string query, CancellationToken cancellationToken)
    {
        var result = await agent.ExecuteAsync(query, cancellationToken);
        return (name, result);
    }

    /// <summary>
    /// Determines which agents are needed for researching a topic.
    /// </summary>
    private static List<string> DetermineResearchAgents(string topic)
    {
        var agents = new List<string>();
        var lower = topic.ToLowerInvariant();

        if (lower.Contains("weather") || lower.Contains("climate"))
            agents.Add("weather");
        
        if (lower.Contains("stock") || lower.Contains("market") || lower.Contains("financial") || lower.Contains("economy"))
            agents.Add("finance");
        
        // News research agent is always useful
        agents.Add("news");

        return agents;
    }
}

using AgenticApp.Core.Models;
using AgenticApp.Core.Services;

namespace AgenticApp.Api.Endpoints;

internal static class AgenticAppEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapAgenticAppEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/", (AppRuntimeOptions options) => Results.Ok(new ApiInfoResponse(
            Name: "AgenticApp API",
            Version: "v1",
            Mode: options.Mode.ToString(),
            AzureModel: options.AzureOpenAi.ModelName,
            AzureEndpointConfigured: !string.IsNullOrWhiteSpace(options.AzureOpenAi.Endpoint),
            Endpoints:
            [
                "GET /health",
                "GET /api/runtime",
                "GET /openapi/v1.json",
                "GET /swagger",
                "POST /api/agent/execute",
                "POST /api/agent/research"
            ])));

        endpoints.MapGet("/health", () => Results.Ok(new { status = "ok", utc = DateTime.UtcNow }));

        var api = endpoints.MapGroup("/api");

        api.MapGet("/runtime", (AppRuntimeOptions options) => Results.Ok(new RuntimeConfigurationResponse(
            options.Mode.ToString(),
            options.AzureOpenAi.ModelName,
            !string.IsNullOrWhiteSpace(options.AzureOpenAi.Endpoint))));

        var agent = api.MapGroup("/agent");

        agent.MapPost("/execute", ExecuteAgentAsync)
            .WithName("ExecuteAgent")
            .WithSummary("Executes a single agent request through the orchestration pipeline.");

        agent.MapPost("/research", ExecuteResearchAsync)
            .WithName("ExecuteResearch")
            .WithSummary("Runs a multi-agent research workflow for a given topic.");

        return endpoints;
    }

    private static async Task<IResult> ExecuteAgentAsync(
        AgentExecuteRequest request,
        IAgentOrchestrator orchestrator,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Query)] = ["Query is required."]
            });
        }

        var response = await orchestrator.ExecuteAsync(new AgentRequest
        {
            Query = request.Query,
            SessionId = request.SessionId,
            Context = request.Context
        }, cancellationToken);

        return Results.Ok(response);
    }

    private static async Task<IResult> ExecuteResearchAsync(
        ResearchRequest request,
        IAgentOrchestrator orchestrator,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Topic))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(request.Topic)] = ["Topic is required."]
            });
        }

        var report = await orchestrator.ExecuteResearchAsync(request.Topic, cancellationToken);
        return Results.Ok(report);
    }
}

public sealed class AgentExecuteRequest
{
    public string Query { get; init; } = string.Empty;
    public string? SessionId { get; init; }
    public Dictionary<string, object> Context { get; init; } = new();
}

public sealed class ResearchRequest
{
    public string Topic { get; init; } = string.Empty;
}

public record RuntimeConfigurationResponse(string Mode, string AzureModel, bool AzureEndpointConfigured);

public record ApiInfoResponse(string Name, string Version, string Mode, string AzureModel, bool AzureEndpointConfigured, IReadOnlyList<string> Endpoints);


using AgenticApp.Core.Models;
using AgenticApp.Infrastructure.Services;
using AgenticApp.Infrastructure.Tools;
using AgenticApp.Infrastructure.VectorStore;
using AgenticApp.Workflows.Agents;
using AgenticApp.Workflows.Orchestration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AgenticApp.Tests;

/// <summary>
/// Integration-style tests for the multi-agent orchestrator.
/// </summary>
public class OrchestratorTests
{
    [Fact]
    public async Task Orchestrator_Should_Execute_Request_After_Construction()
    {
        var ai = new NullAiResponseGenerator();

        var weatherTools = new WeatherTools(new MockWeatherService(), new NullLogger<WeatherTools>());
        var stockTools = new StockTools(new MockStockService(), new NullLogger<StockTools>());
        var newsTools = new NewsTools(new MockNewsService(), new NullLogger<NewsTools>());
        var vectorStore = new InMemoryVectorStore(new NullLogger<InMemoryVectorStore>());
        await vectorStore.InitializeAsync();

        var weatherAgent = new WeatherAgent(weatherTools, ai, new NullLogger<WeatherAgent>());
        var financialAgent = new FinancialAgent(stockTools, ai, new NullLogger<FinancialAgent>());
        var newsAgent = new NewsResearchAgent(newsTools, ai, new NullLogger<NewsResearchAgent>());
        var supportAgent = new SupportAgent(vectorStore, ai, new NullLogger<SupportAgent>());
        var router = new AgentRouter(new NullLogger<AgentRouter>());

        var orchestrator = new MultiAgentOrchestrator(
            weatherAgent,
            financialAgent,
            newsAgent,
            supportAgent,
            router,
            new NullLogger<MultiAgentOrchestrator>());

        var response = await orchestrator.ExecuteAsync(new AgentRequest
        {
            Query = "How do I reset my password?"
        });

        Assert.NotNull(response);
        Assert.False(string.IsNullOrWhiteSpace(response.Content));
        Assert.Contains("password", response.Content, StringComparison.OrdinalIgnoreCase);
        Assert.False(string.IsNullOrWhiteSpace(response.SessionId));
        Assert.True(response.ProcessingTime >= TimeSpan.Zero);
    }
}


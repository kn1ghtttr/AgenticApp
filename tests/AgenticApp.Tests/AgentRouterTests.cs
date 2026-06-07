using AgenticApp.Workflows.Orchestration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AgenticApp.Tests;

/// <summary>
/// Tests for the agent router.
/// </summary>
public class AgentRouterTests
{
    private readonly AgentRouter _router = new(new NullLogger<AgentRouter>());

    [Theory]
    [InlineData("What's the weather in Moscow?", "weather")]
    [InlineData("Weather forecast for London", "weather")]
    [InlineData("Is it going to rain tomorrow?", "weather")]
    [InlineData("Temperature in New York", "weather")]
    public void Should_Route_Weather_Queries(string query, string expectedRoute)
    {
        var route = _router.RouteQuery(query);
        Assert.Equal(expectedRoute, route);
    }

    [Theory]
    [InlineData("What's the AAPL stock price?", "finance")]
    [InlineData("Get stock prices for MSFT, TSLA", "finance")]
    [InlineData("Analyze my portfolio", "finance")]
    [InlineData("Market analysis for today", "finance")]
    public void Should_Route_Finance_Queries(string query, string expectedRoute)
    {
        var route = _router.RouteQuery(query);
        Assert.Equal(expectedRoute, route);
    }

    [Theory]
    [InlineData("Latest news about AI", "news")]
    [InlineData("Search for recent headlines", "news")]
    [InlineData("What's happening in tech?", "news")]
    public void Should_Route_News_Queries(string query, string expectedRoute)
    {
        var route = _router.RouteQuery(query);
        Assert.Equal(expectedRoute, route);
    }

    [Theory]
    [InlineData("How do I reset my password?", "support")]
    [InlineData("I have a billing issue", "support")]
    [InlineData("Help with my account", "support")]
    public void Should_Route_Support_Queries(string query, string expectedRoute)
    {
        var route = _router.RouteQuery(query);
        Assert.Equal(expectedRoute, route);
    }

    [Fact]
    public void Should_Detect_MultiAgent_Research()
    {
        Assert.True(AgentRouter.IsMultiAgentResearch("Analyze the impact of weather on stock market with recent news"));
        Assert.True(AgentRouter.IsMultiAgentResearch("Research and compare different technologies"));
        Assert.False(AgentRouter.IsMultiAgentResearch("What's the weather today?"));
    }
}

using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace AgenticApp.Tests;

/// <summary>
/// Integration tests for the AgenticApp Web API.
/// </summary>
public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_Endpoint_Should_Return_Ok()
    {
        var response = await _client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Swagger_Endpoints_Should_Return_Documentation()
    {
        var swaggerJsonResponse = await _client.GetAsync("/swagger/v1/swagger.json");
        swaggerJsonResponse.EnsureSuccessStatusCode();

        var swaggerJson = await swaggerJsonResponse.Content.ReadAsStringAsync();
        Assert.Contains("/api/agent/execute", swaggerJson, StringComparison.OrdinalIgnoreCase);

        var swaggerUiResponse = await _client.GetAsync("/swagger/index.html");
        swaggerUiResponse.EnsureSuccessStatusCode();

        var swaggerUi = await swaggerUiResponse.Content.ReadAsStringAsync();
        Assert.Contains("Swagger UI", swaggerUi, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Execute_Endpoint_Should_Return_Agent_Response()
    {
        var response = await _client.PostAsJsonAsync("/api/agent/execute", new
        {
            query = "How do I reset my password?",
            sessionId = "test-session",
            context = new { }
        });

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<ExecuteResponse>();
        Assert.NotNull(body);
        Assert.False(string.IsNullOrWhiteSpace(body.Content));
        Assert.Contains("password", body.Content, StringComparison.OrdinalIgnoreCase);
        Assert.Equal("test-session", body.SessionId);
    }

    [Fact]
    public async Task Research_Endpoint_Should_Return_Report()
    {
        var response = await _client.PostAsJsonAsync("/api/agent/research", new
        {
            topic = "weather impact on stock market"
        });

        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<ResearchResponse>();
        Assert.NotNull(body);
        Assert.Equal("weather impact on stock market", body.Topic);
        Assert.NotEmpty(body.KeyFindings);
    }

    private sealed class ExecuteResponse
    {
        public string Content { get; set; } = string.Empty;
        public string? SessionId { get; set; }
    }

    private sealed class ResearchResponse
    {
        public string Topic { get; set; } = string.Empty;
        public List<string> KeyFindings { get; set; } = new();
    }
}


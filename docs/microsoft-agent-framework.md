# Microsoft Agent Framework (MAF)

## Overview

Microsoft Agent Framework is an open-source SDK and runtime for building AI agents and multi-agent workflows on .NET and Python. It brings together ideas and practices from ecosystems such as **Semantic Kernel** and **AutoGen**.

## Key Components

### 1. AIAgent

The foundational abstraction for creating an agent:

```csharp
using Microsoft.Agents.AI;

// Create an agent
AIAgent agent = new AIProjectClient(
        new Uri(endpoint),
        new DefaultAzureCredential())
    .AsAIAgent(
        model: "gpt-4o",
        instructions: "You are a helpful assistant.",
        name: "MyAgent"
    );

// Execute
var response = await agent.RunAsync("Hello!");
```

### 2. Tools

Agents can invoke C# methods as tools:

```csharp
[AgentTool]
[Description("Gets the weather for a city")]
public async Task<WeatherInfo> GetWeather(
    [Description("City name")] string city)
{
    // Implementation
}

// Registration
var toolFunc = AIFunctionFactory.Create(GetWeather);
var agent = client.CreateAIAgent(
    instructions: "...",
    tools: [toolFunc]
);
```

### 3. Workflows

Graph-based workflows for orchestration:

```csharp
// Sequential workflow
var workflow = new SequentialWorkflow()
    .AddStep(agent1)
    .AddStep(agent2)
    .AddStep(agent3);

// Parallel workflow
var workflow = new ParallelWorkflow()
    .AddBranch(agent1)
    .AddBranch(agent2);

// Conditional workflow
var workflow = new ConditionalWorkflow()
    .If(condition, thenAgent)
    .Else(elseAgent);
```

### 4. Middleware

Middleware can inspect and enrich requests and responses:

```csharp
agent.Use(async (context, next) =>
{
    // Before execution
    _logger.LogInformation("Request: {Prompt}", context.Prompt);

    await next();

    // After execution
    _logger.LogInformation("Response: {Response}", context.Response);
});
```

### 5. Persistence

Session state can be saved and restored:

```csharp
// Save
var threadState = thread.Serialize();
await store.SaveAsync(sessionId, threadState);

// Restore
var state = await store.LoadAsync(sessionId);
var thread = agent.DeserializeThread(state);
```

### 6. OpenTelemetry

Built-in observability support:

```csharp
services.AddOpenTelemetry()
    .WithTracing(tracing =>
    {
        tracing.AddSource("Microsoft.Agents.AI");
        tracing.AddConsoleExporter();
    });
```

## Comparison with Semantic Kernel

| Feature | Semantic Kernel | Agent Framework |
|---------|-----------------|-----------------|
| **Purpose** | General AI SDK | Agent-focused SDK |
| **Plugins** | Kernel Plugins | Agent Tools |
| **Orchestration** | Manual | Built-in workflows |
| **Multi-Agent** | Basic | Advanced patterns |
| **Persistence** | Manual | Built-in |
| **SK Compatibility** | N/A | Full migration path |

## Migration from Semantic Kernel

```csharp
// Before (Semantic Kernel)
var kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion("gpt-4o", endpoint, credentials)
    .Build();

kernel.Plugins.AddFromType<MyPlugin>();

var agent = new ChatCompletionAgent
{
    Kernel = kernel,
    Instructions = "You are helpful."
};

// After (Agent Framework)
var agent = new ChatClientAgent(chatClient, new ChatClientAgentOptions
{
    Name = "Assistant",
    Instructions = "You are helpful."
});

agent.AddTools<MyPlugin>();
```

## Resources

- [GitHub Repository](https://github.com/microsoft/agent-framework)
- [Official Documentation](https://learn.microsoft.com/en-us/agent-framework/)
- [Migration Guide](https://github.com/microsoft/agent-framework/blob/main/docs/migration/semantic-kernel.md)

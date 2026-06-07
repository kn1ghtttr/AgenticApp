# Semantic Kernel Integration

## Overview

Semantic Kernel is a Microsoft SDK for integrating AI models into applications. Microsoft Agent Framework builds on many of the same ideas and ecosystem components.

## Core Concepts

### 1. Kernel

The kernel is the central component that connects AI services, plugins, and memory:

```csharp
var kernel = Kernel.CreateBuilder()
    .AddAzureOpenAIChatCompletion("gpt-4o", endpoint, credentials)
    .AddAzureOpenAIEmbeddings("text-embedding-3-large", endpoint, credentials)
    .Build();
```

### 2. Plugins

Plugins are collections of functions that the AI can invoke:

```csharp
// Native functions (C# code)
public class WeatherPlugin
{
    [KernelFunction("get_weather")]
    [Description("Gets weather for a city")]
    public async Task<string> GetWeatherAsync(string city)
    {
        // Implementation
    }
}

// Prompt functions (prompt-based)
[KernelFunction("summarize")]
[Description("Summarizes text")]
public async Task<string> SummarizeAsync([Description("Text to summarize")] string text)
{
    // Uses a prompt template
}
```

### 3. Memory

Semantic Kernel supports vector-backed memory for RAG scenarios:

```csharp
// Memory configuration
var memory = new SemanticTextMemory(
    new VolatileMemoryStore(),
    new AzureOpenAITextEmbeddingGenerationService(...));

// Save
await memory.SaveInformationAsync("collection", text: "content", id: "id");

// Search
var results = await memory.SearchAsync("collection", query, limit: 3);
```

### 4. Planners

Planners allow AI to automatically build execution plans:

```csharp
// Function Calling Stepwise Planner
var planner = new FunctionCallingStepwisePlanner();

var plan = await planner.ExecuteAsync(kernel, "Book a flight and hotel");
// The AI decides which calls to make and in what order.
```

## Relationship to Agent Framework

Agent Framework can rely on concepts that are familiar to Semantic Kernel users:

```csharp
// Agent Framework can be configured around a chat client
var agent = new ChatClientAgent(chatClient, new ChatClientAgentOptions
{
    Instructions = "...",
    // Tools conceptually map to plugin-like capabilities
});
```

## Recommendations

- Use **Agent Framework** when you want an agent-first architecture and higher-level orchestration patterns.
- Use **Semantic Kernel** when you want a flexible AI SDK with direct control over prompts, plugins, and memory.
- The two approaches are compatible, and migration paths are possible depending on project needs.

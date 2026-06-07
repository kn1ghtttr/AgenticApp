# Agentic Application Patterns

## Contents

1. [Tool Calling](#1-tool-calling)
2. [Router / Intent Classification](#2-router--intent-classification)
3. [Multi-Agent Orchestration](#3-multi-agent-orchestration)
4. [RAG (Retrieval-Augmented Generation)](#4-rag-retrieval-augmented-generation)
5. [Map-Reduce Research](#5-map-reduce-research)
6. [Reflection & Self-Correction](#6-reflection--self-correction)
7. [Memory & Persistence](#7-memory--persistence)
8. [Human-in-the-Loop](#8-human-in-the-loop)

---

## 1. Tool Calling

An agent automatically selects and invokes tools based on the user request.

### How it works

```text
User: "What's the weather in Moscow?"
    ↓
The LLM analyzes the request and decides to call GetCurrentWeather
    ↓
Function call: GetCurrentWeather("Moscow")
    ↓
Result: { Temp: 15°C, Condition: "Cloudy" }
    ↓
The LLM forms the final answer: "It is 15°C and cloudy in Moscow..."
```

### Example implementation

```csharp
[Description("Gets the current weather for a specified city.")]
public async Task<WeatherInfo> GetCurrentWeather(
    [Description("The city name")] string city,
    CancellationToken ct = default)
{
    return await _weatherService.GetCurrentWeatherAsync(city, ct);
}
```

### When to use it

- API integrations such as weather, finance, or CRM systems
- Database access
- Code execution workflows
- External services that return structured data

---

## 2. Router / Intent Classification

A router analyzes the user request and forwards it to the most relevant specialized agent.

### How it works

```text
User: "What's the AAPL price?"
    ↓
The router analyzes keywords or intent signals
    ↓
Intent identified: "finance"
    ↓
The request is sent to FinancialAgent
```

### Example implementation

```csharp
public string RouteQuery(string query)
{
    var lowerQuery = query.ToLowerInvariant();

    if (lowerQuery.Contains("stock") || lowerQuery.Contains("price"))
        return "finance";

    if (lowerQuery.Contains("weather") || lowerQuery.Contains("temperature"))
        return "weather";

    if (lowerQuery.Contains("news") || lowerQuery.Contains("article"))
        return "news";

    return "general";
}
```

### Production improvements

- Use an LLM for intent classification
- Add confidence scoring
- Support fallback to a general agent
- Support multi-label classification for overlapping intents

---

## 3. Multi-Agent Orchestration

This pattern coordinates several specialized agents to solve complex tasks.

### Common orchestration shapes

#### A. Supervisor + Specialists

```text
         ┌──────────────┐
         │  Supervisor  │ ← Router / Orchestrator
         └──────┬───────┘
                │
    ┌───────────┼───────────┐
    ▼           ▼           ▼
┌────────┐ ┌──────────┐ ┌────────┐
│Weather │ │Financial │ │  News  │
│ Agent  │ │  Agent   │ │ Agent  │
└────────┘ └──────────┘ └────────┘
```

#### B. Parallel execution (Map)

```text
User: "Analyze how weather affects stocks"
    ↓
Orchestrator
    ↓
Weather Agent   Financial Agent   News Agent
    ↓                ↓               ↓
             Combined synthesis
```

### Example implementation

```csharp
var tasks = new List<Task<(string AgentName, string Result)>>();

tasks.Add(ExecuteNamedAgentWithNameAsync("Weather", _weatherAgent, query, ct));
tasks.Add(ExecuteNamedAgentWithNameAsync("Financial", _financialAgent, query, ct));
tasks.Add(ExecuteNamedAgentWithNameAsync("News", _newsResearchAgent, query, ct));

var results = await Task.WhenAll(tasks);
var synthesis = SynthesizeResults(results);
```

---

## 4. RAG (Retrieval-Augmented Generation)

RAG enriches the agent with relevant information from an external store before the final answer is produced.

### How it works

```text
User: "How do I reset my password?"
    ↓
Search the vector store or knowledge base
    ↓
Retrieve the best matching documents
    ↓
Inject the retrieved context into the response flow
    ↓
Return an answer grounded in the retrieved knowledge
```

### Example implementation

```csharp
var results = await _vectorStore.SearchAsync(query, topK: 3);
var context = string.Join("\n", results.Select(r => r.Content));
```

### Vector store options for production

- **Azure AI Search** - fully managed
- **Pinecone** - high-performance hosted vector database
- **Qdrant** - open-source and self-hosted friendly
- **PostgreSQL + pgvector** - SQL-friendly vector search

---

## 5. Map-Reduce Research

This pattern is useful for deeper research tasks that must gather and merge information from several sources.

### Stages

1. **Decomposition** - split the topic into subproblems
2. **Map** - run the subproblems in parallel
3. **Reduce** - combine the results into a single report

### Example implementation

```csharp
public async Task<ResearchReport> ExecuteResearchAsync(string topic)
{
    var agents = DetermineResearchAgents(topic);

    var tasks = agents.Select(a => a.ExecuteAsync(topic));
    var results = await Task.WhenAll(tasks);

    return new ResearchReport
    {
        Topic = topic,
        KeyFindings = results.ToList(),
        // ...
    };
}
```

---

## 6. Reflection & Self-Correction

In this pattern, the agent critiques its own output and iterates toward a better answer.

### Simple example

```csharp
var draft = await agent.RunAsync(query, thread);

var critique = await agent.RunAsync(
    $"Critique this response and identify any errors: {draft}",
    thread);

var final = await agent.RunAsync(
    $"Improve the response based on this critique: {critique}",
    thread);
```

---

## 7. Memory & Persistence

### Memory types

| Type | Description | Example |
|------|-------------|---------|
| Short-term | Current conversation context | Chat thread |
| Long-term | Vector stores, databases | Pinecone, Cosmos DB |
| Episodic | Interaction history | Session logs |
| Semantic | Facts and knowledge | Knowledge base |

### Persistence example

```csharp
var threadState = thread.Serialize();
await _repository.SaveAsync(sessionId, threadState);

var state = await _repository.LoadAsync(sessionId);
var thread = agent.DeserializeThread(state);
```

---

## 8. Human-in-the-Loop

Human approval is valuable for critical decisions or potentially risky actions.

### Common scenarios

- **Action approval** - "Send this email?"
- **Clarification** - "Please clarify what you mean by..."
- **Result review** - "Please review the generated report"

### Example implementation

```csharp
public async Task<string> ExecuteWithApprovalAsync(string query)
{
    var plan = await agent.RunAsync($"Create a plan for: {query}");

    Console.WriteLine($"Plan: {plan}");
    Console.Write("Approve? (yes/no): ");
    var approval = Console.ReadLine();

    if (approval?.ToLower() != "yes")
        return "Execution cancelled by user.";

    return await agent.RunAsync($"Execute approved plan: {plan}");
}
```

---

## Pattern Selection Guide

| Task | Recommended pattern |
|------|---------------------|
| API integration | Tool Calling |
| Multiple domains | Router + Multi-Agent |
| Deep analysis | Map-Reduce Research |
| Documentation / FAQ | RAG |
| Autonomous task refinement | Reflection + Self-Correction |
| Critical operations | Human-in-the-Loop |
| Long-running sessions | Memory & Persistence |

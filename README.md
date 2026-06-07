# AgenticApp - .NET Agentic AI Application

A complete **agentic application** sample built on **.NET 10** with an **ASP.NET Core Web API** host, local-first demo runtime, and optional **Azure OpenAI** response generation.

## What is an Agentic App?

An **agentic application** is a system where AI agents can plan, decide, and execute tasks by combining tools, memory, and orchestration. Unlike a simple chatbot, an agentic app can:

- **Call tools** when specific data or actions are required
- **Route requests** to domain-specific agents
- **Use memory / retrieval** to ground answers in a knowledge base
- **Coordinate multiple agents** for more complex tasks
- **Synthesize results** into a final answer or report

## Architecture

```text
AgenticApp/
├── src/
│   ├── AgenticApp.Core/              # Models and interfaces
│   │   ├── Models/                   # DTOs: WeatherInfo, StockQuote, etc.
│   │   └── Services/                 # Contracts: IWeatherService, IAgentOrchestrator, etc.
│   │
│   ├── AgenticApp.Infrastructure/    # Implementations, tools, vector store, configuration
│   │   ├── Services/                 # Mock external services + AI response providers
│   │   ├── Tools/                    # Tool wrappers used by agents
│   │   ├── VectorStore/              # In-memory RAG store for the demo
│   │   └── Configuration/            # Runtime option factory
│   │
│   ├── AgenticApp.Workflows/         # Agents and orchestration
│   │   ├── Agents/                   # Specialized agents
│   │   └── Orchestration/            # Routing and multi-agent coordination
│   │
│   └── AgenticApp.Api/               # ASP.NET Core Web API host
│       ├── Program.cs                # HTTP pipeline and minimal API endpoints
│       ├── ServiceCollectionExtensions.cs # DI registration via AddAgenticAppServices()
│       ├── appsettings.json          # Local/Azure runtime settings
│       └── Properties/launchSettings.json
│
├── tests/AgenticApp.Tests/           # Unit tests
└── docs/                             # Additional documentation
```

## Technology Stack

| Component | Technology |
|-----------|------------|
| .NET runtime | .NET 10 |
| Hosting / API | ASP.NET Core Minimal API |
| AI runtime | Local demo mode / optional Azure OpenAI |
| Orchestration | Router + multi-agent orchestration |
| Knowledge retrieval | In-memory vector store (demo RAG) |
| Testing | xUnit, Moq, FluentAssertions |

## Implemented Agentic AI Patterns

### 1. Tool Calling
Agents delegate domain work to tool classes that encapsulate reusable operations.

```csharp
[Description("Gets the current weather for a specified city.")]
public async Task<WeatherInfo> GetCurrentWeather(
    [Description("The city name, e.g. 'Moscow', 'New York'")] string city,
    CancellationToken cancellationToken = default)
{
    return await _weatherService.GetCurrentWeatherAsync(city, cancellationToken);
}
```

### 2. Router / Intent Classification
The router inspects the query and sends it to the most relevant specialized agent.

```csharp
var route = _router.RouteQuery("What's the AAPL stock price?");
// route == "finance"
```

### 3. Multi-Agent Orchestration
The orchestrator decides whether to:

- run a **single specialized agent** for a focused task, or
- run **multi-agent research** and synthesize a combined result

### 4. RAG (Retrieval-Augmented Generation)
The support agent uses a local knowledge base search to ground support answers.

```csharp
var results = await _vectorStore.SearchAsync(query, topK: 3);
```

### 5. Local-First Runtime with Optional Cloud Enhancement
The application works out of the box in `Local` mode and can optionally use Azure OpenAI to improve final response generation when configured.

## Quick Start

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- An [Azure OpenAI](https://azure.microsoft.com/products/ai-services/openai-service/) resource only if you want to enable `Azure` mode

### Runtime Modes

- `Local` - works out of the box with no external secrets
- `Azure` - uses Azure OpenAI for final answer generation when endpoint/model configuration is present

`Local` is the default mode.

### Build and Run

```powershell
dotnet build
dotnet run --project src/AgenticApp.Api/AgenticApp.Api.csproj
```

By default the API is configured to run locally on:

- `http://localhost:5078`
- `https://localhost:7078`

### API Endpoints

- `GET /` - API info and available endpoints
- `GET /health` - health check
- `GET /api/runtime` - current runtime configuration
- `GET /openapi/v1.json` - OpenAPI document
- `GET /swagger` - Swagger UI
- `POST /api/agent/execute` - execute an agent request
- `POST /api/agent/research` - run multi-agent research

### Swagger UI

After starting the API, open:

- `http://localhost:5078/swagger`
- `https://localhost:7078/swagger`

The interactive Swagger UI is backed by `Swashbuckle.AspNetCore`, while the service registration is centralized in `src/AgenticApp.Api/ServiceCollectionExtensions.cs` through `AddAgenticAppServices()`.

### Example API Calls

#### Health check

```powershell
Invoke-RestMethod -Method Get -Uri "http://localhost:5078/health"
```

#### Execute an agent request

```powershell
$body = @{
  query = "How do I reset my password?"
  sessionId = "demo-session"
  context = @{}
} | ConvertTo-Json

Invoke-RestMethod -Method Post -Uri "http://localhost:5078/api/agent/execute" -ContentType "application/json" -Body $body
```

#### Run research

```powershell
$body = @{
  topic = "weather impact on stock market"
} | ConvertTo-Json

Invoke-RestMethod -Method Post -Uri "http://localhost:5078/api/agent/research" -ContentType "application/json" -Body $body
```

### Optional Azure OpenAI Configuration

You can configure Azure mode through environment variables.

#### Linux / macOS

```bash
export AGENTIC_APP_MODE="Azure"
export AZURE_OPENAI_ENDPOINT="https://your-resource.openai.azure.com/"
export AZURE_OPENAI_API_KEY="your-api-key"
export AZURE_OPENAI_MODEL_NAME="gpt-4o"
```

#### Windows PowerShell

```powershell
$env:AGENTIC_APP_MODE="Azure"
$env:AZURE_OPENAI_ENDPOINT="https://your-resource.openai.azure.com/"
$env:AZURE_OPENAI_API_KEY="your-api-key"
$env:AZURE_OPENAI_MODEL_NAME="gpt-4o"
```

Or edit `src/AgenticApp.Api/appsettings.json`:

```json
{
  "Runtime": {
    "Mode": "Azure"
  },
  "AzureOpenAI": {
    "Endpoint": "https://your-resource.openai.azure.com/",
    "ApiKey": "your-api-key",
    "ModelName": "gpt-4o",
    "EmbeddingModel": "text-embedding-3-large"
  }
}
```

## Web API Usage

The API exposes the same orchestration features that previously existed in the console flow, now over HTTP:

- weather requests
- financial requests
- news research
- support / RAG lookups
- multi-agent research workflows

## Example Queries

### Weather

```text
What's the weather in Moscow and London? Compare them.
Get a 5-day forecast for Paris.
```

### Finance

```text
Get prices for AAPL, MSFT, TSLA
Analyze portfolio: [{"symbol":"AAPL","quantity":100},{"symbol":"MSFT","quantity":50}]
```

### News Research

```text
Research the latest news about artificial intelligence
```

### Support / RAG

```text
How do I reset my password?
How do I update my payment information?
```

### Multi-Agent Request

```text
Analyze the impact of weather on stock market performance with recent news context
```

## Tests

```powershell
dotnet test
```

## Documentation

- [Agentic application patterns](docs/agentic-patterns.md)
- [Microsoft Agent Framework](docs/microsoft-agent-framework.md)
- [Semantic Kernel integration](docs/semantic-kernel.md)

## License

MIT

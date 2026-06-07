using Microsoft.Extensions.Logging;

namespace AgenticApp.Workflows.Orchestration;

/// <summary>
/// Router that determines which agent should receive a request.
/// 
/// Pattern: Router / Intent Classification
/// Analyzes the user request and selects the appropriate specialized agent.
/// 
/// In production, this could call an LLM for intent classification
/// or use a more advanced system with confidence scoring.
/// </summary>
public class AgentRouter(ILogger<AgentRouter> logger)
{
    // Keywords used for intent detection.
    private static readonly Dictionary<string, string[]> IntentKeywords = new()
    {
        ["weather"] = new[] { "weather", "temperature", "forecast", "rain", "sunny", "cloudy", "snow", "wind", "celsius", "fahrenheit", "погода", "температура", "прогноз" },
        ["finance"] = new[] { "stock", "price", "shares", "portfolio", "ticker", "market", "invest", "aapl", "msft", "tsla", "nvda", "акция", "котировка", "портфель", "биржа" },
        ["news"] = new[] { "news", "article", "headline", "recent", "latest", "report", "technology", "tech", "media", "press", "новости", "статья", "события", "технолог" },
        ["support"] = new[] { "help", "support", "faq", "password", "account", "billing", "subscription", "issue", "problem", "помощь", "поддержка", "пароль", "аккаунт" },
    };

    /// <summary>
    /// Determines the agent type for handling a request.
    /// </summary>
    public string RouteQuery(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        var scores = new Dictionary<string, int>();

        foreach (var (intent, keywords) in IntentKeywords)
        {
            var score = keywords.Count(lowerQuery.Contains);
            if (score > 0)
            {
                scores[intent] = score;
            }
        }

        if (scores.Count == 0)
        {
            logger.LogInformation("No specific intent detected, routing to default agent");
            return "general";
        }

        var bestMatch = scores.OrderByDescending(s => s.Value).First();
        logger.LogInformation("Query routed to '{Agent}' with score {Score}", bestMatch.Key, bestMatch.Value);
        
        return bestMatch.Key;
    }

    /// <summary>
    /// Determines whether a request requires multi-agent research.
    /// </summary>
    public static bool IsMultiAgentResearch(string query)
    {
        var lowerQuery = query.ToLowerInvariant();
        
        // Indicators of a complex request that requires multiple agents.
        var researchIndicators = new[]
        {
            "research", "analyze", "compare", "impact of", "effect on",
            "how does", "what is the relationship", "correlation between",
            "investigate", "study", "report on", "analyze and compare"
        };

        var hasResearchIntent = researchIndicators.Any(lowerQuery.Contains);
        var multipleDomains = IntentKeywords.Count(kvp => 
            kvp.Value.Any(lowerQuery.Contains)) > 1;

        return hasResearchIntent || multipleDomains;
    }
}

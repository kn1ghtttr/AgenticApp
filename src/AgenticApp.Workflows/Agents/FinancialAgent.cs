using Microsoft.Extensions.Logging;
using System.Runtime.CompilerServices;
using AgenticApp.Core.Services;
using AgenticApp.Infrastructure.Tools;

namespace AgenticApp.Workflows.Agents;

/// <summary>
/// Financial agent for stocks and portfolios.
/// 
/// Pattern: Domain Specialist Agent
/// Specialized agent with deep knowledge of the financial domain.
/// </summary>
public class FinancialAgent
{
    private const string SystemPrompt = "You are a financial assistant. Summarize the provided stock or portfolio data clearly, include a short risk disclaimer, and do not invent prices.";

    private readonly StockTools _stockTools;
    private readonly IAiResponseGenerator _aiResponseGenerator;
    private readonly ILogger<FinancialAgent> _logger;

    public FinancialAgent(StockTools stockTools, IAiResponseGenerator aiResponseGenerator, ILogger<FinancialAgent> logger)
    {
        _stockTools = stockTools;
        _aiResponseGenerator = aiResponseGenerator;
        _logger = logger;

        _logger.LogInformation("FinancialAgent initialized. External AI available: {IsAvailable}", _aiResponseGenerator.IsAvailable);
    }

    public async Task<string> ExecuteAsync(string query, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("FinancialAgent processing: {Query}", query);

        if (TryExtractPortfolioJson(query, out var holdingsJson))
        {
            var analysis = await _stockTools.AnalyzePortfolio(holdingsJson, cancellationToken);
            return await TryGenerateCloudResponseAsync(query, analysis, cancellationToken) ?? analysis;
        }

        var symbols = ExtractSymbols(query);
        if (symbols.Count > 1)
        {
            var prices = await _stockTools.GetStockPrices(string.Join(',', symbols), cancellationToken);
            return await TryGenerateCloudResponseAsync(query, prices, cancellationToken) ?? prices;
        }

        var symbol = symbols.FirstOrDefault() ?? "MSFT";
        var quote = await _stockTools.GetStockPrice(symbol, cancellationToken);
        var summary = $"{quote.Symbol} ({quote.CompanyName}): ${quote.CurrentPrice:F2} ({quote.Change:+#.00;-#.00;0.00}, {quote.ChangePercent:F2}%). Informational only, not investment advice.";
        return await TryGenerateCloudResponseAsync(query, summary, cancellationToken) ?? summary;
    }

    public async IAsyncEnumerable<string> ExecuteStreamingAsync(string query, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        yield return await ExecuteAsync(query, cancellationToken);
    }

    private static List<string> ExtractSymbols(string query)
    {
        return System.Text.RegularExpressions.Regex.Matches(query.ToUpperInvariant(), @"\b[A-Z]{1,5}\b")
            .Select(match => match.Value)
            .Where(value => value is not "JSON")
            .Distinct()
            .ToList();
    }

    private static bool TryExtractPortfolioJson(string query, out string holdingsJson)
    {
        var start = query.IndexOf('[');
        var end = query.LastIndexOf(']');
        if (start >= 0 && end > start)
        {
            holdingsJson = query[start..(end + 1)];
            return true;
        }

        holdingsJson = string.Empty;
        return false;
    }

    private Task<string?> TryGenerateCloudResponseAsync(string query, string context, CancellationToken cancellationToken)
    {
        return _aiResponseGenerator.GenerateAsync(SystemPrompt, query, context, cancellationToken);
    }
}

using System.ComponentModel;
using AgenticApp.Core.Models;
using AgenticApp.Core.Services;
using Microsoft.Extensions.Logging;

namespace AgenticApp.Infrastructure.Tools;

/// <summary>
/// Tools for working with financial data.
/// The agent automatically selects the appropriate tool based on the user request.
/// </summary>
public class StockTools
{
    private readonly IStockService _stockService;
    private readonly ILogger<StockTools> _logger;

    public StockTools(IStockService stockService, ILogger<StockTools> logger)
    {
        _stockService = stockService;
        _logger = logger;
    }

    /// <summary>
    /// Gets the current stock quote by ticker.
    /// </summary>
    [Description("Gets the current stock price and change information for a given ticker symbol.")]
    public async Task<StockQuote> GetStockPrice(
        [Description("Stock ticker symbol, e.g. 'AAPL', 'MSFT', 'TSLA', 'GOOGL'")] 
        string symbol,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Agent tool called: GetStockPrice for {Symbol}", symbol);
        return await _stockService.GetQuoteAsync(symbol, cancellationToken);
    }

    /// <summary>
    /// Gets quotes for multiple stocks at once.
    /// </summary>
    [Description("Gets current prices for multiple stock symbols at once. Returns a formatted summary.")]
    public async Task<string> GetStockPrices(
        [Description("Comma-separated ticker symbols, e.g. 'AAPL,MSFT,GOOGL'")] 
        string symbols,
        CancellationToken cancellationToken = default)
    {
        var symbolList = symbols.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        _logger.LogInformation("Agent tool called: GetStockPrices for {Symbols}", string.Join(", ", symbolList));
        
        var quotes = await _stockService.GetBatchQuotesAsync(symbolList, cancellationToken);
        
        var lines = quotes.Select(q => 
            $"{q.Symbol} ({q.CompanyName}): ${q.CurrentPrice:F2} ({q.Change:+#.00;-#.00;0.00}, {q.ChangePercent:F2}%)");
        
        return string.Join("\n", lines);
    }

    /// <summary>
    /// Analyzes a stock portfolio and calculates total value and P&L.
    /// </summary>
    [Description("Analyzes a stock portfolio. Accepts JSON array of holdings with symbol and quantity.")]
    public async Task<string> AnalyzePortfolio(
        [Description("JSON array of portfolio holdings, e.g. [{\"symbol\":\"AAPL\",\"quantity\":100},{\"symbol\":\"MSFT\",\"quantity\":50}]")] 
        string holdingsJson,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Agent tool called: AnalyzePortfolio");
        
        try
        {
            var holdings = System.Text.Json.JsonSerializer.Deserialize<List<PortfolioHolding>>(holdingsJson);
            if (holdings == null || holdings.Count == 0)
                return "No valid holdings found in the provided data.";
            
            var symbols = holdings.Select(h => h.Symbol).ToArray();
            var quotes = await _stockService.GetBatchQuotesAsync(symbols, cancellationToken);
            
            var totalValue = 0m;
            var lines = new List<string> { "Portfolio Analysis:", "==================" };
            
            foreach (var holding in holdings)
            {
                var quote = quotes.FirstOrDefault(q => q.Symbol == holding.Symbol.ToUpperInvariant());
                if (quote != null)
                {
                    var value = quote.CurrentPrice * holding.Quantity;
                    totalValue += value;
                    lines.Add($"{holding.Symbol}: {holding.Quantity} shares @ ${quote.CurrentPrice:F2} = ${value:N2}");
                }
                else
                {
                    lines.Add($"{holding.Symbol}: Unable to retrieve price");
                }
            }
            
            lines.Add($"\nTotal Portfolio Value: ${totalValue:N2}");
            return string.Join("\n", lines);
        }
        catch (Exception ex)
        {
            return $"Error analyzing portfolio: {ex.Message}";
        }
    }

    private class PortfolioHolding
    {
        public string Symbol { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }
}

using AgenticApp.Core.Models;
using AgenticApp.Core.Services;

namespace AgenticApp.Infrastructure.Services;

/// <summary>
/// Mock implementation of the stock quote service.
/// </summary>
public class MockStockService : IStockService
{
    private static readonly Random Random = new();

    private static readonly Dictionary<string, (string Name, decimal BasePrice)> KnownStocks = new()
    {
        ["AAPL"] = ("Apple Inc.", 185.50m),
        ["MSFT"] = ("Microsoft Corporation", 420.25m),
        ["GOOGL"] = ("Alphabet Inc.", 175.80m),
        ["AMZN"] = ("Amazon.com Inc.", 185.00m),
        ["TSLA"] = ("Tesla, Inc.", 245.60m),
        ["NVDA"] = ("NVIDIA Corporation", 880.00m),
        ["META"] = ("Meta Platforms, Inc.", 505.00m),
        ["JPM"] = ("JPMorgan Chase & Co.", 200.00m),
        ["V"] = ("Visa Inc.", 280.00m),
        ["WMT"] = ("Walmart Inc.", 165.00m),
    };

    public Task<StockQuote> GetQuoteAsync(string symbol, CancellationToken cancellationToken = default)
    {
        symbol = symbol.ToUpperInvariant().Trim();
        
        if (KnownStocks.TryGetValue(symbol, out var stock))
        {
            var change = (decimal)(Random.NextDouble() * 20 - 10);
            return Task.FromResult(new StockQuote
            {
                Symbol = symbol,
                CompanyName = stock.Name,
                CurrentPrice = stock.BasePrice + change,
                Change = change,
                ChangePercent = change / stock.BasePrice * 100,
                RetrievedAt = DateTime.UtcNow
            });
        }

        // Generate random data for unknown tickers
        var basePrice = (decimal)(Random.NextDouble() * 500 + 50);
        var unknownChange = (decimal)(Random.NextDouble() * 20 - 10);
        return Task.FromResult(new StockQuote
        {
            Symbol = symbol,
            CompanyName = $"{symbol} Corp.",
            CurrentPrice = basePrice + unknownChange,
            Change = unknownChange,
            ChangePercent = unknownChange / basePrice * 100,
            RetrievedAt = DateTime.UtcNow
        });
    }

    public async Task<List<StockQuote>> GetBatchQuotesAsync(string[] symbols, CancellationToken cancellationToken = default)
    {
        var tasks = symbols.Select(s => GetQuoteAsync(s, cancellationToken));
        return [.. await Task.WhenAll(tasks)];
    }
}

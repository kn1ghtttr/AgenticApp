using AgenticApp.Core.Models;

namespace AgenticApp.Core.Services;

/// <summary>
/// Service for retrieving stock quotes.
/// </summary>
public interface IStockService
{
    Task<StockQuote> GetQuoteAsync(string symbol, CancellationToken cancellationToken = default);
    Task<List<StockQuote>> GetBatchQuotesAsync(string[] symbols, CancellationToken cancellationToken = default);
}

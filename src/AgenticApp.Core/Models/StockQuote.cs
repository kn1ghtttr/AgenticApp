namespace AgenticApp.Core.Models;

/// <summary>
/// Stock quote for the financial agent.
/// </summary>
public class StockQuote
{
    public required string Symbol { get; set; }
    public string? CompanyName { get; set; }
    public decimal CurrentPrice { get; set; }
    public decimal Change { get; set; }
    public decimal ChangePercent { get; set; }
    public DateTime RetrievedAt { get; set; } = DateTime.UtcNow;
}

using AgenticApp.Infrastructure.Services;
using Xunit;

namespace AgenticApp.Tests;

/// <summary>
/// Tests for infrastructure services.
/// </summary>
public class ServiceTests
{
    [Fact]
    public async Task MockWeatherService_Returns_Valid_Data()
    {
        var service = new MockWeatherService();
        var result = await service.GetCurrentWeatherAsync("Moscow");

        Assert.NotNull(result);
        Assert.Equal("Moscow", result.City);
        Assert.True(result.Temperature > -20 && result.Temperature < 50);
        Assert.NotNull(result.Condition);
    }

    [Fact]
    public async Task MockWeatherService_Returns_Forecast()
    {
        var service = new MockWeatherService();
        var result = await service.GetForecastAsync("London", 5);

        Assert.NotNull(result);
        Assert.Equal(5, result.Count);
    }

    [Theory]
    [InlineData("AAPL")]
    [InlineData("MSFT")]
    [InlineData("TSLA")]
    public async Task MockStockService_Returns_Known_Stocks(string symbol)
    {
        var service = new MockStockService();
        var result = await service.GetQuoteAsync(symbol);

        Assert.NotNull(result);
        Assert.Equal(symbol, result.Symbol);
        Assert.True(result.CurrentPrice > 0);
    }

    [Fact]
    public async Task MockStockService_Returns_Unknown_Stocks()
    {
        var service = new MockStockService();
        var result = await service.GetQuoteAsync("UNKNOWN");

        Assert.NotNull(result);
        Assert.Equal("UNKNOWN", result.Symbol);
        Assert.True(result.CurrentPrice > 0);
    }

    [Fact]
    public async Task MockNewsService_Returns_Articles()
    {
        var service = new MockNewsService();
        var result = await service.SearchNewsAsync("artificial intelligence");

        Assert.NotNull(result);
        Assert.True(result.Count > 0);
        Assert.All(result, static article =>
        {
            Assert.NotNull(article.Title);
            Assert.NotNull(article.Url);
        });
    }
}

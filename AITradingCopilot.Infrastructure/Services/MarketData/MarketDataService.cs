using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Infrastructure.Services.MarketData;

public class MarketDataService : IMarketDataService
{
    private readonly IMarketDataProvider _provider;

    public MarketDataService(IMarketDataProvider provider)
    {
        _provider = provider;
    }

    public async Task<StockPriceData> GetHistoricalDataAsync(string symbol)
    {
        // data for stock/ticker since months
        var from = DateTime.UtcNow.AddMonths(-12);
        var to = DateTime.UtcNow;

        return await _provider.GetHistoricalDataAsync(symbol, from, to);
    }
}
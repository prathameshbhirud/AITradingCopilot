using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IMarketDataService
{
    Task<StockPriceData> GetHistoricalDataAsync(string symbol);
}
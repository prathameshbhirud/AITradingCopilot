using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IMarketDataProvider
{
    Task<StockPriceData> GetHistoricalDataAsync(string symbol, DateTime from, DateTime to);
}
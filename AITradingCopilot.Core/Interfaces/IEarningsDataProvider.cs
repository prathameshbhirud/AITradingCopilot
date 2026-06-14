using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IEarningsDataProvider
{
    Task<EarningsData> GetEarningsDataAsync(string symbol);
}
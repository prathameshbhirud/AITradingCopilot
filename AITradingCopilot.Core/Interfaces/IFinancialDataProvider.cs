using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IFinancialDataProvider
{
    Task<FinancialData> GetFinancialDataAsync(string symbol);
}
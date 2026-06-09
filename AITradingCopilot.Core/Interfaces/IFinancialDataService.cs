using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IFinancialDataService
{
    Task<FinancialMetrics> GetFinancialMetricsAsync(string symbol);
}
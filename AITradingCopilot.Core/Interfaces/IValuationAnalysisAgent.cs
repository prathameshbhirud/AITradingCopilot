using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IValuationAnalysisAgent
{
    Task<ValuationAnalysisResult> AnalyzeAsync(FinancialMetrics metrics);
}
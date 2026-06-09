using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IFinancialAnalysisAgent
{
    Task<FinancialAnalysisResult> AnalyzeAsync(FinancialMetrics metrics);
}
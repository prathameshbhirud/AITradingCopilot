using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IEarningsAnalysisAgent
{
    Task<EarningsAnalysisResult> AnalyzeAsync(EarningsData earningsData);
}
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IRiskAnalysisAgent
{
    Task<RiskAnalysisResult> AnalyzeAsync(TechnicalAnalysisResult technical, decimal capital, decimal riskPercentage);
}
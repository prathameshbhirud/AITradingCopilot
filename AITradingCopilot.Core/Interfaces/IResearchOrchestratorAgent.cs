using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IResearchOrchestratorAgent
{
    Task<ResearchRecommendation> AnalyzeAsync(string symbol, decimal capital, decimal riskPercentage);
}
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IResearchReportGeneratorAgent
{
    Task<ResearchReport> GenerateAsync(ResearchRecommendation recommendation);
}
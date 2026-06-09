using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Agents.Risk;

public class RiskAnalysisAgent : IRiskAnalysisAgent
{
    public Task<RiskAnalysisResult> AnalyzeAsync(TechnicalAnalysisResult technical, decimal capital, decimal riskPercentage)
    {
        var capitalRisk = capital * (riskPercentage / 100);

        var perShareRisk = technical.Entry - technical.StopLoss;

        if (perShareRisk <= 0)
        {
            throw new InvalidOperationException("Invalid stop loss calculation.");
        }

        var positionSize = (int)Math.Floor(capitalRisk / perShareRisk);

        var capitalRequired = positionSize * technical.Entry;

        var notes = new List<string>();

        var recommendation = GetRecommendation(technical, capitalRequired, capital, notes);

        return Task.FromResult(new RiskAnalysisResult
            {
                Capital = capital,
                RiskPercentage = riskPercentage,
                RiskAmount = decimal.Round(capitalRisk, 2),
                PositionSize = positionSize,
                CapitalRequired = decimal.Round(capitalRequired, 2),
                MaxLoss = decimal.Round(positionSize * perShareRisk, 2),
                RiskRewardRatio = technical.RiskRewardRatio,
                Recommendation = recommendation,
                Notes = notes
            });
    }

    private static string GetRecommendation(
        TechnicalAnalysisResult technical,
        decimal capitalRequired,
        decimal availableCapital,
        List<string> notes)
    {
        if (!technical.IsTradeCandidate)
        {
            notes.Add("Trade candidate criteria not met.");
            return "Avoid";
        }

        if (technical.RiskRewardRatio < 1.5m)
        {
            notes.Add("Risk reward below minimum threshold.");
            return "Avoid";
        }

        if (capitalRequired > availableCapital)
        {
            notes.Add("Insufficient capital for ideal position size.");
            return "Reduce Position";
        }

        notes.Add("Risk parameters acceptable.");

        return "Take Trade";
    }
}
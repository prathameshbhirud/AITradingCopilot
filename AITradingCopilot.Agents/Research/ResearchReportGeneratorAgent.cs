using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Agents.Research;

public class ResearchReportGeneratorAgent : IResearchReportGeneratorAgent
{
    public Task<ResearchReport> GenerateAsync(ResearchRecommendation recommendation)
    {
        var report =new ResearchReport
            {
                Symbol = recommendation.Symbol,
                GeneratedOn = DateTime.UtcNow,
                ExecutiveSummary = GenerateExecutiveSummary(recommendation),
                FinancialAnalysis = GenerateFinancialSection(recommendation),
                ValuationAnalysis = GenerateValuationSection(recommendation),
                EarningsAnalysis = GenerateEarningsSection(recommendation),
                TechnicalAnalysis = GenerateTechnicalSection(recommendation),
                RiskAnalysis = GenerateRiskSection(recommendation),
                FinalVerdict = GenerateFinalVerdict(recommendation)
            };

        return Task.FromResult(report);
    }

    private static string GenerateExecutiveSummary(ResearchRecommendation recommendation)
    {
        return
            $"""
            {recommendation.Symbol} currently carries an overall score of {recommendation.OverallScore}/100.

            The company demonstrates {recommendation.Financial?.Verdict.ToLower()} financial quality,
            {recommendation.Earnings?.Verdict.ToLower()} earnings momentum,
            and is currently {recommendation.Valuation?.Verdict.ToLower()}.

            Technical conditions remain {recommendation.Technical?.TechnicalVerdict.ToLower()}.

            Current recommendation: {recommendation.Action}.
            """;
    }

    private static string GenerateFinancialSection(ResearchRecommendation recommendation)
    {
        var financial = recommendation.Financial;

        return
            $"""
            Financial Score: {financial?.Score}

            Verdict: {financial?.Verdict}

            Key Strengths:

            {string.Join(Environment.NewLine,
                financial?.Strengths ?? [])}

            Summary:

            {financial?.Summary}
            """;
    }

    private static string GenerateValuationSection(ResearchRecommendation recommendation)
    {
        var valuation = recommendation.Valuation;

        return
            $"""
            Valuation Score: {valuation?.Score}

            Verdict: {valuation?.Verdict}

            PE: {valuation?.PE}

            Forward PE: {valuation?.ForwardPE}

            Price To Book: {valuation?.PriceToBook}

            EV/EBITDA: {valuation?.EVEBITDA}

            Summary:

            {valuation?.Summary}
            """;
    }

    private static string GenerateEarningsSection(ResearchRecommendation recommendation)
    {
        var earnings = recommendation.Earnings;

        return
            $"""
            Earnings Score: {earnings?.Score}

            Verdict: {earnings?.Verdict}

            Strengths:

            {string.Join(Environment.NewLine,
                earnings?.Strengths ?? [])}

            Summary:

            {earnings?.Summary}
            """;
    }

    private static string GenerateTechnicalSection(ResearchRecommendation recommendation)
    {
        var technical = recommendation.Technical;

        return
            $"""
            Technical Score: {technical?.Score}

            Verdict: {technical?.TechnicalVerdict}

            Long-Term Trend: {technical?.LongTermTrend}

            Medium-Term Trend: {technical?.MediumTermTrend}

            Short-Term Trend: {technical?.ShortTermTrend}

            RSI: {technical?.Rsi}

            Risk Reward Ratio: {technical?.RiskRewardRatio}

            Trade Quality: {technical?.TradeQuality}
            """;
    }

    private static string GenerateRiskSection(ResearchRecommendation recommendation)
    {
        var risk = recommendation.Risk;

        return
            $"""
            Recommendation: {risk?.Recommendation}

            Position Size: {risk?.PositionSize}

            Capital Required: {risk?.CapitalRequired}

            Maximum Loss: {risk?.MaxLoss}

            Risk Reward Ratio: {risk?.RiskRewardRatio}

            Notes:

            {string.Join(Environment.NewLine,
                risk?.Notes ?? [])}
            """;
    }

    private static string GenerateFinalVerdict(ResearchRecommendation recommendation)
    {
        return
            $"""
            Final Rating: {recommendation.Verdict}

            Grade: {recommendation.RecommendationGrade}

            Action: {recommendation.Action}

            Trade Setup:

            Entry: {recommendation.TradePlan?.Entry}

            Stop Loss: {recommendation.TradePlan?.StopLoss}

            Risk Reward: {recommendation.TradePlan?.RiskRewardRatio}

            Trade Quality: {recommendation.TradePlan?.TradeQuality}
            """;
    }
}
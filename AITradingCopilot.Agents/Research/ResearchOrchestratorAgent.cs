using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Agents.Research;

public class ResearchOrchestratorAgent
    : IResearchOrchestratorAgent
{
    private readonly IMarketDataService _marketData;
    private readonly IFinancialDataService _financialData;
    private readonly IEarningsDataProvider _earningsProvider;

    private readonly ITechnicalAnalysisAgent _technicalAgent;
    private readonly IFinancialAnalysisAgent _financialAgent;
    private readonly IValuationAnalysisAgent _valuationAgent;
    private readonly IEarningsAnalysisAgent _earningsAgent;
    private readonly IRiskAnalysisAgent _riskAgent;

    public ResearchOrchestratorAgent(
        IMarketDataService marketData,
        IFinancialDataService financialData,
        IEarningsDataProvider earningsProvider,
        ITechnicalAnalysisAgent technicalAgent,
        IFinancialAnalysisAgent financialAgent,
        IValuationAnalysisAgent valuationAgent,
        IEarningsAnalysisAgent earningsAgent,
        IRiskAnalysisAgent riskAgent)
    {
        _marketData = marketData;
        _financialData = financialData;
        _earningsProvider = earningsProvider;

        _technicalAgent = technicalAgent;
        _financialAgent = financialAgent;
        _valuationAgent = valuationAgent;
        _earningsAgent = earningsAgent;
        _riskAgent = riskAgent;
    }

    public async Task<ResearchRecommendation> AnalyzeAsync(string symbol, decimal capital, decimal riskPercentage)
    {
        // Get Data
        var stockData = await _marketData.GetHistoricalDataAsync(symbol);

        var financialMetrics = await _financialData.GetFinancialMetricsAsync(symbol);

        var earningsData = await _earningsProvider.GetEarningsDataAsync(symbol);


        // Run Agents
        var technical = await _technicalAgent.AnalyzeAsync(stockData);

        var financial = await _financialAgent.AnalyzeAsync(financialMetrics);

        var valuation = await _valuationAgent.AnalyzeAsync(financialMetrics);

        var earnings = await _earningsAgent.AnalyzeAsync(earningsData);

        var risk = await _riskAgent.AnalyzeAsync(technical, capital, riskPercentage);

        // Weightages can be adjusted here
        var scores = new List<AgentScore>
        {
            new()
            {
                AgentName = "Technical",
                Score = technical.Score,
                Verdict = technical.TechnicalVerdict,
                Weight = 0.40m
            },

            new()
            {
                AgentName = "Financial",
                Score = financial.Score,
                Verdict = financial.Verdict,
                Weight = 0.20m
            },

            new()
            {
                AgentName = "Valuation",
                Score = valuation.Score,
                Verdict = valuation.Verdict,
                Weight = 0.10m
            },

            new()
            {
                AgentName = "Earnings",
                Score = earnings.Score,
                Verdict = earnings.Verdict,
                Weight = 0.10m
            },

            new()
            {
                AgentName = "Risk",
                Score = CalculateRiskScore(risk),
                Verdict = risk.Recommendation,
                Weight = 0.20m
            }
        };

        var overallScore = scores.Sum(x => x.WeightedScore);

        var grade = GetGrade(overallScore);

        var tradePlan = new TradePlan
        {
            Entry = technical.Entry,
            StopLoss = technical.StopLoss,
            Targets = technical.Targets,
            PositionSize = risk.PositionSize,
            CapitalRequired = risk.CapitalRequired,
            RiskRewardRatio = technical.RiskRewardRatio,
            TradeQuality = technical.TradeQuality,
            Recommendation = risk.Recommendation
        };

        var verdict = overallScore switch
        {
            >= 80 => "Strong Buy",

            >= 65 => "Buy",

            >= 50 => "Watchlist",

            >= 35 => "Avoid",

            _ => "Strong Avoid"
        };

        var action = verdict switch
        {
            "Strong Buy" => "Enter Position",

            "Buy" => "Accumulate",

            "Watchlist" => "Wait For Better Setup",

            "Avoid" => "Avoid New Positions",

            _ => "Stay Away"
        };

        // var strengths = financial.Strengths.Concat(valuation.Positives).Concat(earnings.Strengths)
        //                 .Take(10).ToList();

        // var risks = financial.Risks.Concat(valuation.Risks).Concat(earnings.Risks).Concat(technical.Risks)
        //             .Distinct().Take(10).ToList();

        var strengths = new List<string>();
        strengths.AddRange(financial.Strengths);
        strengths.AddRange(valuation.Positives);
        strengths.AddRange(earnings.Strengths);

        var risks = new List<string>();
        risks.AddRange(financial.Risks);
        risks.AddRange(valuation.Risks);
        risks.AddRange(earnings.Risks);
        risks.AddRange(technical.Risks);
        risks.AddRange(risk.Notes);

        strengths = strengths.Distinct().Take(10).ToList();
        risks = risks.Distinct().Take(10).ToList();

        var summary = $"""
            Overall score: {overallScore:F1}/100.

            Financial quality is {financial.Verdict.ToLower()}.

            Valuation appears {valuation.Verdict.ToLower()}.

            Earnings trend is {earnings.Verdict.ToLower()}.

            Technical setup is {technical.TechnicalVerdict.ToLower()}.

            Risk assessment suggests: {risk.Recommendation}.
            """;
        
        return new ResearchRecommendation
        {
            Symbol = symbol,
            RecommendationGrade = grade,
            TradePlan = tradePlan,
            OverallScore = Math.Round(overallScore, 2),
            Verdict = verdict,
            Action = action,
            Summary = summary,
            AgentScores = scores,
            Strengths = strengths,
            Risks = risks,
            Technical = technical,
            Financial = financial,
            Valuation = valuation,
            Earnings = earnings,
            Risk = risk
        };
    }

    private static int CalculateRiskScore(RiskAnalysisResult risk)
    {
        return risk.Recommendation switch
        {
            "Take Trade" => 100,

            "Reduce Position" => 70,

            "Avoid" => 30,

            _ => 20
        };
    }

    private static string GetGrade(decimal score)
    {
        return score switch
        {
            >= 90 => "A+",
            >= 80 => "A",
            >= 70 => "B",
            >= 60 => "C",
            >= 50 => "D",
            _ => "F"
        };
    }
}
namespace AITradingCopilot.Core.Models;

public class ResearchRecommendation
{
    public string Symbol { get; set; } = "";

    public decimal OverallScore { get; set; }

    public string Verdict { get; set; } = "";

    public string Action { get; set; } = "";

    public string Summary { get; set; } = "";

    public List<AgentScore> AgentScores { get; set; } = [];

    public List<string> Strengths { get; set; } = [];

    public List<string> Risks { get; set; } = [];

    public TechnicalAnalysisResult? Technical { get; set; }

    public FinancialAnalysisResult? Financial { get; set; }

    public ValuationAnalysisResult? Valuation { get; set; }

    public EarningsAnalysisResult? Earnings { get; set; }

    public RiskAnalysisResult? Risk { get; set; }

    public string RecommendationGrade { get; set; } = "";

    public TradePlan? TradePlan { get; set; }
}
namespace AITradingCopilot.Core.Models;

public class ResearchReport
{
    public string Symbol { get; set; } = "";

    public DateTime GeneratedOn { get; set; }

    public string ExecutiveSummary { get; set; } = "";

    public string FinancialAnalysis { get; set; } = "";

    public string ValuationAnalysis { get; set; } = "";

    public string EarningsAnalysis { get; set; } = "";

    public string TechnicalAnalysis { get; set; } = "";

    public string RiskAnalysis { get; set; } = "";

    public string FinalVerdict { get; set; } = "";
}
namespace AITradingCopilot.Core.Models;

public class FinancialAnalysisResult
{
    public FinancialMetrics Metrics { get; set; } = new();

    public int Score { get; set; }

    public string Verdict { get; set; } = "";

    public List<string> Strengths { get; set; } = [];

    public List<string> Risks { get; set; } = [];

    public string Summary { get; set; } = "";
}
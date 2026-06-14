namespace AITradingCopilot.Core.Models;

public class EarningsAnalysisResult
{
    public int Score { get; set; }

    public string Verdict { get; set; } = "";

    public List<EarningsReport> Reports { get; set; } = [];

    public List<string> Strengths { get; set; } = [];

    public List<string> Risks { get; set; } = [];

    public string Summary { get; set; } = "";
}
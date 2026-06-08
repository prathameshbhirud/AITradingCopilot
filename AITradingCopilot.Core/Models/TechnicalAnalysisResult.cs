namespace AITradingCopilot.Core.Models;

public class TechnicalAnalysisResult
{
    public bool IsBullish { get; set; }

    public decimal Entry { get; set; }

    public decimal StopLoss { get; set; }

    public List<decimal> Targets { get; set; } = [];

    public int Score { get; set; }

    public string Trend { get; set; } = "";

    public List<string> Reasons { get; set; } = [];

    public List<string> Risks { get; set; } = [];
}
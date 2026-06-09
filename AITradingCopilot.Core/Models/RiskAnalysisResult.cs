namespace AITradingCopilot.Core.Models;

public class RiskAnalysisResult
{
    public decimal Capital { get; set; }

    public decimal RiskPercentage { get; set; }

    public decimal RiskAmount { get; set; }

    public int PositionSize { get; set; }

    public decimal CapitalRequired { get; set; }

    public decimal MaxLoss { get; set; }

    public decimal RiskRewardRatio { get; set; }

    public string Recommendation { get; set; } = "";

    public List<string> Notes { get; set; } = [];
}
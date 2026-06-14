namespace AITradingCopilot.Core.Models;

public class TradePlan
{
    public decimal Entry { get; set; }

    public decimal StopLoss { get; set; }

    public List<decimal> Targets { get; set; } = [];

    public int PositionSize { get; set; }

    public decimal CapitalRequired { get; set; }

    public decimal RiskRewardRatio { get; set; }

    public string TradeQuality { get; set; } = "";

    public string Recommendation { get; set; } = "";
}
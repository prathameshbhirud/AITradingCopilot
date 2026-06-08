namespace AITradingCopilot.Core.DTOs;

public class TradeRecommendationResponse
{
    public string Symbol { get; set; } = "";

    public string Recommendation { get; set; } = "";

    public decimal Entry { get; set; }

    public decimal StopLoss { get; set; }

    public List<decimal> Targets { get; set; } = [];

    public int Confidence { get; set; }

    public string Trend { get; set; } = "";

    public string HoldingPeriod { get; set; } = "";

    public List<string> Reasons { get; set; } = [];

    public List<string> Risks { get; set; } = [];
}
namespace AITradingCopilot.Core.Models;

public class EarningsReport
{
    public DateTime ReportDate { get; set; }

    public decimal Revenue { get; set; }

    public decimal RevenueSurprise { get; set; }

    public decimal EPS { get; set; }

    public decimal EPSSurprise { get; set; }

    public decimal StockReaction { get; set; }

    public string Commentary { get; set; } = "";

    public bool GuidanceRaised { get; set; }

    public bool GuidanceLowered { get; set; }
}
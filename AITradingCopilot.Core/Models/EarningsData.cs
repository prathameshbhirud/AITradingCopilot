namespace AITradingCopilot.Core.Models;

public class EarningsData
{
    public string Symbol { get; set; } = "";

    public List<EarningsReport> Reports { get; set; } = [];
}
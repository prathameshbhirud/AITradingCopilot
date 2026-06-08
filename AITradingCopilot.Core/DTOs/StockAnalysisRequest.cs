namespace AITradingCopilot.Core.DTOs;

public class StockAnalysisRequest
{
    public string Symbol { get; set; } = string.Empty;

    public decimal Capital { get; set; } = 100000;

    public decimal RiskPercentage { get; set; } = 5;
}
namespace AITradingCopilot.Infrastructure.Services.FinancialData.Models;

public class OverviewResponse
{
    public string Symbol { get; set; } = "";

    public decimal MarketCapitalization { get; set; }

    public decimal PERatio { get; set; }

    public decimal PriceToBookRatio { get; set; }

    public decimal ReturnOnEquityTTM { get; set; }
}
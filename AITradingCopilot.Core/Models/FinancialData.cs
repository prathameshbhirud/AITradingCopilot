namespace AITradingCopilot.Core.Models;

public class FinancialData
{
    public string Symbol { get; set; } = "";

    // Growth

    public decimal RevenueGrowth { get; set; }

    public decimal ProfitGrowth { get; set; }

    public decimal FreeCashFlowGrowth { get; set; }

    // Margins

    public decimal OperatingMargin { get; set; }

    public decimal NetMargin { get; set; }

    // Quality

    public decimal ROE { get; set; }

    public decimal ROCE { get; set; }

    // Balance Sheet

    public decimal DebtToEquity { get; set; }

    public decimal CurrentRatio { get; set; }

    // Valuation

    public decimal MarketCap { get; set; }

    public decimal PE { get; set; }

    public decimal ForwardPE { get; set; }

    public decimal PriceToBook { get; set; }

    public decimal EVEBITDA { get; set; }

    public decimal PriceToSales { get; set; }
}
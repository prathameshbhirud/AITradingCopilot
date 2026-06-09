namespace AITradingCopilot.Infrastructure.Services.FinancialData.Models;

public class IncomeStatementResponse
{
    public decimal RevenueGrowth { get; set; }

    public decimal ProfitGrowth { get; set; }

    public decimal OperatingMargin { get; set; }

    public decimal NetMargin { get; set; }
}
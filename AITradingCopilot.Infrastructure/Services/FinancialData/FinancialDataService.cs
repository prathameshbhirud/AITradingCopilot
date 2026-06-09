using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Infrastructure.Services.FinancialData;

public class FinancialDataService
    : IFinancialDataService
{
    private readonly IFinancialDataProvider _provider;

    public FinancialDataService(IFinancialDataProvider provider)
    {
        _provider = provider;
    }

    public async Task<FinancialMetrics> GetFinancialMetricsAsync(string symbol)
    {
        var data = await _provider.GetFinancialDataAsync(symbol);

        return new FinancialMetrics
        {
            RevenueGrowth = data.RevenueGrowth,
            ProfitGrowth = data.ProfitGrowth,
            OperatingMargin = data.OperatingMargin,
            NetMargin = data.NetMargin,
            ROE = data.ROE,
            ROCE = data.ROCE,
            DebtToEquity = data.DebtToEquity,
            CurrentRatio = data.CurrentRatio,
            FreeCashFlowGrowth = data.FreeCashFlowGrowth,
            MarketCap = data.MarketCap,
            PE = data.PE,
            ForwardPE = data.ForwardPE,
            PriceToBook = data.PriceToBook,
            EVEBITDA = data.EVEBITDA,
            PriceToSales = data.PriceToSales
        };
    }
}
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface IIndicatorService
{
    decimal CalculateEMA(List<decimal> prices, int period);

    decimal CalculateSMA(List<decimal> prices, int period);

    decimal CalculateRSI(List<decimal> prices, int period);

    MacdResult CalculateMACD(List<decimal> prices);
}
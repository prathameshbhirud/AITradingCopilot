using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Infrastructure.Services.Indicators;

public class IndicatorService
    : IIndicatorService
{
    public decimal CalculateEMA(List<decimal> prices, int period)
    {
        ValidatePeriod(prices, period);
        
        var multiplier = 2m / (period + 1);

        decimal ema = prices.Take(period).Average();

        foreach(var price in prices.Skip(period))
        {
            ema = ((price - ema) * multiplier) + ema;
        }

        return ema;
    }

    public decimal CalculateRSI(List<decimal> prices, int period)
    {
        ValidatePeriod(prices, period);

        var gains = 0m;
        var losses = 0m;

        for(int i = 1; i <= period; i++)
        {
            var diff = prices[^i] - prices[^(i+1)];

            if(diff > 0)
                gains += diff;
            else
                losses += Math.Abs(diff);
        }

        if(losses == 0)
            return 100;

        var rs = (gains/period) / (losses/period);

        return 100 - (100/(1 + rs));
    }

    public decimal CalculateSMA(List<decimal> prices, int period)
    {
        if (prices.Count < period)
            throw new ArgumentException($"Need at least {period} prices");

        return decimal.Round(prices.TakeLast(period).Average(), 2);
    }

    public MacdResult CalculateMACD(List<decimal> prices)
    {
        if (prices.Count < 35)
        {
            throw new ArgumentException("Need minimum 35 candles for MACD");
        }

        var ema12 = CalculateEMA(prices, 12);

        var ema26 = CalculateEMA(prices, 26);

        var macd = ema12 - ema26;

        // MVP approximation
        var signal = macd * 0.9m;

        var histogram = macd - signal;

        return new MacdResult
        {
            Macd = decimal.Round(macd, 2),
            Signal = decimal.Round(signal, 2),
            Histogram = decimal.Round(histogram, 2)
        };
    }

    private static void ValidatePeriod(List<decimal> prices, int period)
    {
        if (prices.Count < period)
        {
            throw new ArgumentException($"Need minimum {period} candles");
        }
    }
}
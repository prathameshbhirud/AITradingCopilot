using AITradingCopilot.Core.Enums;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Infrastructure.Services.Analysis;

public class TechnicalAnalysisService : ITechnicalAnalysisService
{
    public SupportResistanceResult AnalyzeSupportResistance(StockPriceData data)
    {
        var candles = data.Candles.TakeLast(30).ToList();

        return new SupportResistanceResult
        {
            Support = candles.Min(x => x.Low),
            Resistance = candles.Max(x => x.High)
        };
    }

    public TrendAnalysisResult AnalyzeTrend(StockPriceData data, decimal sma50, decimal sma200, decimal rsi, MacdResult macd)
    {
        var price = data.Candles.Last().Close;

        var reasons = new List<string>();

        if(price > sma50)
            reasons.Add("Price above SMA50");

        if(price > sma200)
            reasons.Add("Price above SMA200");

        if(sma50 > sma200)
            reasons.Add("Golden Cross Structure");

        if(macd.Macd > macd.Signal)
            reasons.Add("Bullish MACD");

        if(rsi > 60)
            reasons.Add("Strong RSI");

        if(price > sma50 && price > sma200 && sma50 > sma200)
        {
            return new TrendAnalysisResult
            {
                Trend = "Bullish",
                Reasons = reasons
            };
        }

        if(price < sma50 && price < sma200 && sma50 < sma200)
        {
            return new TrendAnalysisResult
            {
                Trend = "Bearish",
                Reasons = reasons
            };
        }

        return new TrendAnalysisResult
        {
            Trend = "Neutral",
            Reasons = reasons
        };
    }

    public VolumeAnalysisResult AnalyzeVolume(StockPriceData data)
    {
        var volumes = data.Candles.Select(x => x.Volume).ToList();

        var current20 = volumes.TakeLast(20).Average();

        var previous20 = volumes.Skip(Math.Max(0, volumes.Count - 40)).Take(20).Average();

        var trend = current20 > previous20 ? "Increasing" : "Decreasing";

        return new VolumeAnalysisResult
        {
            Trend = trend,
            CurrentAverage = decimal.Round(current20,0),
            PreviousAverage = decimal.Round(previous20,0)
        };
    }

    public MomentumAnalysisResult AnalyzeMomentum(decimal rsi, MacdResult macd)
    {
        var reasons = new List<string>();

        if(rsi > 60)
            reasons.Add("RSI above 60");

        if(macd.Macd > macd.Signal)
            reasons.Add("Bullish MACD crossover");

        if(rsi > 60 && macd.Macd > macd.Signal)
        {
            return new MomentumAnalysisResult
            {
                Strength = "Strong",
                Reasons = reasons
            };
        }

        if(rsi < 40 && macd.Macd < macd.Signal)
        {
            return new MomentumAnalysisResult
            {
                Strength = "Weak",
                Reasons = reasons
            };
        }

        return new MomentumAnalysisResult
        {
            Strength = "Moderate",
            Reasons = reasons
        };
    }

    public BreakoutAnalysisResult AnalyzeBreakoutRisk(
        decimal currentPrice,
        decimal support,
        decimal resistance,
        string volumeTrend,
        string momentumStrength)
    {
        if (currentPrice <= 0)
        {
            return new BreakoutAnalysisResult
            {
                BreakoutRisk = false,
                BreakdownRisk = false,
                Summary = "Insufficient price data"
            };
        }

        var distanceToResistance = ((resistance - currentPrice) / currentPrice) * 100;

        var distanceToSupport = ((currentPrice - support) / currentPrice) * 100;

        var breakout = distanceToResistance <= 2 && volumeTrend == "Increasing" && momentumStrength == "Strong";

        var breakdown = distanceToSupport <= 2 && momentumStrength == "Weak";

        var summary = "Neutral";

        if (breakout)
            summary = "Potential Breakout";

        if (breakdown)
            summary = "Potential Breakdown";

        return new BreakoutAnalysisResult
        {
            BreakoutRisk = breakout,
            BreakdownRisk = breakdown,
            Summary = summary
        };
    }

    public TrendStructureResult AnalyzeTrendStructure(
        decimal currentPrice,
        decimal sma50,
        decimal sma200,
        decimal rsi,
        MacdResult macd)
    {
        var result = new TrendStructureResult();

        //
        // Long-Term Trend
        //
        result.LongTermTrend = currentPrice > sma200 ? TrendType.Bullish : TrendType.Bearish;

        //
        // Medium-Term Trend
        //
        result.MediumTermTrend = sma50 > sma200 ? TrendType.Bullish : TrendType.Bearish;

        //
        // Short-Term Trend
        //
        if (currentPrice > sma50 && macd.Macd > macd.Signal && rsi > 55)
        {
            result.ShortTermTrend = TrendType.Bullish;
        }
        else if (currentPrice < sma50 && macd.Macd < macd.Signal && rsi < 45)
        {
            result.ShortTermTrend = TrendType.Bearish;
        }
        else
        {
            result.ShortTermTrend = TrendType.Neutral;
        }

        if (result.LongTermTrend == TrendType.Bullish)
        {
            result.Reasons.Add("Price trading above SMA200");
        }

        if (result.MediumTermTrend == TrendType.Bullish)
        {
            result.Reasons.Add("SMA50 above SMA200");
        }

        if (result.ShortTermTrend == TrendType.Bullish)
        {
            result.Reasons.Add("Strong short-term momentum");
        }

        return result;
    }
}
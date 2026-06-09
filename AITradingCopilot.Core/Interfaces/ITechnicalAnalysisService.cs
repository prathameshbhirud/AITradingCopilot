using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface ITechnicalAnalysisService
{
    SupportResistanceResult AnalyzeSupportResistance(StockPriceData data);

    TrendAnalysisResult AnalyzeTrend(
        StockPriceData data,
        decimal sma50,
        decimal sma200,
        decimal rsi,
        MacdResult macd);

    VolumeAnalysisResult AnalyzeVolume(StockPriceData data);

    MomentumAnalysisResult AnalyzeMomentum(decimal rsi, MacdResult macd);

    BreakoutAnalysisResult AnalyzeBreakoutRisk(
        decimal currentPrice,
        decimal support,
        decimal resistance,
        string volumeTrend,
        string momentumStrength);

    TrendStructureResult AnalyzeTrendStructure(
        decimal currentPrice,
        decimal sma50,
        decimal sma200,
        decimal rsi,
        MacdResult macd);
}
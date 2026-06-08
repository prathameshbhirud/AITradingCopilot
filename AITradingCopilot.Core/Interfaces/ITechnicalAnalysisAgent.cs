using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Core.Interfaces;

public interface ITechnicalAnalysisAgent
{
    Task<TechnicalAnalysisResult> AnalyzeAsync(StockPriceData stockData);
}
namespace AITradingCopilot.Core.Models;

public class StockPriceData
{
    public string Symbol { get; set; } = "";

    public List<CandleData> Candles { get; set; } = [];
}
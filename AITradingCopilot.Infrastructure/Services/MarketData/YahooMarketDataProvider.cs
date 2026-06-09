using AITradingCopilot.Core.Exceptions;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;
using YahooFinanceApi;

namespace AITradingCopilot.Infrastructure.Services.MarketData;

public class YahooMarketDataProvider : IMarketDataProvider
{
    public async Task<StockPriceData> GetHistoricalDataAsync(string symbol, DateTime from, DateTime to)
    {
        var yahooSymbol = NormalizeSymbol(symbol);

        var candles = await Yahoo.GetHistoricalAsync(
            yahooSymbol,
            from,
            to,
            Period.Daily);
        if (!candles.Any())
        {
            throw new MarketDataException($"No market data found for {symbol}");
        }

        return new StockPriceData
        {
            Symbol = symbol,
            Candles = candles.Select(c => new CandleData
            {
                Date = c.DateTime,
                Open = Convert.ToDecimal(c.Open),
                High = Convert.ToDecimal(c.High),
                Low = Convert.ToDecimal(c.Low),
                Close = Convert.ToDecimal(c.Close),
                Volume = Convert.ToDecimal(c.Volume)
            })
            .OrderBy(x => x.Date)
            .ToList()
        };
    }

    private static string NormalizeSymbol(string symbol)
    {
        symbol = symbol.Trim().ToUpper();

        if (!symbol.EndsWith(".NS"))
            symbol += ".NS";

        return symbol;
    }
}
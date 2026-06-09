using System.Text.Json;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Infrastructure.Services.MarketData;

public class JsonMarketDataProvider
    : IMarketDataProvider
{
    public async Task<StockPriceData>GetHistoricalDataAsync(string symbol, DateTime from, DateTime to)
    {
        var fileName = $"{symbol.ToLower()}.json";

        var path = Path.Combine(AppContext.BaseDirectory, "SeedData", fileName);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"No seed data found for {symbol}");
        }

        var json = await File.ReadAllTextAsync(path);

        Console.WriteLine(path);

        Console.WriteLine(json.Substring(0, Math.Min(500, json.Length)));

        // var candles = JsonSerializer.Deserialize<List<CandleData>>(json) ?? [];

        var candles = JsonSerializer.Deserialize<List<CandleData>>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];

        return new StockPriceData
        {
            Symbol = symbol,
            Candles = candles
        };
    }
}
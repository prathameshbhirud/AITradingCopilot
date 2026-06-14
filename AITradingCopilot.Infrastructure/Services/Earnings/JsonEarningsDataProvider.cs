using System.Text.Json;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Infrastructure.Services.Earnings;

public class JsonEarningsDataProvider
    : IEarningsDataProvider
{
    public async Task<EarningsData> GetEarningsDataAsync(string symbol)
    {
        var fileName =$"{symbol.ToLower()}-earnings.json";

        var path = Path.Combine(AppContext.BaseDirectory, "SeedData",fileName);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Earnings data not found for {symbol}");
        }

        var json = await File.ReadAllTextAsync(path);

        var data = JsonSerializer.Deserialize<EarningsData>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        return data ?? throw new InvalidOperationException($"Unable to deserialize earnings data for {symbol}");
    }
}
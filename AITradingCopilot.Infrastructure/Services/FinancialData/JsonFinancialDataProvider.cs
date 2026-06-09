using System.Text.Json;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Infrastructure.Services.FinancialData;

public class JsonFinancialDataProvider : IFinancialDataProvider
{
    public async Task<Core.Models.FinancialData> GetFinancialDataAsync(string symbol)
    {
        var fileName = $"{symbol.ToLower()}-financial.json";

        var path = Path.Combine(AppContext.BaseDirectory, "SeedData", fileName);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"Financial data not found for {symbol}");
        }

        var json = await File.ReadAllTextAsync(path);

        var data = JsonSerializer.Deserialize<Core.Models.FinancialData>(json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        return data ?? throw new InvalidOperationException("Unable to deserialize financial data.");
    }
}
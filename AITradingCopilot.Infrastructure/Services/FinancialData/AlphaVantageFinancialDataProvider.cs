using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;
using AITradingCopilot.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace AITradingCopilot.Infrastructure.Services.FinancialData;

public class AlphaVantageFinancialDataProvider : IFinancialDataProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public AlphaVantageFinancialDataProvider(HttpClient httpClient, IOptions<AlphaVantageOptions> options)
    {
        _httpClient = httpClient;
        _apiKey = options.Value.ApiKey;
    }

    public Task<Core.Models.FinancialData> GetFinancialDataAsync(string symbol)
    {
        throw new NotImplementedException();
    }

    public async Task<FinancialMetrics> GetFinancialMetricsAsync(string symbol)
    {
        throw new NotImplementedException();
    }
}
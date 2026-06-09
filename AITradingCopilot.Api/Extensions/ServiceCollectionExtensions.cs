using AITradingCopilot.Agents.Financial;
using AITradingCopilot.Agents.Risk;
using AITradingCopilot.Agents.Technical;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Infrastructure.Services.Analysis;
using AITradingCopilot.Infrastructure.Services.FinancialData;
using AITradingCopilot.Infrastructure.Services.Indicators;
using AITradingCopilot.Infrastructure.Services.MarketData;

namespace AITradingCopilot.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IMarketDataProvider, JsonMarketDataProvider>();
        services.AddScoped<IMarketDataService, MarketDataService>();
        services.AddScoped<IIndicatorService, IndicatorService>();
        services.AddScoped<ITechnicalAnalysisAgent, TechnicalAnalysisAgent>();
        services.AddScoped<ITechnicalAnalysisService, TechnicalAnalysisService>();
        services.AddScoped<IRiskAnalysisAgent, RiskAnalysisAgent>();
        services.AddScoped<IFinancialAnalysisAgent, FinancialAnalysisAgent>();
        services.AddScoped<IFinancialDataProvider, JsonFinancialDataProvider>();
        services.AddScoped<IFinancialDataService, FinancialDataService>();

        return services;
    }
}
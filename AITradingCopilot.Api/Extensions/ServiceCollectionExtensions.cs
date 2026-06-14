using AITradingCopilot.Agents.Earnings;
using AITradingCopilot.Agents.Financial;
using AITradingCopilot.Agents.Research;
using AITradingCopilot.Agents.Risk;
using AITradingCopilot.Agents.Technical;
using AITradingCopilot.Agents.Valuation;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Infrastructure.Services.Analysis;
using AITradingCopilot.Infrastructure.Services.Earnings;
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
        services.AddScoped<IValuationAnalysisAgent, ValuationAnalysisAgent>();
        services.AddScoped<IEarningsDataProvider, JsonEarningsDataProvider>();
        services.AddScoped<IEarningsAnalysisAgent, EarningsAnalysisAgent>();
        services.AddScoped<IResearchOrchestratorAgent, ResearchOrchestratorAgent>();
        services.AddScoped<IResearchReportGeneratorAgent, ResearchReportGeneratorAgent>();

        return services;
    }
}
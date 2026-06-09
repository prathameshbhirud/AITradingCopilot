using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class RiskAnalysisEndpoints
{
    public static void MapRiskEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/risk/{symbol}",
            async (
                string symbol,
                decimal capital,
                decimal riskPercentage,
                IMarketDataService marketData,
                ITechnicalAnalysisAgent technicalAgent,
                IRiskAnalysisAgent riskAgent) =>
            {
                var stock = await marketData.GetHistoricalDataAsync(symbol);

                var technical = await technicalAgent.AnalyzeAsync(stock);

                var risk = await riskAgent.AnalyzeAsync(technical, capital, riskPercentage);

                return Results.Ok(risk);
            });
    }
}
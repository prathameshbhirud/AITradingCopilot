using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class TechnicalAnalysisEndpoints
{
    public static void MapTechnicalEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/technical/{symbol}",
            async (
                string symbol,
                IMarketDataService marketData,
                ITechnicalAnalysisAgent agent) =>
            {
                var data = await marketData.GetHistoricalDataAsync(symbol);

                var result = await agent.AnalyzeAsync(data);

                return Results.Ok(result);
            });
    }
}
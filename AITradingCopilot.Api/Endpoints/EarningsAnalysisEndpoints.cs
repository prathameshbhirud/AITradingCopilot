using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class EarningsAnalysisEndpoints
{
    public static void MapEarningsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/earnings/{symbol}",
            async (
                string symbol,
                IEarningsDataProvider provider,
                IEarningsAnalysisAgent agent) =>
            {
                var data = await provider.GetEarningsDataAsync(symbol);

                var result = await agent.AnalyzeAsync(data);

                return Results.Ok(result);
            });
    }
}
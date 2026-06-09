using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class MarketDataEndpoints
{
    public static void MapMarketDataEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/market-data/{symbol}", async (string symbol, IMarketDataService service) =>
            {
                var result = await service.GetHistoricalDataAsync(symbol);
                return Results.Ok(result);
            });
    }
}
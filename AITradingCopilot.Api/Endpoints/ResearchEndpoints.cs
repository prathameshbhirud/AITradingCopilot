using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class ResearchEndpoints
{
    public static void MapResearchEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/research/{symbol}",
            async (
                string symbol,
                decimal capital,
                decimal riskPercentage,
                IResearchOrchestratorAgent agent) =>
            {
                var result = await agent.AnalyzeAsync(symbol, capital, riskPercentage);
                return Results.Ok(result);
            });
    }
}
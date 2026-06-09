using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class FinancialAnalysisEndpoints
{
    public static void MapFinancialEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/financial/{symbol}",
            async (string symbol, IFinancialDataService financialDataService, IFinancialAnalysisAgent financialAgent) =>
            {
                var metrics = await financialDataService.GetFinancialMetricsAsync(symbol);

                var result = await financialAgent.AnalyzeAsync(metrics);

                return Results.Ok(result);
            });
    }
}
using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class ValuationAnalysisEndpoints
{
    public static void MapValuationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/valuation/{symbol}", 
            async (string symbol, IFinancialDataService financialDataService, IValuationAnalysisAgent valuationAgent) =>
        {
            var metrics = await financialDataService.GetFinancialMetricsAsync(symbol);

            var result = await valuationAgent.AnalyzeAsync(metrics);

            return Results.Ok(result);
        });
    }
}
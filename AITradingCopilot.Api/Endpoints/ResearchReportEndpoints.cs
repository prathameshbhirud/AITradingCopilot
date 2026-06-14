using AITradingCopilot.Core.Interfaces;

namespace AITradingCopilot.Api.Endpoints;

public static class ResearchReportEndpoints
{
    public static void MapResearchReportEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/research-report/{symbol}",
            async (
                string symbol,
                decimal capital,
                decimal riskPercentage,
                IResearchOrchestratorAgent orchestrator,
                IResearchReportGeneratorAgent reportAgent) =>
            {
                var recommendation = await orchestrator.AnalyzeAsync(symbol, capital, riskPercentage);

                var report = await reportAgent.GenerateAsync(recommendation);

                return Results.Ok(report);
            });
    }
}
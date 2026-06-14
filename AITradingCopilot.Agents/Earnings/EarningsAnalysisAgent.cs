using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Agents.Earnings;

public class EarningsAnalysisAgent : IEarningsAnalysisAgent
{
    public Task<EarningsAnalysisResult> AnalyzeAsync(EarningsData earningsData)
    {
        var strengths = new List<string>();

        var risks =new List<string>();

        var score = 0;

        var reports = earningsData.Reports.OrderByDescending(x => x.ReportDate)
                .Take(4)
                .ToList();

        var avgRevenueSurprise = reports.Average(x => x.RevenueSurprise);

        var avgEpsSurprise = reports.Average(x => x.EPSSurprise);

        var avgReaction = reports.Average(x => x.StockReaction);

        // Revenue Surprise
        if(avgRevenueSurprise > 0)
        {
            score += 25;
            strengths.Add("Consistent revenue beats");
        }
        else
        {
            risks.Add("Revenue misses expectations");
        }

        // EPS Surprise
        if(avgEpsSurprise > 0)
        {
            score += 25;
            strengths.Add("Consistent EPS beats");
        }
        else
        {
            risks.Add("EPS misses expectations");
        }

        // Market Reaction
        if(avgReaction > 0)
        {
            score += 20;
            strengths.Add("Positive market reaction after earnings");
        }

        // Guidance
        var guidanceRaised = reports.Count(x => x.GuidanceRaised);

        var guidanceLowered = reports.Count(x => x.GuidanceLowered);

        if(guidanceRaised > guidanceLowered)
        {
            score += 30;
            strengths.Add("Management raising guidance");
        }
        else if(guidanceLowered > guidanceRaised)
        {
            risks.Add("Management lowering guidance");
        }

        var verdict = score switch
        {
            >= 80 => "Strong",

            >= 60 => "Healthy",

            >= 40 => "Mixed",

            _ => "Weak"
        };

        var summary = verdict switch
        {
            "Strong" => "Recent earnings performance has consistently exceeded expectations.",

            "Healthy" => "Earnings trends remain constructive with mostly positive surprises.",

            "Mixed" => "Earnings performance is mixed and requires monitoring.",

            _ => "Recent earnings performance has been disappointing."
        };

        return Task.FromResult(new EarningsAnalysisResult
        {
            Score = score,
            Verdict = verdict,
            Reports = reports,
            Strengths = strengths,
            Risks = risks,
            Summary = summary
        });
    }
}
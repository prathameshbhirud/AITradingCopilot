using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Agents.Financial;

public class FinancialAnalysisAgent
    : IFinancialAnalysisAgent
{
    public Task<FinancialAnalysisResult> AnalyzeAsync(FinancialMetrics metrics)
    {
        var strengths = new List<string>();

        var risks = new List<string>();

        var score = 0;

        // Revenue Growth
        if(metrics.RevenueGrowth > 15)
        {
            score += 15;
            strengths.Add("Strong revenue growth");
        }
        else
        {
            risks.Add("Revenue growth below desired threshold");
        }

        // Profit Growth
        if(metrics.ProfitGrowth > 15)
        {
            score += 15;
            strengths.Add("Strong profit growth");
        }
        else
        {
            risks.Add("Revenue growth below desired threshold");
        }

        // ROE
        if(metrics.ROE > 15)
        {
            score += 10;
            strengths.Add("Healthy ROE");
        }

        // ROCE
        if(metrics.ROCE > 15)
        {
            score += 10;
            strengths.Add("Healthy ROCE");
        }

        // Debt
        if(metrics.DebtToEquity < 1)
        {
            score += 10;
            strengths.Add("Manageable debt levels");
        }
        else
        {
            risks.Add("High leverage");
        }

        // Margin Quality
        if(metrics.OperatingMargin > 15)
        {
            score += 10;
        }

        if(metrics.NetMargin > 10)
        {
            score += 10;
        }

        // FCF
        if(metrics.FreeCashFlowGrowth > 0)
        {
            score += 10;
            strengths.Add("Growing free cash flow");
        }

        // Verdict
        var verdict = score switch
            {
                >= 80 => "Strong",
                >= 60 => "Healthy",
                >= 40 => "Average",
                _ => "Weak"
            };
        
        // Summary
        var summary = verdict switch
        {
            "Strong" => "Business quality appears strong with healthy growth and profitability.",

            "Healthy" => "Financial profile remains healthy but some metrics need monitoring.",

            "Average" => "Mixed financial quality with moderate strengths and risks.",

            _ => "Financial quality appears weak and requires caution."
        };

        return Task.FromResult(new FinancialAnalysisResult
        {
            Metrics = metrics,
            Score = score,
            Verdict = verdict,
            Strengths = strengths,
            Risks = risks,
            Summary = summary
        });
    }
}


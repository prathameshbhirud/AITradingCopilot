using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Agents.Valuation;

public class ValuationAnalysisAgent : IValuationAnalysisAgent
{
    public Task<ValuationAnalysisResult> AnalyzeAsync(FinancialMetrics metrics)
    {
        var positives = new List<string>();
        var risks = new List<string>();

        var score = 0;

        //
        // PE Analysis
        //
        if (metrics.PE > 0)
        {
            if (metrics.PE < 15)
            {
                score += 25;
                positives.Add("Attractive PE valuation");
            }
            else if (metrics.PE <= 25)
            {
                score += 15;
                positives.Add("Reasonable PE valuation");
            }
            else
            {
                score += 5;
                risks.Add("Elevated PE multiple");
            }
        }
        else
        {
            risks.Add("PE ratio unavailable");
        }

        //
        // Forward PE Analysis
        //
        if (metrics.ForwardPE > 0)
        {
            if (metrics.ForwardPE < metrics.PE)
            {
                score += 15;
                positives.Add("Forward PE improving");
            }
            else
            {
                risks.Add("Forward valuation not improving");
            }
        }

        //
        // Price To Book Analysis
        //
        if (metrics.PriceToBook > 0)
        {
            if (metrics.PriceToBook < 2)
            {
                score += 20;
                positives.Add("Attractive Price-to-Book ratio");
            }
            else if (metrics.PriceToBook <= 5)
            {
                score += 10;
                positives.Add("Reasonable Price-to-Book ratio");
            }
            else
            {
                risks.Add("Expensive Price-to-Book ratio");
            }
        }

        //
        // EV/EBITDA Analysis
        //
        if (metrics.EVEBITDA > 0)
        {
            if (metrics.EVEBITDA < 10)
            {
                score += 20;

                positives.Add("Attractive EV/EBITDA valuation");
            }
            else if (metrics.EVEBITDA <= 15)
            {
                score += 10;
                positives.Add("Reasonable EV/EBITDA valuation");
            }
            else
            {
                risks.Add("Expensive EV/EBITDA valuation");
            }
        }

        //
        // Price To Sales Analysis
        //
        if (metrics.PriceToSales > 0)
        {
            if (metrics.PriceToSales < 3)
            {
                score += 20;
                positives.Add("Attractive Price-to-Sales ratio");
            }
            else if (metrics.PriceToSales <= 6)
            {
                score += 10;
                positives.Add("Reasonable Price-to-Sales ratio");
            }
            else
            {
                risks.Add("Expensive Price-to-Sales ratio");
            }
        }

        score = Math.Min(score, 100);

        var verdict = GetVerdict(score);

        var summary = GenerateSummary(verdict, metrics);

        return Task.FromResult(new ValuationAnalysisResult
            {
                PE = metrics.PE,
                ForwardPE = metrics.ForwardPE,
                PriceToBook = metrics.PriceToBook,
                EVEBITDA = metrics.EVEBITDA,
                PriceToSales = metrics.PriceToSales,
                Score = score,
                Verdict = verdict,
                Positives = positives,
                Risks = risks,
                Summary = summary
            });
    }

    private static string GetVerdict(int score)
    {
        return score switch
        {
            >= 75 => "Undervalued",

            >= 50 => "Fairly Valued",

            _ => "Overvalued"
        };
    }

    private static string GenerateSummary(string verdict, FinancialMetrics metrics)
    {
        return verdict switch
        {
            "Undervalued" =>
                $"The stock appears attractively valued with a PE of {metrics.PE} and Forward PE of {metrics.ForwardPE}. Current valuation metrics suggest potential upside if business performance remains strong.",

            "Fairly Valued" =>
                $"The stock appears reasonably valued. Current multiples largely reflect the company's business quality and growth profile.",

            _ =>
                $"The stock appears expensive relative to common valuation measures. Future returns may depend heavily on continued earnings growth."
        };
    }
}
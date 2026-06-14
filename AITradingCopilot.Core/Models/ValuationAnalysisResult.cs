namespace AITradingCopilot.Core.Models;

public class ValuationAnalysisResult
{
    public decimal PE { get; set; }

    public decimal ForwardPE { get; set; }

    public decimal PriceToBook { get; set; }

    public decimal EVEBITDA { get; set; }

    public decimal PriceToSales { get; set; }

    public int Score { get; set; }

    public string Verdict { get; set; } = "";

    public List<string> Positives { get; set; } = [];

    public List<string> Risks { get; set; } = [];

    public string Summary { get; set; } = "";
}
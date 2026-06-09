namespace AITradingCopilot.Core.Models;

public class BreakoutAnalysisResult
{
    public bool BreakoutRisk { get; set; }

    public bool BreakdownRisk { get; set; }

    public string Summary { get; set; } = "";
}
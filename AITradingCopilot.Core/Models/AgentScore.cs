namespace AITradingCopilot.Core.Models;

public class AgentScore
{
    public string AgentName { get; set; } = "";

    public int Score { get; set; }

    public string Verdict { get; set; } = "";

    public decimal Weight { get; set; }

    public decimal WeightedScore => Score * Weight;
}
namespace AITradingCopilot.Core.Models;

public class VolumeAnalysisResult
{
    public string Trend { get; set; } = "";

    public decimal CurrentAverage { get; set; }

    public decimal PreviousAverage { get; set; }
}
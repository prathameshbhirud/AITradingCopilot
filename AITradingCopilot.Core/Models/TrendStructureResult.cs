using AITradingCopilot.Core.Enums;

namespace AITradingCopilot.Core.Models;

public class TrendStructureResult
{
    public TrendType LongTermTrend { get; set; }

    public TrendType MediumTermTrend { get; set; }

    public TrendType ShortTermTrend { get; set; }

    public List<string> Reasons { get; set; } = [];
}
using AITradingCopilot.Core.Enums;

namespace AITradingCopilot.Core.Models;

public class TechnicalAnalysisResult
{
    public bool IsTradeCandidate { get; set; }

    public string TechnicalVerdict { get; set; } = "";

    public int Score { get; set; }

    public TrendType LongTermTrend { get; set; }

    public TrendType MediumTermTrend { get; set; }

    public TrendType ShortTermTrend { get; set; }

    public decimal CurrentPrice { get; set; }

    public decimal Rsi { get; set; }

    public decimal Macd { get; set; }

    public decimal MacdSignal { get; set; }

    public decimal Sma50 { get; set; }

    public decimal Sma200 { get; set; }

    public decimal SupportLevel { get; set; }

    public decimal ResistanceLevel { get; set; }

    public string VolumeTrend { get; set; } = "";

    public string Momentum { get; set; } = "";

    public int TrendScore { get; set; }

    public int MomentumScore { get; set; }

    public int SetupScore { get; set; }

    public bool BreakoutRisk { get; set; }

    public bool BreakdownRisk { get; set; }

    public decimal Entry { get; set; }

    public decimal StopLoss { get; set; }

    public List<decimal> Targets { get; set; } = [];

    public List<string> Reasons { get; set; } = [];

    public List<string> Risks { get; set; } = [];

    public decimal RiskAmount { get; set; }

    public decimal RewardAmount { get; set; }

    public decimal RiskRewardRatio { get; set; }

    public string TradeQuality { get; set; } = "";

    public string TechnicalSummary { get; set; } = "";

    public RecommendationAction Action { get; set; }
}
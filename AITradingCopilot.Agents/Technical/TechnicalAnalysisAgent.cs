using AITradingCopilot.Core.Enums;
using AITradingCopilot.Core.Interfaces;
using AITradingCopilot.Core.Models;

namespace AITradingCopilot.Agents.Technical;

public class TechnicalAnalysisAgent : ITechnicalAnalysisAgent
{
    private readonly IIndicatorService _indicatorService;
    private readonly ITechnicalAnalysisService _analysisService;

    public TechnicalAnalysisAgent(IIndicatorService indicatorService, ITechnicalAnalysisService analysisService)
    {
        _indicatorService = indicatorService;
        _analysisService = analysisService;
    }

    public Task<TechnicalAnalysisResult> AnalyzeAsync(StockPriceData stockData)
    {
        if (stockData.Candles.Count < 200)
        {
            throw new ArgumentException("Minimum 200 candles required");
        }

        var closes = stockData.Candles.Select(x => x.Close).ToList();

        Console.WriteLine("Current Price:" + closes.Last());
        var currentPrice = closes.Last();

        // Indicators

        var rsi = _indicatorService.CalculateRSI(closes, 14);

        var sma50 = _indicatorService.CalculateSMA(closes, 50);

        var sma200 = _indicatorService.CalculateSMA(closes, 200);

        var macd = _indicatorService.CalculateMACD(closes);

        // Analysis

        var trendStructure = _analysisService.AnalyzeTrendStructure(
                                currentPrice,
                                sma50,
                                sma200,
                                rsi,
                                macd);

        var supportResistance = _analysisService.AnalyzeSupportResistance(stockData);

        var volumeAnalysis = _analysisService.AnalyzeVolume(stockData);

        var momentumAnalysis = _analysisService.AnalyzeMomentum(rsi, macd);

        var breakoutAnalysis = _analysisService.AnalyzeBreakoutRisk(
                    currentPrice,
                    supportResistance.Support,
                    supportResistance.Resistance,
                    volumeAnalysis.Trend,
                    momentumAnalysis.Strength);

        // Score

        var trendScore = CalculateTrendScore(trendStructure);

        var score = trendScore;

        var momentumScore = CalculateMomentumScore(rsi, macd, momentumAnalysis.Strength);

        var setupScore = CalculateSetupScore(volumeAnalysis.Trend, breakoutAnalysis.BreakoutRisk);

        score = trendScore + momentumScore + setupScore;

        // Verdict

        var verdict = GetVerdict(trendStructure, score);

        // Trade Plan

        var stopLoss = supportResistance.Support;

        var targets = CalculateTargets(supportResistance.Support, supportResistance.Resistance);

        var riskReward = CalculateRiskReward(currentPrice, stopLoss, targets[0]);

        var tradeQuality = CalculateTradeQuality(riskReward.RiskRewardRatio);

        var reasons = new List<string>();

        reasons.AddRange(trendStructure.Reasons);
        reasons.AddRange(momentumAnalysis.Reasons);

        if (volumeAnalysis.Trend == "Increasing")
        {
            reasons.Add("Volume participation increasing");
        }

        var risks = new List<string>();

        if (riskReward.RiskRewardRatio < 1.5m)
        {
            risks.Add("Poor risk-reward profile");
        }

        if (breakoutAnalysis.BreakdownRisk)
        {
            risks.Add("Potential breakdown risk");
        }

        if (rsi > 75)
        {
            risks.Add("RSI overbought");
        }

        return Task.FromResult(
            new TechnicalAnalysisResult
            {
                IsTradeCandidate = DetermineTradeCandidate(verdict, riskReward.RiskRewardRatio, RecommendationAction.Buy),
                TechnicalVerdict =verdict,
                LongTermTrend = trendStructure.LongTermTrend,
                MediumTermTrend = trendStructure.MediumTermTrend,
                ShortTermTrend = trendStructure.ShortTermTrend,
                TrendScore = trendScore,
                MomentumScore = momentumScore,
                SetupScore = setupScore,
                Score = score,
                CurrentPrice = currentPrice,
                Rsi = decimal.Round(rsi, 2),
                Macd = macd.Macd,
                MacdSignal = macd.Signal,
                Sma50 = sma50,
                Sma200 = sma200,
                SupportLevel = supportResistance.Support,
                ResistanceLevel = supportResistance.Resistance,
                VolumeTrend = volumeAnalysis.Trend,
                Momentum = momentumAnalysis.Strength,
                BreakoutRisk = breakoutAnalysis.BreakoutRisk,
                BreakdownRisk = breakoutAnalysis.BreakdownRisk,
                Entry = currentPrice,
                StopLoss = decimal.Round(stopLoss, 2),
                Targets = targets,
                Reasons = reasons,
                Risks = risks,
                RiskAmount = riskReward.RiskAmount,
                RewardAmount = riskReward.RewardAmount,
                RiskRewardRatio = riskReward.RiskRewardRatio,
                TradeQuality = tradeQuality
            });
    }

    private static int CalculateScore(
        TrendStructureResult trend,
        decimal rsi,
        MacdResult macd,
        decimal currentPrice,
        decimal sma50,
        decimal sma200,
        string volumeTrend,
        string momentum,
        bool breakout)
    {
        var score = 0;

        //
        // Long-Term Trend
        //
        if (trend.LongTermTrend == TrendType.Bullish)
            score += 15;

        //
        // Medium-Term Trend
        //
        if (trend.MediumTermTrend == TrendType.Bullish)
            score += 15;

        //
        // Short-Term Trend
        //
        if (trend.ShortTermTrend == TrendType.Bullish)
            score += 10;

        //
        // RSI
        //
        if (rsi >= 55 && rsi <= 70)
            score += 10;

        //
        // MACD
        //
        if (macd.Macd > macd.Signal)
            score += 10;

        //
        // Price Structure
        //
        if (currentPrice > sma50)
            score += 10;

        if (currentPrice > sma200)
            score += 5;

        //
        // Volume
        //
        if (volumeTrend == "Increasing")
            score += 10;

        //
        // Momentum
        //
        if (momentum == "Strong")
            score += 10;

        //
        // Breakout Setup
        //
        if (breakout)
            score += 5;

        return Math.Min(score, 100);
    }

    private static string GetVerdict(TrendStructureResult trend, int score)
    {
        if (trend.LongTermTrend == TrendType.Bullish && trend.MediumTermTrend == TrendType.Bullish)
        {
            if (score >= 60)
                return "Bullish";

            return "Neutral";
        }

        if (trend.LongTermTrend == TrendType.Bearish && trend.MediumTermTrend == TrendType.Bearish)
        {
            return "Bearish";
        }

        return "Neutral";
    }

    private static int CalculateTrendScore(
    TrendStructureResult trend)
    {
        var score = 0;

        if (trend.LongTermTrend == TrendType.Bullish)
            score += 15;

        if (trend.MediumTermTrend == TrendType.Bullish)
            score += 15;

        if (trend.ShortTermTrend == TrendType.Bullish)
            score += 10;

        return score;
    }

    private static int CalculateMomentumScore(
        decimal rsi,
        MacdResult macd,
        string momentum)
    {
        var score = 0;

        if (rsi >= 55 && rsi <= 70)
            score += 10;

        if (macd.Macd > macd.Signal)
            score += 10;

        if (momentum == "Strong")
            score += 10;

        return score;
    }

    private static int CalculateSetupScore(
        string volumeTrend,
        bool breakout)
    {
        var score = 0;

        if (volumeTrend == "Increasing")
            score += 15;

        if (breakout)
            score += 15;

        return score;
    }

    private static List<decimal> CalculateTargets(decimal support, decimal resistance)
    {
        var range = resistance - support;

        var target1 = resistance;

        var target2 = resistance + (range * 0.5m);

        return
        [
            decimal.Round(target1, 2),
            decimal.Round(target2, 2)
        ];
    }

    private static RiskRewardResult CalculateRiskReward(decimal entry, decimal stopLoss, decimal target)
    {
        var risk = entry - stopLoss;

        var reward = target - entry;

        var rr = risk <= 0 ? 0 : reward / risk;

        return new RiskRewardResult
        {
            RiskAmount = decimal.Round(risk, 2),
            RewardAmount = decimal.Round(reward, 2),
            RiskRewardRatio = decimal.Round(rr, 2)
        };
    }

    private static string CalculateTradeQuality(decimal riskRewardRatio)
    {
        if (riskRewardRatio >= 2)
            return "Attractive";

        if (riskRewardRatio >= 1.5m)
            return "Acceptable";

        return "Poor";
    }

    private static bool DetermineTradeCandidate(string verdict, decimal rr, RecommendationAction action)
    {
        return verdict == "Bullish" && rr >= 1.5m && action == RecommendationAction.Buy;
    }

    private static RecommendationAction GetAction(string verdict, decimal riskRewardRatio, bool breakoutRisk)
    {
        if (verdict == "Bullish" && riskRewardRatio >= 2 && breakoutRisk)
        {
            return RecommendationAction.Buy;
        }

        if (verdict == "Bullish")
        {
            return RecommendationAction.Watchlist;
        }

        return RecommendationAction.Avoid;
    }
} 
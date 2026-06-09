namespace AITradingCopilot.Core.Exceptions;

public class MarketDataException : Exception
{
    public MarketDataException(string message): base(message)
    {
    }
}
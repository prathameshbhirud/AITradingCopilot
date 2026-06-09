using Polly;

namespace AITradingCopilot.Infrastructure.Policies;

public static class RetryPolicies
{
    public static AsyncPolicy CreateDefault()
    {
        return Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                3,
                retry =>
                    TimeSpan.FromSeconds(
                        Math.Pow(2, retry)));
    }
}
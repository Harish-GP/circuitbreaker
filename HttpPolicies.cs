using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;
using System;
using System.Net.Http;

namespace CircuitBreaker;

public static class HttpPolicies
{
    // Retry Constants
    private const int RetryCount = 3;

    // Circuit Breaker Constants
    private const int HandledEventsAllowedBeforeBreaking = 5;
    private static readonly TimeSpan DurationOfBreak = TimeSpan.FromSeconds(30);

    // Timeout Constants
    private const int TimeoutInSeconds = 60;

    public static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                RetryCount,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                (outcome, timespan, retryCount, context) =>
                {
                    Console.WriteLine($"Retry {retryCount} after {timespan.TotalSeconds}s");
                });
    }

    public static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: HandledEventsAllowedBeforeBreaking,
                durationOfBreak: DurationOfBreak,
                onBreak: (exception, breakDelay) =>
                {
                    Console.WriteLine($"Circuit opened for {breakDelay.TotalSeconds} seconds");
                },
                onReset: () =>
                {
                    Console.WriteLine("Circuit closed");
                },
                onHalfOpen: () =>
                {
                    Console.WriteLine("Circuit half-open: testing request");
                });
    }

    public static IAsyncPolicy<HttpResponseMessage> GetTimeoutPolicy()
    {
        return Policy.TimeoutAsync<HttpResponseMessage>(TimeoutInSeconds);
    }
}
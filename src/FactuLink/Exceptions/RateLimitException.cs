using System.Globalization;

namespace FactuLink.Exceptions;

public sealed class RateLimitException : ApiException
{
    public int RetryAfter { get; }

    public RateLimitException(int retryAfter)
        : base(429, "RATE_LIMIT", string.Format(CultureInfo.InvariantCulture, "Rate limit exceeded. Retry after {0}s", retryAfter))
    {
        RetryAfter = retryAfter;
    }
}

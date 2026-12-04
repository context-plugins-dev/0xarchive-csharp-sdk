using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidConvenience;

/// <summary>
/// The inputs of the GetHyperliquidCvd operation.
/// </summary>
public sealed record GetHyperliquidCvdRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults depend on the route family.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Aggregation interval. Supported public buckets are 1h, 4h, 1d, and 1w.
    /// </summary>
    public IntervalGetHyperliquidCvd Interval { get; init; } = IntervalGetHyperliquidCvd._1H;
}

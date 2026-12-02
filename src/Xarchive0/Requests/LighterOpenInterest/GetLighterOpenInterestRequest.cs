using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.LighterOpenInterest;

/// <summary>
/// The inputs of the GetLighterOpenInterest operation.
/// </summary>
public sealed record GetLighterOpenInterestRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., ETH, BTC)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults to 24h ago.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination
    /// </summary>
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Aggregation interval. When omitted, returns raw ~10 sec updates.
    /// </summary>
    public Interval? Interval { get; init; }
}

using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip4OutcomesOrderBook;

/// <summary>
/// The inputs of the GetHip4OrderbookHistory operation.
/// </summary>
public sealed record GetHip4OrderbookHistoryRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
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
    /// Requested price levels per side. The HIP-4 native L2 route is capped at 20 levels per side.
    /// </summary>
    [Maximum(20)]
    public int? Depth { get; init; }
}

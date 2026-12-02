using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.Hip4OutcomesOrderBook;

/// <summary>
/// The inputs of the GetHip4Orderbook operation.
/// </summary>
public sealed record GetHip4OrderbookRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds. If not provided, returns latest snapshot.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Requested price levels per side. The HIP-4 native L2 route is capped at 20 levels per side.
    /// </summary>
    [Maximum(20)]
    public int? Depth { get; init; }
}

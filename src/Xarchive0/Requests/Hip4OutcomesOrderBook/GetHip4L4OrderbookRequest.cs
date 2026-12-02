namespace Xarchive0.Requests.Hip4OutcomesOrderBook;

/// <summary>
/// The inputs of the GetHip4L4Orderbook operation.
/// </summary>
public sealed record GetHip4L4OrderbookRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds for the HIP-4 snapshot. If omitted, returns the latest snapshot. ISO 8601 strings are rejected.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Maximum number of resting orders retained per side for this HIP-4 L4 snapshot. Omit for the full stored depth.
    /// </summary>
    public long? Depth { get; init; }
}

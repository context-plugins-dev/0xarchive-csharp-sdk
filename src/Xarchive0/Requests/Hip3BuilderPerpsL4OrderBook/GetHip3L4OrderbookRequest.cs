namespace Xarchive0.Requests.Hip3BuilderPerpsL4OrderBook;

/// <summary>
/// The inputs of the GetHip3L4Orderbook operation.
/// </summary>
public sealed record GetHip3L4OrderbookRequest
{
    /// <summary>
    /// HIP-3 symbol (case-sensitive, e.g., hyna:BTC, km:US500)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds for the HIP-3 snapshot. If omitted, returns the latest snapshot. ISO 8601 strings are rejected.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Maximum number of resting orders retained per side for this HIP-3 L4 snapshot. Omit for the full stored depth.
    /// </summary>
    public long? Depth { get; init; }
}

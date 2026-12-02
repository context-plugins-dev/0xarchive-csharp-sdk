namespace Xarchive0.Requests.Hip3BuilderPerpsFullDepthL2OrderBook;

/// <summary>
/// The inputs of the GetHip3FullDepthL2Orderbook operation.
/// </summary>
public sealed record GetHip3FullDepthL2OrderbookRequest
{
    /// <summary>
    /// HIP-3 symbol (case-sensitive, e.g., hyna:BTC, km:US500)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds. If not provided, returns the latest full-depth L2 snapshot.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Requested aggregated L2 levels per side. This dedicated route returns all available aggregated levels for the selected symbol and checkpoint.
    /// </summary>
    public int? Depth { get; init; }
}

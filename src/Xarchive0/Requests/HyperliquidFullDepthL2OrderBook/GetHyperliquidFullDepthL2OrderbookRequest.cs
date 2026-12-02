namespace Xarchive0.Requests.HyperliquidFullDepthL2OrderBook;

/// <summary>
/// The inputs of the GetHyperliquidFullDepthL2Orderbook operation.
/// </summary>
public sealed record GetHyperliquidFullDepthL2OrderbookRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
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

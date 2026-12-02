namespace Xarchive0.Requests.HyperliquidL4OrderBook;

/// <summary>
/// The inputs of the GetHyperliquidL4Orderbook operation.
/// </summary>
public sealed record GetHyperliquidL4OrderbookRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds for the Hyperliquid snapshot. If omitted, returns the latest snapshot. ISO 8601 strings are rejected.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Maximum number of resting orders retained per side for this Hyperliquid L4 snapshot. Omit for the full stored depth.
    /// </summary>
    public long? Depth { get; init; }
}

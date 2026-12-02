namespace Xarchive0.Requests.HyperliquidSpot;

/// <summary>
/// The inputs of the GetHyperliquidSpotL4Orderbook operation.
/// </summary>
public sealed record GetHyperliquidSpotL4OrderbookRequest
{
    /// <summary>
    /// Hyperliquid Spot pair symbol, for example HYPE-USDC
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds for the Hyperliquid Spot snapshot. If omitted, returns the latest snapshot. ISO 8601 strings are rejected.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Maximum number of resting orders retained per side for this Hyperliquid Spot L4 snapshot. Omit for the full stored depth.
    /// </summary>
    public long? Depth { get; init; }
}

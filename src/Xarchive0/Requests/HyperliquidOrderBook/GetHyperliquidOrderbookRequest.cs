using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidOrderBook;

/// <summary>
/// The inputs of the GetHyperliquidOrderbook operation.
/// </summary>
public sealed record GetHyperliquidOrderbookRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Unix timestamp in milliseconds. If not provided, returns latest snapshot.
    /// </summary>
    public long? Timestamp { get; init; }

    /// <summary>
    /// Requested price levels per side for this native venue snapshot. Hyperliquid native L2 data is capped at 20 levels per side; values above 20 do not return full depth on this route. Use the /l2 routes for full-depth aggregated L2.
    /// </summary>
    [Maximum(20)]
    public int? Depth { get; init; }
}

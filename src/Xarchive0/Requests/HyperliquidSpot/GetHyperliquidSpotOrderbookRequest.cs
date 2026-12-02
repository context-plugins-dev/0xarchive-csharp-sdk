using Xarchive0.Models.AnyOf;

namespace Xarchive0.Requests.HyperliquidSpot;

/// <summary>
/// The inputs of the GetHyperliquidSpotOrderbook operation.
/// </summary>
public sealed record GetHyperliquidSpotOrderbookRequest
{
    /// <summary>
    /// Hyperliquid Spot pair symbol, for example HYPE-USDC
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Timestamp for historical lookup. Supports the timestamp format used by the route family.
    /// </summary>
    public TimestampModel? Timestamp { get; init; }

    /// <summary>
    /// Number of price levels per side.
    /// </summary>
    public int? Depth { get; init; }
}

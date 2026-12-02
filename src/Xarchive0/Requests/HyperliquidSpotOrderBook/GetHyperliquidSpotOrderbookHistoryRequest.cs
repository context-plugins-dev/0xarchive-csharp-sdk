using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidSpotOrderBook;

/// <summary>
/// The inputs of the GetHyperliquidSpotOrderbookHistory operation.
/// </summary>
public sealed record GetHyperliquidSpotOrderbookHistoryRequest
{
    /// <summary>
    /// Hyperliquid Spot pair symbol, for example HYPE-USDC.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults depend on the route family.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination. Use the value from the previous response metadata.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Number of price levels per side.
    /// </summary>
    public int? Depth { get; init; }
}

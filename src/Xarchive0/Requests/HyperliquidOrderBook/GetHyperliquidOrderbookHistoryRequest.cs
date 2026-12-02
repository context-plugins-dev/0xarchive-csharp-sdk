using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Requests.HyperliquidOrderBook;

/// <summary>
/// The inputs of the GetHyperliquidOrderbookHistory operation.
/// </summary>
public sealed record GetHyperliquidOrderbookHistoryRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH, SOL)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp in Unix milliseconds. Defaults to 24h ago.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// End timestamp in Unix milliseconds. Defaults to now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor for pagination (timestamp from previous response's <c>next_cursor</c>)
    /// </summary>
    public long? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Requested price levels per side for this native venue snapshot. Hyperliquid native L2 data is capped at 20 levels per side; values above 20 do not return full depth on this route. Use the /l2 routes for full-depth aggregated L2.
    /// </summary>
    [Maximum(20)]
    public int? Depth { get; init; }
}

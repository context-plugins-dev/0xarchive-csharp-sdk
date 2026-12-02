using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidLiquidations;

/// <summary>
/// The inputs of the GetHyperliquidLiquidationLevelsHistory operation.
/// </summary>
public sealed record GetHyperliquidLiquidationLevelsHistoryRequest
{
    /// <summary>
    /// Trading pair symbol.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Range start, epoch milliseconds inclusive. Default: 24 hours before end.
    /// </summary>
    public long? Start { get; init; }

    /// <summary>
    /// Range end, epoch milliseconds inclusive. Default: now.
    /// </summary>
    public long? End { get; init; }

    /// <summary>
    /// Cursor from meta.next_cursor of the previous page (a snapshot_ts in epoch milliseconds, exclusive). The page continues strictly after it.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Snapshots per page. Default 24, maximum 100. When a page is full, meta.next_cursor carries the cursor for the next page.
    /// </summary>
    [Minimum(1)]
    [Maximum(100)]
    public int Limit { get; init; } = 24;

    /// <summary>
    /// When true, omits only <c>levels</c> while retaining <c>snapshot_ts</c>, <c>block_number</c>, <c>mid_price</c>, <c>total_long</c>, <c>total_short</c>, and <c>flagged_notional</c>. Cheap way to discover which snapshots exist before fetching full histograms.
    /// </summary>
    public bool Summary { get; init; } = false;

    /// <summary>
    /// Percentage range around the snapshot mid/mark price. Clamped between 1 and 50. Default 10.
    /// </summary>
    [Minimum(1.0)]
    [Maximum(50.0)]
    public double RangePct { get; init; } = 10d;

    /// <summary>
    /// Number of price buckets. Clamped between 10 and 200. Default 50.
    /// </summary>
    [Minimum(10)]
    [Maximum(200)]
    public int Buckets { get; init; } = 50;

    /// <summary>
    /// Optional side filter. bid/buy/B keeps the long (or bid) side, ask/sell/A keeps the short (or ask) side; the other side is zeroed.
    /// </summary>
    public Side0XArchiveHip3LiquidationsApi? Side { get; init; }
}

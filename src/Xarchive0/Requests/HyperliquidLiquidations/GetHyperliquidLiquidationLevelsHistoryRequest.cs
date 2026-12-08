using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.AnyOf;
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
    /// Range start, inclusive. Default: 24 hours before end. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? Start { get; init; }

    /// <summary>
    /// Range end, inclusive. Default: now. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? End { get; init; }

    /// <summary>
    /// Opaque pagination cursor: pass <c>meta.next_cursor</c> from the previous page unchanged, with the same filters. Omit it for the first page. The page continues strictly after it.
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
    public Side0XarchiveHip3LiquidationsApi? Side { get; init; }

    /// <summary>
    /// Selects the 2026-10 response contract. Send <c>2026-10-01</c>; any dated version on or after it selects the same shapes. Without the header every response keeps its existing shape. With it:
    /// <list type="bullet">
    ///   <item><description>The data quality routes, <c>/v1/status/coverage</c> and <c>/v1/symbols</c> answer the standard <c>{success, data, meta}</c> envelope.</description></item>
    ///   <item><description>Record times that are integer milliseconds by default become RFC 3339 UTC strings with millisecond precision, and the integer moves to a <c>*_ms</c> field: L4 resting-order <c>timestamp</c> (<c>timestamp_ms</c>), CVD buckets, HIP-3 oracle reads, Lighter and Lighter on Robinhood Chain liquidations and liquidation volume. Levels and trigger-levels <c>snapshot_ts</c> become RFC 3339 with <c>snapshot_ts_ms</c>.</description></item>
    ///   <item><description>Error bodies carry the contract <c>error_code</c> names: <c>invalid_parameter</c> instead of <c>invalid_query_params</c> and <c>invalid_path_params</c>, <c>historical_depth_exceeded</c> instead of <c>history_window_exceeded</c>, and <c>historical_range_exceeded</c> instead of <c>request_range_exceeded</c>; a malformed cursor that fails to parse answers 400 <c>invalid_cursor</c> instead of <c>invalid_query_params</c>. With <c>0xArchive-Version: 2026-10-01</c>, malformed cursors on trades, liquidations, L2 and L4 diffs, order history, TP/SL and order-flow routes answer 400 <c>invalid_cursor</c>. Without the header, the first six route families treat a malformed cursor as no cursor and return the first page; order flow answers 400 <c>invalid_query_params</c>. Malformed trade time inputs answer 400 <c>invalid_time_range</c> with the header and 400 <c>invalid_query_params</c> without it.</description></item>
    /// </list>
    /// <para>
    /// The response echoes the selected version in its own <c>0xArchive-Version</c> header.
    /// </para>
    /// </summary>
    public XArchiveVersion0? XArchiveVersion0 { get; init; }
}

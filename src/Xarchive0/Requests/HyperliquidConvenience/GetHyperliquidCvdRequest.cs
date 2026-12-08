using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.AnyOf;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidConvenience;

/// <summary>
/// The inputs of the GetHyperliquidCvd operation.
/// </summary>
public sealed record GetHyperliquidCvdRequest
{
    /// <summary>
    /// Trading pair symbol (e.g., BTC, ETH)
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp. When omitted, and no <c>cursor</c> is sent, the window is the 24 hours before <c>end</c> and the newest <c>limit</c> buckets of it are returned. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? Start { get; init; }

    /// <summary>
    /// End timestamp. Defaults to now. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? End { get; init; }

    /// <summary>
    /// Bucket width (default: 1h). Intervals of 1h and longer roll up hourly totals; 1m, 5m, 15m and 30m are summed from taker fills. Any other value returns 400.
    /// </summary>
    public IntervalGetHyperliquidCvd Interval { get; init; } = IntervalGetHyperliquidCvd._1H;

    /// <summary>
    /// Opaque pagination cursor: pass <c>meta.next_cursor</c> from the previous page unchanged, with the same filters. Omit it for the first page. Returns the buckets that open after it. Send it with the same <c>start</c>, <c>end</c> and <c>interval</c>.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Buckets per page (default: 500, max: 10000)
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 500;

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

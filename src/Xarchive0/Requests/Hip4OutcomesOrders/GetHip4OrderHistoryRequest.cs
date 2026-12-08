using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.AnyOf;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip4OutcomesOrders;

/// <summary>
/// The inputs of the GetHip4OrderHistory operation.
/// </summary>
public sealed record GetHip4OrderHistoryRequest
{
    /// <summary>
    /// HIP-4 coin id (e.g., <c>0</c> for outcome 0 Yes side, <c>1</c> for No side). The <c>#</c>-prefixed form (<c>#0</c>, <c>#1</c>) is also accepted.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? Start { get; init; }

    /// <summary>
    /// End timestamp. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? End { get; init; }

    /// <summary>
    /// Opaque pagination cursor: pass <c>meta.next_cursor</c> from the previous page unchanged, with the same filters. Omit it for the first page.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of results (default: 1000, max: 10000)
    /// </summary>
    [Maximum(10000)]
    public int Limit { get; init; } = 1000;

    /// <summary>
    /// Keep events whose status equals this value exactly (case-sensitive), as Hyperliquid names it: for example <c>open</c>, <c>filled</c>, <c>canceled</c>, <c>triggered</c>, <c>rejected</c>, <c>marginCanceled</c>, <c>reduceOnlyCanceled</c>, <c>selfTradeCanceled</c> or <c>siblingFilledCanceled</c>.
    /// </summary>
    public string? Status { get; init; }

    /// <summary>
    /// Keep events whose order type equals this value exactly (case-sensitive), as Hyperliquid names it: for example <c>Limit</c>, <c>Stop Market</c>, <c>Stop Limit</c>, <c>Take Profit Market</c> or <c>Take Profit Limit</c>.
    /// </summary>
    public string? OrderType { get; init; }

    /// <summary>
    /// <c>true</c> keeps only events with status <c>triggered</c>; <c>false</c> keeps every other event. Omit it for all events.
    /// </summary>
    public bool? Triggered { get; init; }

    /// <summary>
    /// Keep events for this wallet address. Exact match: send the address as it appears in responses (lowercase <c>0x</c> hex).
    /// </summary>
    public string? User { get; init; }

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

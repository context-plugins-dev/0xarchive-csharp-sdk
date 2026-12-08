using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.AnyOf;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.LighterOnRobinhoodChainOrderBook;

/// <summary>
/// The inputs of the GetRhLighterOrderbookHistory operation.
/// </summary>
public sealed record GetRhLighterOrderbookHistoryRequest
{
    /// <summary>
    /// Market symbol on Lighter on Robinhood Chain. Perpetuals use the uppercase base symbol (BTC); spot pairs are dashed and USDG-quoted (AAPL-USDG). List markets with GET /v1/rh-lighter/instruments.
    /// </summary>
    public required string Symbol { get; init; }

    /// <summary>
    /// Start timestamp. Defaults to 24h ago. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? Start { get; init; }

    /// <summary>
    /// End timestamp. Defaults to now. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? End { get; init; }

    /// <summary>
    /// Opaque pagination cursor: pass <c>meta.next_cursor</c> from the previous page unchanged, with the same filters. Omit it for the first page.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// <c>granularity=tick</c> only: the <c>data.next_cursor_seq</c> of the previous page, sent with <c>cursor</c>. Many deltas share a millisecond, so tick paging needs both. Ignored at other granularities.
    /// </summary>
    public long? CursorSeq { get; init; }

    /// <summary>
    /// Maximum number of results (default: 100, max: 1000)
    /// </summary>
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Requested price levels per side. The Lighter native L2 route includes all served levels.
    /// </summary>
    public int? Depth { get; init; }

    /// <summary>
    /// Data resolution: checkpoint (1min, default), 30s, 10s, 1s, tick. History starts August 22, 2026 18:43 UTC at every granularity. Billed per row returned (about 1 credit per 1,000 rows, minimum 1 credit per request). Higher resolutions return more rows. <b>Note:</b> When granularity=tick, the response format changes to return <c>checkpoint</c> and <c>deltas</c> instead of a <c>data</c> array. <c>60s</c> and <c>1m</c> are accepted for <c>checkpoint</c>, and <c>delta</c> and <c>deltas</c> for <c>tick</c>. An unrecognised value is currently served as <c>checkpoint</c>.
    /// </summary>
    public Granularity0XarchiveLighterOnRobinhoodChainOrderBookApi Granularity { get; init; } = Granularity0XarchiveLighterOnRobinhoodChainOrderBookApi.Checkpoint;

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

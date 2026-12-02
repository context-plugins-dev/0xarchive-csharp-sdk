using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.AnyOf;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.LighterOnRobinhoodChainTrades;

/// <summary>
/// The inputs of the GetRhLighterTrades operation.
/// </summary>
public sealed record GetRhLighterTradesRequest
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
    /// Keep one side of the tape: <c>buy</c> or <c>sell</c> (case-insensitive). Omit it for both. The filter runs before paging, so a full page still holds <c>limit</c> matching trades and the cursor pages the filtered tape. Any other value answers 400 <c>invalid_parameter</c> with <c>param</c> and <c>valid_values</c>.
    /// </summary>
    public Side10XArchiveLighterOnRobinhoodChainTradesApi? Side { get; init; }

    /// <summary>
    /// Opaque pagination cursor: pass <c>meta.next_cursor</c> from the previous page unchanged, with the same filters. Omit it for the first page.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Maximum number of trades (default: 100, max: 50000).
    /// </summary>
    [Minimum(1)]
    [Maximum(50000)]
    public int Limit { get; init; } = 100;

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

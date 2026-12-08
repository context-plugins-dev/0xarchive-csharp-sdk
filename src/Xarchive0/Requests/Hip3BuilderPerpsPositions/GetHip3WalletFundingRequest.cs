using System.ComponentModel.DataAnnotations;
using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.AnyOf;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.Hip3BuilderPerpsPositions;

/// <summary>
/// The inputs of the GetHip3WalletFunding operation.
/// </summary>
public sealed record GetHip3WalletFundingRequest
{
    /// <summary>
    /// Wallet address: 0x followed by 40 hex characters (case-insensitive).
    /// </summary>
    [RegularExpression("^0x[0-9a-fA-F]{40}$")]
    public required string Address { get; init; }

    /// <summary>
    /// Inclusive start. Defaults to 24 hours before <c>end</c>. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? Start { get; init; }

    /// <summary>
    /// Exclusive end. Defaults to now. At most 31 days after <c>start</c>. Accepts Unix milliseconds or an RFC 3339 UTC string such as <c>2026-01-01T00:00:00Z</c>.
    /// </summary>
    public TimeInput? End { get; init; }

    /// <summary>
    /// Only this market, in <c>dex:COIN</c> form (e.g. xyz:TSLA). Must agree with <c>dex</c> when both are set.
    /// </summary>
    public string? Symbol { get; init; }

    /// <summary>
    /// Restrict to one HIP-3 dex (for example <c>xyz</c>).
    /// </summary>
    public string? Dex { get; init; }

    /// <summary>
    /// Maximum rows per page (default 500, max 5000).
    /// </summary>
    [Minimum(1)]
    [Maximum(5000)]
    public int Limit { get; init; } = 500;

    /// <summary>
    /// Opaque pagination cursor: pass <c>meta.next_cursor</c> from the previous page unchanged, with the same filters. Omit it for the first page. Keep every other parameter unchanged.
    /// </summary>
    public string? Cursor { get; init; }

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

using System;
using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidWallets;

/// <summary>
/// The inputs of the ClassifyHyperliquidWallets operation.
/// </summary>
public sealed record ClassifyHyperliquidWalletsRequest
{
    /// <summary>
    /// Minimum order count. Default 100.
    /// </summary>
    public long MinOrders { get; init; } = 100L;

    /// <summary>
    /// Minimum fill volume in USD.
    /// </summary>
    public double MinVolumeUsd { get; init; } = 0d;

    /// <summary>
    /// Metric to sort by.
    /// </summary>
    public Sort Sort { get; init; } = Sort.TotalOrders;

    /// <summary>
    /// Sort order.
    /// </summary>
    public Order Order { get; init; } = Order.Desc;

    /// <summary>
    /// Maximum wallets to return (default: 100, max: 1000).
    /// </summary>
    [Minimum(1)]
    [Maximum(1000)]
    public int Limit { get; init; } = 100;

    /// <summary>
    /// Pagination offset. Capped at 100000.
    /// </summary>
    [Maximum(100000)]
    public int Offset { get; init; } = 0;

    /// <summary>
    /// Filter wallets by TWAP usage.
    /// </summary>
    public bool? UsesTwap { get; init; }

    /// <summary>
    /// Filter wallets by priority-gas usage.
    /// </summary>
    public bool? UsesPriorityGas { get; init; }

    /// <summary>
    /// Minimum cancel rate, from 0.0 to 1.0.
    /// </summary>
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? MinCancelRate { get; init; }

    /// <summary>
    /// Maximum cancel rate, from 0.0 to 1.0.
    /// </summary>
    [Minimum(0.0)]
    [Maximum(1.0)]
    public double? MaxCancelRate { get; init; }

    /// <summary>
    /// Daily snapshot date (YYYY-MM-DD). Defaults to yesterday.
    /// </summary>
    public DateTimeOffset? Date { get; init; }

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

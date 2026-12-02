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
}

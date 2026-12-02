using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Requests.HyperliquidLiquidations;

/// <summary>
/// The inputs of the GetHyperliquidLiquidationLevels operation.
/// </summary>
public sealed record GetHyperliquidLiquidationLevelsRequest
{
    /// <summary>
    /// Trading pair symbol.
    /// </summary>
    public required string Symbol { get; init; }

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

    /// <summary>
    /// Point-in-time read: epoch milliseconds (UTC). Serves the newest snapshot at or before this instant. Omit for the latest snapshot. History begins 2026-07-27; earlier instants return 404.
    /// </summary>
    public long? At { get; init; }
}

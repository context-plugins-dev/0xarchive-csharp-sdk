using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Projected forced-liquidation levels computed from clearinghouse positions and margin state (positions plus maintenance-margin tiers), aggregated into price buckets around the snapshot mark price. Snapshots are computed roughly every 5 minutes; snapshot_ts identifies the snapshot served.
/// </summary>
public record LiquidationLevelsData
{
    /// <summary>
    /// Mark price at the snapshot, center of the requested range.
    /// </summary>
    [JsonPropertyName("mid_price")]
    public required double MidPrice { get; init; }

    /// <summary>
    /// UTC snapshot time the levels reflect. Treat snapshots older than 2 hours as stale.
    /// </summary>
    [JsonPropertyName("snapshot_ts")]
    public required string SnapshotTs { get; init; }

    /// <summary>
    /// Hyperliquid block height the snapshot reflects.
    /// </summary>
    [JsonPropertyName("block_number")]
    public required long BlockNumber { get; init; }

    /// <summary>
    /// Total long notional at risk across the whole book, not only the returned window.
    /// </summary>
    [JsonPropertyName("total_long")]
    public required double TotalLong { get; init; }

    /// <summary>
    /// Total short notional at risk across the whole book.
    /// </summary>
    [JsonPropertyName("total_short")]
    public required double TotalShort { get; init; }

    /// <summary>
    /// Notional reported in totals but computed approximately or not assigned to a returned bucket. For HIP-3, cross-margined exposure is reported here and excluded from buckets.
    /// </summary>
    [JsonPropertyName("flagged_notional")]
    public required double FlaggedNotional { get; init; }

    /// <summary>
    /// Snapshot storage form used to answer the request. raw means query-time bins over stored fine-grained levels; histogram means proportional re-binning of a retained base histogram.
    /// </summary>
    [JsonPropertyName("source")]
    public required Source0XArchiveHip3LiquidationsApi Source { get; init; }

    /// <summary>
    /// Stored source-bin width in price units. Present only when source is histogram.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_bin_width")]
    public double? SourceBinWidth { get; init; }

    [JsonPropertyName("levels")]
    public required IReadOnlyList<LiquidationLevelBucket> Levels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

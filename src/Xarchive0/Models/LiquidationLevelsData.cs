using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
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
    /// UTC snapshot time the levels reflect. Treat snapshots older than 2 hours as stale. By default a UTC string in <c>YYYY-MM-DD HH:MM:SS.mmm</c> form. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and <c>snapshot_ts_ms</c> carries the instant as Unix milliseconds.
    /// </summary>
    [JsonPropertyName("snapshot_ts")]
    public required string SnapshotTs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// With <c>0xArchive-Version: 2026-10-01</c> only: <c>snapshot_ts</c> as Unix milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_ts_ms")]
    public long? SnapshotTsMs { get; init; }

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
    public required Source0XarchiveHip3LiquidationsApi Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Stored source-bin width in price units. Present only when source is histogram.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source_bin_width")]
    public double? SourceBinWidth { get; init; }

    [JsonPropertyName("levels")]
    public required IReadOnlyList<LiquidationLevelBucket> Levels
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LiquidationLevelsData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return MidPrice.ValueEquals(other.MidPrice)
            && SnapshotTs.ValueEquals(other.SnapshotTs)
            && SnapshotTsMs.ValueEquals(other.SnapshotTsMs)
            && BlockNumber.ValueEquals(other.BlockNumber)
            && TotalLong.ValueEquals(other.TotalLong)
            && TotalShort.ValueEquals(other.TotalShort)
            && FlaggedNotional.ValueEquals(other.FlaggedNotional)
            && Source.ValueEquals(other.Source)
            && SourceBinWidth.ValueEquals(other.SourceBinWidth)
            && Levels.ValueEquals(other.Levels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(MidPrice);
        hash.AddValue(SnapshotTs);
        hash.AddValue(SnapshotTsMs);
        hash.AddValue(BlockNumber);
        hash.AddValue(TotalLong);
        hash.AddValue(TotalShort);
        hash.AddValue(FlaggedNotional);
        hash.AddValue(Source);
        hash.AddValue(SourceBinWidth);
        hash.AddValue(Levels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

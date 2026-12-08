using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One historical liquidation-levels snapshot. levels is omitted when summary=true.
/// </summary>
public record LiquidationLevelsHistoryItem
{
    /// <summary>
    /// UTC snapshot time. By default a UTC string in <c>YYYY-MM-DD HH:MM:SS.mmm</c> form. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and <c>snapshot_ts_ms</c> carries the instant as Unix milliseconds.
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

    [JsonPropertyName("block_number")]
    public required long BlockNumber { get; init; }

    [JsonPropertyName("mid_price")]
    public required double MidPrice { get; init; }

    [JsonPropertyName("total_long")]
    public required double TotalLong { get; init; }

    [JsonPropertyName("total_short")]
    public required double TotalShort { get; init; }

    [JsonPropertyName("flagged_notional")]
    public required double FlaggedNotional { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("levels")]
    public IReadOnlyList<LiquidationLevelBucket>? Levels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LiquidationLevelsHistoryItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapshotTs.ValueEquals(other.SnapshotTs)
            && SnapshotTsMs.ValueEquals(other.SnapshotTsMs)
            && BlockNumber.ValueEquals(other.BlockNumber)
            && MidPrice.ValueEquals(other.MidPrice)
            && TotalLong.ValueEquals(other.TotalLong)
            && TotalShort.ValueEquals(other.TotalShort)
            && FlaggedNotional.ValueEquals(other.FlaggedNotional)
            && Levels.ValueEquals(other.Levels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapshotTs);
        hash.AddValue(SnapshotTsMs);
        hash.AddValue(BlockNumber);
        hash.AddValue(MidPrice);
        hash.AddValue(TotalLong);
        hash.AddValue(TotalShort);
        hash.AddValue(FlaggedNotional);
        hash.AddValue(Levels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One historical trigger-levels snapshot (15-minute cadence). levels is omitted when summary=true.
/// </summary>
public record TriggerLevelsHistoryItem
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

    [JsonPropertyName("mid_price")]
    public required double MidPrice { get; init; }

    [JsonPropertyName("total_bid_size")]
    public required double TotalBidSize { get; init; }

    [JsonPropertyName("total_ask_size")]
    public required double TotalAskSize { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("levels")]
    public IReadOnlyList<TriggerLevel>? Levels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TriggerLevelsHistoryItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SnapshotTs.ValueEquals(other.SnapshotTs)
            && SnapshotTsMs.ValueEquals(other.SnapshotTsMs)
            && MidPrice.ValueEquals(other.MidPrice)
            && TotalBidSize.ValueEquals(other.TotalBidSize)
            && TotalAskSize.ValueEquals(other.TotalAskSize)
            && Levels.ValueEquals(other.Levels)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SnapshotTs);
        hash.AddValue(SnapshotTsMs);
        hash.AddValue(MidPrice);
        hash.AddValue(TotalBidSize);
        hash.AddValue(TotalAskSize);
        hash.AddValue(Levels);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

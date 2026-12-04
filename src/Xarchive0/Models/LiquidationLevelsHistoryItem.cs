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
    [JsonPropertyName("snapshot_ts")]
    public required string SnapshotTs
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

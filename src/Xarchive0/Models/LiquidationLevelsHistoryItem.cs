using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One historical liquidation-levels snapshot. levels is omitted when summary=true.
/// </summary>
public record LiquidationLevelsHistoryItem
{
    [JsonPropertyName("snapshot_ts")]
    public required string SnapshotTs { get; init; }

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
}

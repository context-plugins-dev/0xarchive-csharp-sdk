using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One historical trigger-levels snapshot (15-minute cadence). levels is omitted when summary=true.
/// </summary>
public record TriggerLevelsHistoryItem
{
    [JsonPropertyName("snapshot_ts")]
    public required string SnapshotTs { get; init; }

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
}

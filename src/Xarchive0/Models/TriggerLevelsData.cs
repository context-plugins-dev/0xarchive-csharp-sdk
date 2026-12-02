using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Currently pending stop-loss and take-profit trigger orders grouped into price buckets around the current mid/mark price. Voluntary trigger orders, not projected forced liquidations.
/// </summary>
public record TriggerLevelsData
{
    /// <summary>
    /// Current mid/mark price, center of the requested range.
    /// </summary>
    [JsonPropertyName("mid_price")]
    public required double MidPrice { get; init; }

    /// <summary>
    /// UTC RFC3339 server time the pending-trigger state was read. The map is current-state; use this to detect staleness.
    /// </summary>
    [JsonPropertyName("as_of")]
    public required string AsOf { get; init; }

    /// <summary>
    /// Total pending bid size across the returned window.
    /// </summary>
    [JsonPropertyName("total_bid_size")]
    public required double TotalBidSize { get; init; }

    /// <summary>
    /// Total pending ask size across the returned window.
    /// </summary>
    [JsonPropertyName("total_ask_size")]
    public required double TotalAskSize { get; init; }

    [JsonPropertyName("levels")]
    public required IReadOnlyList<TriggerLevel> Levels { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

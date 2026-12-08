using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Full-depth L2 aggregate diff event derived from L4 deltas
/// </summary>
public record L2OrderBookDiff
{
    /// <summary>
    /// Time of the block that produced the diff (UTC). Diffs stored before the 2026-11-14 release can share one time for every diff written in the same minute.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Hyperliquid block number for the diff event
    /// </summary>
    [JsonPropertyName("block_number")]
    public required long BlockNumber { get; init; }

    /// <summary>
    /// Book side: B for bid, A for ask
    /// </summary>
    [JsonPropertyName("side")]
    public required Side Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Price level changed by this diff
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// Aggregate size at the price level after the diff
    /// </summary>
    [JsonPropertyName("size")]
    public required double Size { get; init; }

    /// <summary>
    /// Number of orders at the price level after the diff
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

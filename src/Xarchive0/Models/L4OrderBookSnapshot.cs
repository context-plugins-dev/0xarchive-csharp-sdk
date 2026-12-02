using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Current or reconstructed Hyperliquid-family L4 orderbook snapshot.
/// </summary>
public record L4OrderBookSnapshot
{
    /// <summary>
    /// Trading pair or market symbol.
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin { get; init; }

    /// <summary>
    /// Snapshot timestamp in UTC.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Timestamp of the checkpoint used for this snapshot.
    /// </summary>
    [JsonPropertyName("checkpoint_timestamp")]
    public required DateTimeOffset CheckpointTimestamp { get; init; }

    /// <summary>
    /// Number of L4 diffs applied after the checkpoint.
    /// </summary>
    [JsonPropertyName("diffs_applied")]
    public required int DiffsApplied { get; init; }

    /// <summary>
    /// Last Hyperliquid block represented by this snapshot.
    /// </summary>
    [JsonPropertyName("last_block_number")]
    public required long LastBlockNumber { get; init; }

    /// <summary>
    /// Bid-side resting orders, best price first.
    /// </summary>
    [JsonPropertyName("bids")]
    public required IReadOnlyList<L4Order> Bids { get; init; }

    /// <summary>
    /// Ask-side resting orders, best price first.
    /// </summary>
    [JsonPropertyName("asks")]
    public required IReadOnlyList<L4Order> Asks { get; init; }

    /// <summary>
    /// Number of bid orders in the full stored/reconstructed checkpoint before optional depth truncates returned bids/asks.
    /// </summary>
    [JsonPropertyName("bid_count")]
    public required int BidCount { get; init; }

    /// <summary>
    /// Number of ask orders in the full stored/reconstructed checkpoint before optional depth truncates returned bids/asks.
    /// </summary>
    [JsonPropertyName("ask_count")]
    public required int AskCount { get; init; }

    /// <summary>
    /// Aggregate venue-native bid size in the full stored/reconstructed checkpoint before optional depth truncates returned bids/asks.
    /// </summary>
    [JsonPropertyName("total_bid_size")]
    public required double TotalBidSize { get; init; }

    /// <summary>
    /// Aggregate venue-native ask size in the full stored/reconstructed checkpoint before optional depth truncates returned bids/asks.
    /// </summary>
    [JsonPropertyName("total_ask_size")]
    public required double TotalAskSize { get; init; }

    /// <summary>
    /// True only when a reconstructed historical book has best bid greater than or equal to best ask; omitted for clean snapshots.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_crossed")]
    public bool? IsCrossed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

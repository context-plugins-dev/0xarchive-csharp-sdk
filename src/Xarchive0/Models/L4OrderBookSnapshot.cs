using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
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
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time of the book (UTC). The latest book carries the block time of the last block applied to it; a book read at a requested <c>timestamp</c> carries that instant.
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
    public required IReadOnlyList<L4Order> Bids
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Ask-side resting orders, best price first.
    /// </summary>
    [JsonPropertyName("asks")]
    public required IReadOnlyList<L4Order> Asks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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

    public virtual bool Equals(L4OrderBookSnapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Coin.ValueEquals(other.Coin)
            && Timestamp.ValueEquals(other.Timestamp)
            && CheckpointTimestamp.ValueEquals(other.CheckpointTimestamp)
            && DiffsApplied.ValueEquals(other.DiffsApplied)
            && LastBlockNumber.ValueEquals(other.LastBlockNumber)
            && Bids.ValueEquals(other.Bids)
            && Asks.ValueEquals(other.Asks)
            && BidCount.ValueEquals(other.BidCount)
            && AskCount.ValueEquals(other.AskCount)
            && TotalBidSize.ValueEquals(other.TotalBidSize)
            && TotalAskSize.ValueEquals(other.TotalAskSize)
            && IsCrossed.ValueEquals(other.IsCrossed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Coin);
        hash.AddValue(Timestamp);
        hash.AddValue(CheckpointTimestamp);
        hash.AddValue(DiffsApplied);
        hash.AddValue(LastBlockNumber);
        hash.AddValue(Bids);
        hash.AddValue(Asks);
        hash.AddValue(BidCount);
        hash.AddValue(AskCount);
        hash.AddValue(TotalBidSize);
        hash.AddValue(TotalAskSize);
        hash.AddValue(IsCrossed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

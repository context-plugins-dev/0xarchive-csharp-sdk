using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Current or historical Lighter L3 orderbook snapshot.
/// </summary>
public record L3OrderBookSnapshot
{
    /// <summary>
    /// Lighter trading pair symbol.
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Snapshot timestamp in UTC.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Individual resting orders in the served L3 view.
    /// </summary>
    [JsonPropertyName("orders")]
    public required IReadOnlyList<L3Order> Orders
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Bid order count for the stored checkpoint view.
    /// </summary>
    [JsonPropertyName("bid_count")]
    public required int BidCount { get; init; }

    /// <summary>
    /// Ask order count for the stored checkpoint view.
    /// </summary>
    [JsonPropertyName("ask_count")]
    public required int AskCount { get; init; }

    /// <summary>
    /// Aggregate remaining venue-native size across bids.
    /// </summary>
    [JsonPropertyName("total_bid_size")]
    public required double TotalBidSize { get; init; }

    /// <summary>
    /// Aggregate remaining venue-native size across asks.
    /// </summary>
    [JsonPropertyName("total_ask_size")]
    public required double TotalAskSize { get; init; }

    /// <summary>
    /// Mid price as a decimal string when both sides are present; null otherwise.
    /// </summary>
    [JsonPropertyName("mid_price")]
    public required string? MidPrice { get; init; }

    /// <summary>
    /// Absolute spread as a decimal string when both sides are present; null otherwise.
    /// </summary>
    [JsonPropertyName("spread")]
    public required string? Spread { get; init; }

    /// <summary>
    /// Spread in basis points as a decimal string when both sides are present; null otherwise.
    /// </summary>
    [JsonPropertyName("spread_bps")]
    public required string? SpreadBps { get; init; }

    /// <summary>
    /// True when the stored checkpoint reached the 250-orders-per-side ingestion cap.
    /// </summary>
    [JsonPropertyName("truncated")]
    public required bool Truncated { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(L3OrderBookSnapshot? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Coin.ValueEquals(other.Coin)
            && Timestamp.ValueEquals(other.Timestamp)
            && Orders.ValueEquals(other.Orders)
            && BidCount.ValueEquals(other.BidCount)
            && AskCount.ValueEquals(other.AskCount)
            && TotalBidSize.ValueEquals(other.TotalBidSize)
            && TotalAskSize.ValueEquals(other.TotalAskSize)
            && MidPrice.ValueEquals(other.MidPrice)
            && Spread.ValueEquals(other.Spread)
            && SpreadBps.ValueEquals(other.SpreadBps)
            && Truncated.ValueEquals(other.Truncated)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Coin);
        hash.AddValue(Timestamp);
        hash.AddValue(Orders);
        hash.AddValue(BidCount);
        hash.AddValue(AskCount);
        hash.AddValue(TotalBidSize);
        hash.AddValue(TotalAskSize);
        hash.AddValue(MidPrice);
        hash.AddValue(Spread);
        hash.AddValue(SpreadBps);
        hash.AddValue(Truncated);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

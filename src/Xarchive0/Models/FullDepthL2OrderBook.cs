using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// 0xArchive full-depth aggregated L2 order book snapshot derived from L4 data
/// </summary>
public record FullDepthL2OrderBook
{
    /// <summary>
    /// Trading pair symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trading pair symbol (deprecated, use symbol instead)
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Time of the book (UTC, RFC 3339): the block time of the last block applied to it. The latest book, read without <c>timestamp</c>, is <c>null</c> while that block time is not known. Checkpoints read with <c>timestamp</c> or from <c>/l2/history</c> that were stored before the 2026-11-14 release can carry the time they were written instead.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset? Timestamp { get; init; }

    /// <summary>
    /// Bid price levels (best bid first)
    /// </summary>
    [JsonPropertyName("bids")]
    public required IReadOnlyList<PriceLevel> Bids
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Ask price levels (best ask first)
    /// </summary>
    [JsonPropertyName("asks")]
    public required IReadOnlyList<PriceLevel> Asks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Mid price (best bid + best ask) / 2
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mid_price")]
    public string? MidPrice { get; init; }

    /// <summary>
    /// Spread in absolute terms (best ask - best bid)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spread")]
    public string? Spread { get; init; }

    /// <summary>
    /// Spread in basis points
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("spread_bps")]
    public string? SpreadBps { get; init; }

    /// <summary>
    /// Total bid price levels available before any depth truncation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bid_levels")]
    public int? BidLevels { get; init; }

    /// <summary>
    /// Total ask price levels available before any depth truncation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ask_levels")]
    public int? AskLevels { get; init; }

    /// <summary>
    /// Aggregate bid size across the available full-depth L2 book
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_bid_size")]
    public double? TotalBidSize { get; init; }

    /// <summary>
    /// Aggregate ask size across the available full-depth L2 book
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_ask_size")]
    public double? TotalAskSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FullDepthL2OrderBook? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Symbol.ValueEquals(other.Symbol)
            && Coin.ValueEquals(other.Coin)
            && Timestamp.ValueEquals(other.Timestamp)
            && Bids.ValueEquals(other.Bids)
            && Asks.ValueEquals(other.Asks)
            && MidPrice.ValueEquals(other.MidPrice)
            && Spread.ValueEquals(other.Spread)
            && SpreadBps.ValueEquals(other.SpreadBps)
            && BidLevels.ValueEquals(other.BidLevels)
            && AskLevels.ValueEquals(other.AskLevels)
            && TotalBidSize.ValueEquals(other.TotalBidSize)
            && TotalAskSize.ValueEquals(other.TotalAskSize)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Symbol);
        hash.AddValue(Coin);
        hash.AddValue(Timestamp);
        hash.AddValue(Bids);
        hash.AddValue(Asks);
        hash.AddValue(MidPrice);
        hash.AddValue(Spread);
        hash.AddValue(SpreadBps);
        hash.AddValue(BidLevels);
        hash.AddValue(AskLevels);
        hash.AddValue(TotalBidSize);
        hash.AddValue(TotalAskSize);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// L2 order book snapshot
/// </summary>
public record OrderBook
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
    /// Snapshot timestamp (UTC)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrderBook? other)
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

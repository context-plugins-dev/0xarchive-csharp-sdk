using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record FullDepthL2OrderBook
{
    /// <summary>
    /// Trading pair symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    /// <summary>
    /// Trading pair symbol (deprecated, use symbol instead)
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin { get; init; }

    /// <summary>
    /// Snapshot timestamp (UTC)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Bid price levels (best bid first)
    /// </summary>
    [JsonPropertyName("bids")]
    public required IReadOnlyList<PriceLevel> Bids { get; init; }

    /// <summary>
    /// Ask price levels (best ask first)
    /// </summary>
    [JsonPropertyName("asks")]
    public required IReadOnlyList<PriceLevel> Asks { get; init; }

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
}

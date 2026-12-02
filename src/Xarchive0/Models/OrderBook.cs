using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

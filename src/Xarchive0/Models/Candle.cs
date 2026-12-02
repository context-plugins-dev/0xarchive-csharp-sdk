using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// OHLCV candle data
/// </summary>
public record Candle
{
    /// <summary>
    /// Candle start timestamp (ISO 8601 UTC)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Opening price
    /// </summary>
    [JsonPropertyName("open")]
    public required double Open { get; init; }

    /// <summary>
    /// Highest price during interval
    /// </summary>
    [JsonPropertyName("high")]
    public required double High { get; init; }

    /// <summary>
    /// Lowest price during interval
    /// </summary>
    [JsonPropertyName("low")]
    public required double Low { get; init; }

    /// <summary>
    /// Closing price
    /// </summary>
    [JsonPropertyName("close")]
    public required double Close { get; init; }

    /// <summary>
    /// Trading volume in base asset
    /// </summary>
    [JsonPropertyName("volume")]
    public required double Volume { get; init; }

    /// <summary>
    /// Trading volume in quote asset (USD)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quote_volume")]
    public double? QuoteVolume { get; init; }

    /// <summary>
    /// Number of trades in interval
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trade_count")]
    public int? TradeCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

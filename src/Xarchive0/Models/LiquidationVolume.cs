using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Aggregated liquidation volume for a time bucket
/// </summary>
public record LiquidationVolume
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
    /// Bucket start timestamp (UTC)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Total liquidation volume in USD
    /// </summary>
    [JsonPropertyName("total_usd")]
    public required double TotalUsd { get; init; }

    /// <summary>
    /// Long liquidation volume in USD
    /// </summary>
    [JsonPropertyName("long_usd")]
    public required double LongUsd { get; init; }

    /// <summary>
    /// Short liquidation volume in USD
    /// </summary>
    [JsonPropertyName("short_usd")]
    public required double ShortUsd { get; init; }

    /// <summary>
    /// Total number of liquidations
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// Number of long liquidations
    /// </summary>
    [JsonPropertyName("long_count")]
    public required int LongCount { get; init; }

    /// <summary>
    /// Number of short liquidations
    /// </summary>
    [JsonPropertyName("short_count")]
    public required int ShortCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

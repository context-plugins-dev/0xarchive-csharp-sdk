using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.AnyOf;

namespace Xarchive0.Models;

/// <summary>
/// One Lighter liquidation volume bucket. Lighter and Lighter on Robinhood Chain report the total only (no long and short split).
/// </summary>
public record LighterLiquidationVolume
{
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Bucket start (UTC). By default an integer, Unix milliseconds. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and the integer moves to <c>timestamp_ms</c>.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required Timestamp Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// With <c>0xArchive-Version: 2026-10-01</c> only: <c>timestamp</c> as Unix milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp_ms")]
    public long? TimestampMs { get; init; }

    /// <summary>
    /// Liquidated notional in the bucket, USD.
    /// </summary>
    [JsonPropertyName("total_usd")]
    public required double TotalUsd { get; init; }

    /// <summary>
    /// Liquidations in the bucket.
    /// </summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

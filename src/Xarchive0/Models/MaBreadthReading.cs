using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One moving-average breadth reading: the last reading of a bucket.
/// </summary>
public record MaBreadthReading
{
    /// <summary>
    /// Bucket open time, RFC 3339 UTC.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// <c>timestamp</c> as Unix milliseconds.
    /// </summary>
    [JsonPropertyName("timestamp_ms")]
    public required long TimestampMs { get; init; }

    /// <summary>
    /// The reading's instant: the bucket's end, or for the bucket still forming the newest settled minute, about 4 minutes before now.
    /// </summary>
    [JsonPropertyName("calculated_at")]
    public required DateTimeOffset CalculatedAt { get; init; }

    /// <summary>
    /// <c>calculated_at</c> as Unix milliseconds.
    /// </summary>
    [JsonPropertyName("calculated_at_ms")]
    public required long CalculatedAtMs { get; init; }

    /// <summary>
    /// The moving average's length in days.
    /// </summary>
    [JsonPropertyName("n")]
    public required N N
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Version of the method: <c>ma-breadth/1</c>.
    /// </summary>
    [JsonPropertyName("method")]
    public required string Method
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// 100 * above / eligible, to 4 decimals. Null when nothing is eligible, never 0.
    /// </summary>
    [JsonPropertyName("value_pct")]
    public required double? ValuePct { get; init; }

    /// <summary>
    /// eligible / candidates, to 4 decimals. It depends on n and falls as perps delist: it is not a data-quality measure and is not comparable with breadth above session VWAP.
    /// </summary>
    [JsonPropertyName("coverage_ratio")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double CoverageRatio { get; init; }

    /// <summary>
    /// The counts a moving-average breadth reading is made from. <c>above + at + below = eligible</c>; <c>eligible + excluded_stale_price + excluded_short_history = candidates</c>.
    /// </summary>
    [JsonPropertyName("counts")]
    public required MaBreadthCounts Counts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Quartiles of price / average - 1 over the eligible perps, to 6 decimals, linear interpolation. Each is null when nothing is eligible, never 0.
    /// </summary>
    [JsonPropertyName("distance")]
    public required MaBreadthDistance Distance
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Every candle the reading uses is final. A final reading changes only if the candles it uses are rebuilt.
    /// </summary>
    [JsonPropertyName("is_final")]
    public required bool IsFinal { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

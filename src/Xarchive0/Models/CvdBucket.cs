using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.AnyOf;

namespace Xarchive0.Models;

/// <summary>
/// Cumulative volume delta bucket.
/// </summary>
public record CvdBucket
{
    /// <summary>
    /// Bucket open time (UTC). By default an integer, Unix milliseconds. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and the integer moves to <c>timestamp_ms</c>.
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
    /// Buy-side volume for the bucket.
    /// </summary>
    [JsonPropertyName("buy_volume")]
    public required double BuyVolume { get; init; }

    /// <summary>
    /// Sell-side volume for the bucket.
    /// </summary>
    [JsonPropertyName("sell_volume")]
    public required double SellVolume { get; init; }

    /// <summary>
    /// buy_volume minus sell_volume for this bucket.
    /// </summary>
    [JsonPropertyName("delta")]
    public required double Delta { get; init; }

    /// <summary>
    /// Running total of <c>delta</c> from the first bucket of this response. It restarts on every page, so rebuild it from <c>delta</c> when joining pages.
    /// </summary>
    [JsonPropertyName("cumulative_delta")]
    public required double CumulativeDelta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

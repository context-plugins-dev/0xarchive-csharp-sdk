using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Cumulative volume delta bucket.
/// </summary>
public record CvdBucket
{
    /// <summary>
    /// Bucket timestamp in Unix milliseconds.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required long Timestamp { get; init; }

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
    /// Running cumulative delta over the returned window.
    /// </summary>
    [JsonPropertyName("cumulative_delta")]
    public required double CumulativeDelta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

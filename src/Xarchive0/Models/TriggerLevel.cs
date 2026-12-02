using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Aggregated currently open trigger orders at one rounded price bucket.
/// </summary>
public record TriggerLevel
{
    /// <summary>
    /// Rounded trigger price bucket.
    /// </summary>
    [JsonPropertyName("price_bucket")]
    public required double PriceBucket { get; init; }

    /// <summary>
    /// Number of bid-side trigger orders in the bucket.
    /// </summary>
    [JsonPropertyName("bid_count")]
    public required long BidCount { get; init; }

    /// <summary>
    /// Bid-side trigger size in the bucket.
    /// </summary>
    [JsonPropertyName("bid_size")]
    public required double BidSize { get; init; }

    /// <summary>
    /// Number of ask-side trigger orders in the bucket.
    /// </summary>
    [JsonPropertyName("ask_count")]
    public required long AskCount { get; init; }

    /// <summary>
    /// Ask-side trigger size in the bucket.
    /// </summary>
    [JsonPropertyName("ask_size")]
    public required double AskSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

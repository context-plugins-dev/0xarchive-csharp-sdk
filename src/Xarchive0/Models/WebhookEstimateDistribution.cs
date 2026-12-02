using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Quantiles of the primary metric over the matched occurrences, for choosing a threshold against real history.
/// </summary>
public record WebhookEstimateDistribution
{
    /// <summary>
    /// Occurrences the quantiles are computed over.
    /// </summary>
    [JsonPropertyName("n")]
    public required long N { get; init; }

    /// <summary>
    /// Median.
    /// </summary>
    [JsonPropertyName("p50")]
    public required double P50 { get; init; }

    /// <summary>
    /// 90th percentile.
    /// </summary>
    [JsonPropertyName("p90")]
    public required double P90 { get; init; }

    /// <summary>
    /// 99th percentile.
    /// </summary>
    [JsonPropertyName("p99")]
    public required double P99 { get; init; }

    /// <summary>
    /// Largest value seen.
    /// </summary>
    [JsonPropertyName("max")]
    public required double Max { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Empirical data cadence measurement based on last 7 days of data
/// </summary>
public record DataCadence
{
    /// <summary>
    /// Median interval between consecutive records in seconds
    /// </summary>
    [JsonPropertyName("median_interval_seconds")]
    public required double MedianIntervalSeconds { get; init; }

    /// <summary>
    /// 95th percentile interval between consecutive records in seconds
    /// </summary>
    [JsonPropertyName("p95_interval_seconds")]
    public required double P95IntervalSeconds { get; init; }

    /// <summary>
    /// Number of intervals sampled for this measurement
    /// </summary>
    [JsonPropertyName("sample_count")]
    public required long SampleCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

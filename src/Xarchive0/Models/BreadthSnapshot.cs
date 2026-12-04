using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Models;

/// <summary>
/// Aggregate percentage of eligible HIP-3 instruments trading above their current UTC-session VWAP. Per-symbol VWAPs are not served.
/// </summary>
public record BreadthSnapshot
{
    /// <summary>
    /// UTC session date.
    /// </summary>
    [JsonPropertyName("session_date")]
    public required DateTimeOffset SessionDate { get; init; }

    /// <summary>
    /// Timestamp when this snapshot was calculated.
    /// </summary>
    [JsonPropertyName("calculated_at")]
    public required DateTimeOffset CalculatedAt { get; init; }

    /// <summary>
    /// 100 times above divided by eligible; null when eligible is zero.
    /// </summary>
    [JsonPropertyName("value_pct")]
    public required double? ValuePct { get; init; }

    /// <summary>
    /// Eligible divided by candidates, constrained to the range 0..1.
    /// </summary>
    [JsonPropertyName("coverage_ratio")]
    [Minimum(0.0)]
    [Maximum(1.0)]
    public required double CoverageRatio { get; init; }

    /// <summary>
    /// Auditable counts behind an aggregate HIP-3 breadth snapshot.
    /// </summary>
    [JsonPropertyName("counts")]
    public required BreadthCounts Counts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-builder-namespace count breakdowns keyed by namespace.
    /// </summary>
    [JsonPropertyName("namespaces")]
    public required BreadthNamespaceCounts Namespaces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

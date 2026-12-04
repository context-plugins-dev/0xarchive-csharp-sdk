using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Models;

/// <summary>
/// Aggregate percentage of eligible Hyperliquid core perpetual or HIP-3 instruments trading above their current UTC-session VWAP. The same validated snapshot shape is used for both families; per-symbol VWAPs are not served.
/// </summary>
public record BreadthSnapshot0XArchiveHyperliquidBreadthApi
{
    /// <summary>
    /// UTC session date.
    /// </summary>
    [JsonPropertyName("session_date")]
    public required DateTimeOffset SessionDate { get; init; }

    /// <summary>
    /// UTC calculation cutoff for this validated snapshot. It identifies the cutoff used for included candle data and is not a source-freshness guarantee.
    /// </summary>
    [JsonPropertyName("calculated_at")]
    public required DateTimeOffset CalculatedAt { get; init; }

    /// <summary>
    /// 100 times above divided by eligible; null when eligible is zero and never interpret null as 0%.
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
    /// Auditable counts behind an aggregate Hyperliquid core perpetual or HIP-3 breadth snapshot.
    /// </summary>
    [JsonPropertyName("counts")]
    public required BreadthCounts0XArchiveHyperliquidBreadthApi Counts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Per-namespace count breakdowns for the shared core and HIP-3 breadth shape. Core perpetual responses always return empty maps. HIP-3 responses use builder namespace keys where counts are nonzero, so an individual map may be empty.
    /// </summary>
    [JsonPropertyName("namespaces")]
    public required BreadthNamespaceCounts0XArchiveHyperliquidBreadthApi Namespaces
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

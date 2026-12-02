using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Per-builder-namespace count breakdowns keyed by namespace.
/// </summary>
public record BreadthNamespaceCounts
{
    /// <summary>
    /// Eligible instrument counts by builder namespace.
    /// </summary>
    [JsonPropertyName("eligible")]
    public required IReadOnlyDictionary<string, int> Eligible { get; init; }

    /// <summary>
    /// Above-VWAP counts by builder namespace.
    /// </summary>
    [JsonPropertyName("above")]
    public required IReadOnlyDictionary<string, int> Above { get; init; }

    /// <summary>
    /// At-VWAP counts by builder namespace.
    /// </summary>
    [JsonPropertyName("at")]
    public required IReadOnlyDictionary<string, int> At { get; init; }

    /// <summary>
    /// Below-VWAP counts by builder namespace.
    /// </summary>
    [JsonPropertyName("below")]
    public required IReadOnlyDictionary<string, int> Below { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Per-namespace count breakdowns for the shared core and HIP-3 breadth shape. Core perpetual responses always return empty maps. HIP-3 responses use builder namespace keys where counts are nonzero, so an individual map may be empty.
/// </summary>
public record BreadthNamespaceCounts0XArchiveHyperliquidBreadthApi
{
    /// <summary>
    /// Eligible instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("eligible")]
    public required IReadOnlyDictionary<string, int> Eligible { get; init; }

    /// <summary>
    /// Above-VWAP instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("above")]
    public required IReadOnlyDictionary<string, int> Above { get; init; }

    /// <summary>
    /// At-VWAP instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("at")]
    public required IReadOnlyDictionary<string, int> At { get; init; }

    /// <summary>
    /// Below-VWAP instrument counts by builder namespace for HIP-3; always empty for core perpetuals.
    /// </summary>
    [JsonPropertyName("below")]
    public required IReadOnlyDictionary<string, int> Below { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

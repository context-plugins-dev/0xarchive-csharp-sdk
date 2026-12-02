using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Per-symbol coverage response with gap detection
/// </summary>
public record SymbolCoverageResponse
{
    /// <summary>
    /// Exchange name
    /// </summary>
    [JsonPropertyName("exchange")]
    public required string Exchange { get; init; }

    /// <summary>
    /// Symbol name
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; init; }

    [JsonPropertyName("data_types")]
    public required IReadOnlyDictionary<string, SymbolDataTypeCoverage> DataTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

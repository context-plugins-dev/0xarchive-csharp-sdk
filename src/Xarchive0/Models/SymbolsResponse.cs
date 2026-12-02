using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Public symbol universe response.
/// </summary>
public record SymbolsResponse
{
    [JsonPropertyName("symbols")]
    public required IReadOnlyList<SymbolEntry> Symbols { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

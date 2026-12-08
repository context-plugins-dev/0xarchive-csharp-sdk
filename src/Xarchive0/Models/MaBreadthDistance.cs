using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Quartiles of price / average - 1 over the eligible perps, to 6 decimals, linear interpolation. Each is null when nothing is eligible, never 0.
/// </summary>
public record MaBreadthDistance
{
    [JsonPropertyName("p25")]
    public required double? P25 { get; init; }

    [JsonPropertyName("median")]
    public required double? Median { get; init; }

    [JsonPropertyName("p75")]
    public required double? P75 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

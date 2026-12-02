using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record AvailableOn
{
    [JsonPropertyName("venue")]
    public required string Venue { get; init; }

    [JsonPropertyName("route")]
    public required string Route { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

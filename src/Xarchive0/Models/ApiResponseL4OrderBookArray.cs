using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record ApiResponseL4OrderBookArray
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<L4OrderBookSnapshot> Data { get; init; }

    /// <summary>
    /// Response metadata
    /// </summary>
    [JsonPropertyName("meta")]
    public required ApiMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

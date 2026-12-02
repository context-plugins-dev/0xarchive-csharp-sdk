using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Position change log legs in timestamp order.
/// </summary>
public record ApiResponsePositionChangeArray
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    [JsonPropertyName("data")]
    public required IReadOnlyList<PositionChange> Data { get; init; }

    /// <summary>
    /// Response metadata of the account positions routes. Every instant is RFC 3339 UTC with milliseconds and comes from the data, never the request time.
    /// </summary>
    [JsonPropertyName("meta")]
    public required PositionsMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

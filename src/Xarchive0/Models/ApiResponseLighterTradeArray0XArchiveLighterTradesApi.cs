using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// API response containing an array of Lighter trades. History responses serve canonical rows only and clamp <c>end</c> to <c>finalized_through</c>; <c>/recent</c> responses serve preliminary rows and report <c>preliminary_row_count</c>.
/// </summary>
public record ApiResponseLighterTradeArray0XArchiveLighterTradesApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public IReadOnlyList<LighterTrade0XArchiveLighterTradesApi>? Data { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public Meta0XArchiveLighterTradesApi? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

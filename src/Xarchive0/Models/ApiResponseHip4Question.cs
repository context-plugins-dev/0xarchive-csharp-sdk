using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// API response containing one HIP-4 question.
/// </summary>
public record ApiResponseHip4Question
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    /// <summary>
    /// HIP-4 question: multi-choice resolver that groups N binary outcomes under one ballot. One named outcome per choice plus a fallback outcome that wins when no named choice resolves.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public Hip4Question? Data { get; init; }

    /// <summary>
    /// Response metadata. Every 2xx JSON response carries <c>meta.request_id</c>; list payloads add <c>count</c>; cursor-paged routes add <c>has_more</c> and, when another page follows, <c>next_cursor</c>; per-symbol routes add <c>symbol</c> and <c>venue</c>. Fields that do not apply to a route are omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public ResponseMeta? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record ApiResponseOrderBook0XArchiveLighterOnRobinhoodChainOrderBookApi
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    /// <summary>
    /// L2 order book snapshot
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public OrderBook? Data { get; init; }

    /// <summary>
    /// Response metadata. Every 2xx JSON response carries <c>meta.request_id</c>; list payloads add <c>count</c>; cursor-paged routes add <c>has_more</c> and, when another page follows, <c>next_cursor</c>; per-symbol routes add <c>symbol</c> and <c>venue</c>. Fields that do not apply to a route are omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public ResponseMeta? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

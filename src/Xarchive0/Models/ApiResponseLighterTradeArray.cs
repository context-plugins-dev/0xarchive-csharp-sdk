using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// API response containing an array of Lighter trades. History responses serve canonical rows only and clamp <c>end</c> to <c>finalized_through</c>; <c>/recent</c> responses serve preliminary rows and report <c>preliminary_row_count</c>.
/// </summary>
public record ApiResponseLighterTradeArray
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public IReadOnlyList<LighterTrade>? Data { get; init; }

    /// <summary>
    /// Response metadata. Every 2xx JSON response carries <c>meta.request_id</c>; list payloads add <c>count</c>; cursor-paged routes add <c>has_more</c> and, when another page follows, <c>next_cursor</c>; per-symbol routes add <c>symbol</c> and <c>venue</c>. Fields that do not apply to a route are omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public ResponseMeta? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ApiResponseLighterTradeArray? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Success.ValueEquals(other.Success)
            && Data.ValueEquals(other.Data)
            && Meta.ValueEquals(other.Meta)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Success);
        hash.AddValue(Data);
        hash.AddValue(Meta);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

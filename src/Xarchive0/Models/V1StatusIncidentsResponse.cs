using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record V1StatusIncidentsResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; } = true;

    /// <summary>
    /// Incidents list response
    /// </summary>
    [JsonPropertyName("data")]
    public required IncidentsResponse Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Response metadata. Every 2xx JSON response carries <c>meta.request_id</c>; list payloads add <c>count</c>; cursor-paged routes add <c>has_more</c> and, when another page follows, <c>next_cursor</c>; per-symbol routes add <c>symbol</c> and <c>venue</c>. Fields that do not apply to a route are omitted.
    /// </summary>
    [JsonPropertyName("meta")]
    public required ResponseMeta0XarchiveSystemApi Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

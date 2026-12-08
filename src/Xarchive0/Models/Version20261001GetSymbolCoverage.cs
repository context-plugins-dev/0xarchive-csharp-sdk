using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// With <c>0xArchive-Version: 2026-10-01</c>: the standard envelope, with the route's own object under <c>data</c>.
/// </summary>
public record Version20261001GetSymbolCoverage
{
    [JsonPropertyName("success")]
    public bool Success { get; } = true;

    /// <summary>
    /// Per-symbol coverage response with gap detection
    /// </summary>
    [JsonPropertyName("data")]
    public required SymbolCoverageResponse Data
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Response metadata. Every 2xx JSON response carries <c>meta.request_id</c>; list payloads add <c>count</c>; cursor-paged routes add <c>has_more</c> and, when another page follows, <c>next_cursor</c>; per-symbol routes add <c>symbol</c> and <c>venue</c>. Fields that do not apply to a route are omitted.
    /// </summary>
    [JsonPropertyName("meta")]
    public required ResponseMeta Meta
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

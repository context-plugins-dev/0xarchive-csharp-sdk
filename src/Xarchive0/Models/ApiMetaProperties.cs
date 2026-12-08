using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Deprecated name of <c>ResponseMeta</c>, kept so existing references resolve.
/// </summary>
public record ApiMetaProperties
{
    /// <summary>
    /// Number of records returned
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    /// <summary>
    /// Cursor for pagination (timestamp). Use this value as the <c>cursor</c> parameter to fetch the next page of results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Unique request ID for support
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_id")]
    public Guid? RequestId { get; init; }

    /// <summary>
    /// Earliest coverage for the requested symbol and data type. Present only when the requested window ends before coverage begins.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("coverage_from")]
    public DateTimeOffset? CoverageFrom { get; init; }

    /// <summary>
    /// Human-readable advisory about the response. Used when the requested window ends before coverage begins for the symbol, and on CVD responses that are one page of several; may carry other advisories in future.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notice")]
    public string? Notice { get; init; }

    /// <summary>
    /// Present on cursor-paged routes: true when another page exists. <c>next_cursor</c> is present exactly when it is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_more")]
    public bool? HasMore { get; init; }

    /// <summary>
    /// Present on per-symbol routes: the symbol the response covers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbol")]
    public string? Symbol { get; init; }

    /// <summary>
    /// Present on per-symbol routes: the venue the response covers, for example <c>hyperliquid</c> or <c>hip3</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public string? Venue { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

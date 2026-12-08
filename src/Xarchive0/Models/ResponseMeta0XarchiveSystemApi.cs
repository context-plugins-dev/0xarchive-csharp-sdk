using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Response metadata. Every 2xx JSON response carries <c>meta.request_id</c>; list payloads add <c>count</c>; cursor-paged routes add <c>has_more</c> and, when another page follows, <c>next_cursor</c>; per-symbol routes add <c>symbol</c> and <c>venue</c>. Fields that do not apply to a route are omitted.
/// </summary>
public record ResponseMeta0XarchiveSystemApi
{
    /// <summary>
    /// Number of records returned
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    /// <summary>
    /// Cursor-paged routes: whether another page follows. <c>next_cursor</c> is present exactly when this is <c>true</c>. A final page can be empty when the previous page was exactly full; <c>has_more</c> is <c>false</c> on it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("has_more")]
    public bool? HasMore { get; init; }

    /// <summary>
    /// Opaque cursor for the next page, present exactly when <c>has_more</c> is <c>true</c>. Pass it back unchanged as <c>cursor</c> with the same filters. Do not parse or construct it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("next_cursor")]
    public string? NextCursor { get; init; }

    /// <summary>
    /// Unique request ID for support
    /// </summary>
    [JsonPropertyName("request_id")]
    public required Guid RequestId { get; init; }

    /// <summary>
    /// Per-symbol routes: the canonical public symbol the response describes (for example <c>BTC</c>, <c>xyz:TSLA</c>, <c>HYPE-USDC</c>, <c>#0</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("symbol")]
    public string? Symbol { get; init; }

    /// <summary>
    /// Per-symbol routes: the venue the response describes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("venue")]
    public VenueResponseMeta? Venue { get; init; }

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
    /// Two-tier datasets (Lighter trades): data at or before this instant is final; later data is preliminary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalized_through")]
    public DateTimeOffset? FinalizedThrough { get; init; }

    /// <summary>
    /// The <c>end</c> the request asked for, echoed when it was clamped to <c>finalized_through</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requested_end")]
    public DateTimeOffset? RequestedEnd { get; init; }

    /// <summary>
    /// The boundary the request's <c>end</c> was clamped to, when clamping occurred.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clamped_to")]
    public DateTimeOffset? ClampedTo { get; init; }

    /// <summary>
    /// Number of preliminary rows in this response, on routes that intentionally serve preliminary data (Lighter <c>/recent</c>, trade intent).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preliminary_row_count")]
    public int? PreliminaryRowCount { get; init; }

    /// <summary>
    /// Trade intent: how far the series is built. A second without a record had no trades up to this instant; after it nothing is known yet.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("built_through")]
    public DateTimeOffset? BuiltThrough { get; init; }

    /// <summary>
    /// Positioning: the 5-minute close the records describe, equal to each record's <c>window_end</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("as_of")]
    public DateTimeOffset? AsOf { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

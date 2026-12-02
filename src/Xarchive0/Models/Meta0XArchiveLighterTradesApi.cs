using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Meta0XArchiveLighterTradesApi
{
    /// <summary>
    /// Number of records returned
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    /// <summary>
    /// Cursor for pagination. Use this value as the <c>cursor</c> parameter to fetch the next page. History endpoint only.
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
    /// Timestamp through which canonical (bucket-reconciled) data is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalized_through")]
    public DateTimeOffset? FinalizedThrough { get; init; }

    /// <summary>
    /// The <c>end</c> the caller requested, echoed when it was clamped. History endpoint only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requested_end")]
    public DateTimeOffset? RequestedEnd { get; init; }

    /// <summary>
    /// Effective end after clamping to <c>finalized_through</c>. History endpoint only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clamped_to")]
    public DateTimeOffset? ClampedTo { get; init; }

    /// <summary>
    /// Number of preliminary (<c>source: "ws"</c>) rows in this response. <c>/recent</c> endpoint only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preliminary_row_count")]
    public int? PreliminaryRowCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

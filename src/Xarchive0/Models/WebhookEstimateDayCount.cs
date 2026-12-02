using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One 24 hour bin of the estimate window.
/// </summary>
public record WebhookEstimateDayCount
{
    /// <summary>
    /// UTC date the bin ends on.
    /// </summary>
    [JsonPropertyName("date")]
    public required DateTimeOffset Date { get; init; }

    /// <summary>
    /// Occurrences that would have been delivered in the bin.
    /// </summary>
    [JsonPropertyName("count")]
    public required long Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

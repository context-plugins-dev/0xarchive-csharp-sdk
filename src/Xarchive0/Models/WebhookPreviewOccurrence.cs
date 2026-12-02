using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One occurrence that would have been delivered, in the shape the delivered payload carries.
/// </summary>
public record WebhookPreviewOccurrence
{
    /// <summary>
    /// The occurrence's own timestamp. A real delivery's <c>observed_at</c> is this plus the time it takes to see the occurrence.
    /// </summary>
    [JsonPropertyName("observed_at_estimate")]
    public required DateTimeOffset ObservedAtEstimate { get; init; }

    /// <summary>
    /// The occurrence body, the same <c>data</c> a delivery would carry.
    /// </summary>
    [JsonPropertyName("data")]
    public required object Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

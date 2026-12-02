using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Which occurrences in the requested window a would-be subscription would have delivered. Nothing is stored and no delivery is sent.
/// </summary>
public record WebhookDryRun
{
    /// <summary>
    /// Event type that was evaluated.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType { get; init; }

    /// <summary>
    /// The window a preview vouches for. It can start later than the one that was asked for when a scan reached its row cap.
    /// </summary>
    [JsonPropertyName("window")]
    public required WebhookPreviewWindow Window { get; init; }

    /// <summary>
    /// Occurrences that matched inside the window, before <c>limit</c> is applied.
    /// </summary>
    [JsonPropertyName("matched")]
    public required int Matched { get; init; }

    /// <summary>
    /// True when fewer occurrences are returned than matched, or when a scan hit its row cap and the window was narrowed.
    /// </summary>
    [JsonPropertyName("truncated")]
    public required bool Truncated { get; init; }

    /// <summary>
    /// Newest first, at most <c>limit</c>.
    /// </summary>
    [JsonPropertyName("occurrences")]
    public required IReadOnlyList<WebhookPreviewOccurrence> Occurrences { get; init; }

    /// <summary>
    /// Advisories about the scan, for example a venue that could not be read. Omitted when there are none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notes")]
    public IReadOnlyList<string>? Notes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

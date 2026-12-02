using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// The window a preview vouches for. It can start later than the one that was asked for when a scan reached its row cap.
/// </summary>
public record WebhookPreviewWindow
{
    /// <summary>
    /// Start of the window the answer covers.
    /// </summary>
    [JsonPropertyName("from")]
    public required DateTimeOffset From { get; init; }

    /// <summary>
    /// End of the window, which is the moment of the request.
    /// </summary>
    [JsonPropertyName("to")]
    public required DateTimeOffset To { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

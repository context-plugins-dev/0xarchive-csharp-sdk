using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// How the estimate was produced, so the numbers can be read for what they are.
/// </summary>
public record WebhookEstimateBasis
{
    /// <summary>
    /// <c>exact</c> counted every occurrence in the window. <c>sampled</c> scaled the counts from a capped scan, and the note says by how much. <c>replayed</c> re-ran a windowed rule over history at your own parameters.
    /// </summary>
    [JsonPropertyName("mode")]
    public required Mode Mode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What qualifies the numbers, when anything does.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

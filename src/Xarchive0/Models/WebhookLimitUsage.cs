using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One cap: what the plan allows, what is in use, and what is left.
/// </summary>
public record WebhookLimitUsage
{
    /// <summary>
    /// In use now.
    /// </summary>
    [JsonPropertyName("used")]
    public required long Used { get; init; }

    /// <summary>
    /// What the plan allows. Zero on a plan without webhook delivery.
    /// </summary>
    [JsonPropertyName("limit")]
    public required long Limit { get; init; }

    /// <summary>
    /// What is left, never below zero. A plan change can leave an account legitimately over a cap.
    /// </summary>
    [JsonPropertyName("remaining")]
    public required long Remaining { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

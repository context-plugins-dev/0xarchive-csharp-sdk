using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// API response for resuming every paused subscription on the account.
/// </summary>
public record ApiResponseWebhookSubscriptionResumeAll
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public IReadOnlyList<WebhookSubscription>? Data { get; init; }

    /// <summary>
    /// How many rules were put back into service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resumed_count")]
    public int? ResumedCount { get; init; }

    /// <summary>
    /// The window the resume closed, across the rules it cleared. Null when nothing was paused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gap")]
    public WebhookResumeGap? Gap { get; init; }

    /// <summary>
    /// Present only when nothing changed, to say why.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("note")]
    public string? Note { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

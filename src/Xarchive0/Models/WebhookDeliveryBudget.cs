using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Today's delivery budget. The budget resets on its own; a paused rule does not.
/// </summary>
public record WebhookDeliveryBudget
{
    /// <summary>
    /// Deliveries today.
    /// </summary>
    [JsonPropertyName("used")]
    public required long Used { get; init; }

    /// <summary>
    /// Deliveries a day the plan allows. Null when the plan has no ceiling.
    /// </summary>
    [JsonPropertyName("limit")]
    public required long? Limit { get; init; }

    /// <summary>
    /// Deliveries left today, never below zero. Null when the plan has no ceiling.
    /// </summary>
    [JsonPropertyName("remaining")]
    public required long? Remaining { get; init; }

    /// <summary>
    /// True when the plan has no daily ceiling.
    /// </summary>
    [JsonPropertyName("unlimited")]
    public required bool Unlimited { get; init; }

    /// <summary>
    /// When the budget resets.
    /// </summary>
    [JsonPropertyName("resets_at")]
    public required DateTimeOffset ResetsAt { get; init; }

    /// <summary>
    /// Present only while something is paused, to say that the reset time is the budget's and not the pause's.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resets_at_note")]
    public string? ResetsAtNote { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

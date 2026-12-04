using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// What this plan allows and what is in use, in one call. Every number is read from the same place the caps are enforced from, so a refusal and this report cannot disagree.
/// </summary>
public record WebhookLimits
{
    /// <summary>
    /// The plan webhook decisions are priced at.
    /// </summary>
    [JsonPropertyName("plan")]
    public required string Plan
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The plan's display name, or null for a plan this build cannot name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("plan_label")]
    public string? PlanLabel { get; init; }

    /// <summary>
    /// Whether the plan has webhook delivery at all. False on Free, where every cap is zero.
    /// </summary>
    [JsonPropertyName("included")]
    public required bool Included { get; init; }

    /// <summary>
    /// Whether the estimate and the dry-run are available. True on every plan, including Free.
    /// </summary>
    [JsonPropertyName("preview_included")]
    public required bool PreviewIncluded { get; init; }

    /// <summary>
    /// One cap: what the plan allows, what is in use, and what is left.
    /// </summary>
    [JsonPropertyName("endpoints")]
    public required WebhookLimitUsage Endpoints
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One cap: what the plan allows, what is in use, and what is left.
    /// </summary>
    [JsonPropertyName("subscriptions")]
    public required WebhookLimitUsage Subscriptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// One cap: what the plan allows, what is in use, and what is left.
    /// </summary>
    [JsonPropertyName("watched_addresses")]
    public required WebhookLimitUsage WatchedAddresses
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Today's delivery budget. The budget resets on its own; a paused rule does not.
    /// </summary>
    [JsonPropertyName("deliveries_per_day")]
    public required WebhookDeliveryBudget DeliveriesPerDay
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Paused rules on the account. Always present, so zero paused needs no special case.
    /// </summary>
    [JsonPropertyName("paused_subscriptions")]
    public required WebhookPausedSubscriptions PausedSubscriptions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why the caps are zero, and what to do about it. Present only on a plan without webhook delivery.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notice")]
    public string? Notice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

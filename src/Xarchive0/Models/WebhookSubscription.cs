using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// A rule: one event type, one configuration, delivered to one endpoint.
/// </summary>
public record WebhookSubscription
{
    /// <summary>
    /// Subscription identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Endpoint that receives this rule's deliveries.
    /// </summary>
    [JsonPropertyName("endpoint_id")]
    public required Guid EndpointId { get; init; }

    /// <summary>
    /// Event type this rule subscribes to.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// What a subscription matches on. Every key is checked against the event type's catalog declaration, so an unknown key, an undeclared parameter or a condition on an undeclared metric is refused rather than ignored. The stored config is the normalised form: venues and addresses lowercased, declared parameters filled in at their defaults, and operators written in their canonical spelling.
    /// </summary>
    [JsonPropertyName("filters")]
    public required WebhookSubscriptionConfig Filters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Your own on and off switch. Resuming a paused rule never changes it.
    /// </summary>
    [JsonPropertyName("enabled")]
    public required bool Enabled { get; init; }

    /// <summary>
    /// When the rule was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// <c>active</c> is serving. <c>auto_paused</c> means delivery was paused for you and nothing is being sent; it stays paused until you resume it.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status0XArchiveWebhooksSubscriptionsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why this rule is paused and what clears it, in plain words. Present only while the rule is paused.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pause_message")]
    public string? PauseMessage { get; init; }

    /// <summary>
    /// Start of the current gap. Null while the rule is serving.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paused_at")]
    public DateTimeOffset? PausedAt { get; init; }

    /// <summary>
    /// Machine readable cause of the current pause, either <c>deliveries_per_day_cap</c> (the account reached its daily delivery limit) or <c>plan_no_webhooks</c> (the plan does not include webhook delivery). Null while the rule is serving. Render <c>pause_message</c> for people.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pause_reason")]
    public string? PauseReason { get; init; }

    /// <summary>
    /// Matches observed but not delivered since the current pause began. A lower bound, not a total: occurrences no active rule asked for are never looked at.
    /// </summary>
    [JsonPropertyName("suppressed_count")]
    public required long SuppressedCount { get; init; }

    /// <summary>
    /// First suppressed match of the current pause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressed_first_at")]
    public DateTimeOffset? SuppressedFirstAt { get; init; }

    /// <summary>
    /// Most recent suppressed match of the current pause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("suppressed_last_at")]
    public DateTimeOffset? SuppressedLastAt { get; init; }

    /// <summary>
    /// Start of the last pause that has already ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_paused_at")]
    public DateTimeOffset? LastPausedAt { get; init; }

    /// <summary>
    /// When that pause ended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_resumed_at")]
    public DateTimeOffset? LastResumedAt { get; init; }

    /// <summary>
    /// Cause of the last pause that has already ended, in the same vocabulary as <c>pause_reason</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_pause_reason")]
    public string? LastPauseReason { get; init; }

    /// <summary>
    /// Matches suppressed during the last pause that has already ended.
    /// </summary>
    [JsonPropertyName("last_suppressed_count")]
    public required long LastSuppressedCount { get; init; }

    /// <summary>
    /// First suppressed match of that pause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_suppressed_first_at")]
    public DateTimeOffset? LastSuppressedFirstAt { get; init; }

    /// <summary>
    /// Most recent suppressed match of that pause.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_suppressed_last_at")]
    public DateTimeOffset? LastSuppressedLastAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

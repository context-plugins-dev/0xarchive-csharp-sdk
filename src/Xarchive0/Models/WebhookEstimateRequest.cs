using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Models;

/// <summary>
/// A would-be subscription to evaluate against history. Same shape as a create, without the endpoint, plus the window.
/// </summary>
public record WebhookEstimateRequest
{
    /// <summary>
    /// Event type to evaluate.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Rule configuration to evaluate. <c>filters</c> is accepted as an alias.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public WebhookSubscriptionConfig? Config { get; init; }

    /// <summary>
    /// Alias of <c>config</c>. Send one or the other.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public WebhookSubscriptionConfig? Filters { get; init; }

    /// <summary>
    /// Days of history to evaluate, ending now. Between 1 and 30; a value outside that range is refused with a 400. Some event types evaluate a shorter window (for example 7 days for <c>account.fill</c>); the response's <c>days</c> and <c>basis.note</c> then say so.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookback_days")]
    [Minimum(1)]
    [Maximum(30)]
    public long? LookbackDays { get; init; } = 7L;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

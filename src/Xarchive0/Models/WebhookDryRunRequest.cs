using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Models;

/// <summary>
/// A would-be subscription to evaluate against recent history. Same shape as a create, without the endpoint, plus the window.
/// </summary>
public record WebhookDryRunRequest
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
    /// Seconds of history to scan, ending now. Between 60 and 86400 (24 hours); a value outside that range is refused with a 400.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookback_s")]
    [Minimum(60)]
    [Maximum(86400)]
    public long? LookbackS { get; init; } = 3600L;

    /// <summary>
    /// Occurrences to return, newest first. Between 1 and 200; a value outside that range is refused with a 400.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("limit")]
    [Minimum(1)]
    [Maximum(200)]
    public long? Limit { get; init; } = 100L;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// A new rule. The configuration is validated against the event type's catalog declaration before anything is stored. Send the configuration as <c>filters</c> or under its alias <c>config</c> (not both). Any other top-level key is refused with a 400 that names it.
/// </summary>
public record WebhookSubscriptionCreateRequest
{
    /// <summary>
    /// Endpoint that will receive this rule's deliveries.
    /// </summary>
    [JsonPropertyName("endpoint_id")]
    public required Guid EndpointId { get; init; }

    /// <summary>
    /// Event type to subscribe to, from the catalog.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Rule configuration. Omit it for an empty configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filters")]
    public WebhookSubscriptionConfig? Filters { get; init; }

    /// <summary>
    /// Alias of <c>filters</c>. Send one or the other.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public WebhookSubscriptionConfig? Config { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

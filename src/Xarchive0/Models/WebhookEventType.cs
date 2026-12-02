using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One entry in the served webhook event catalog. Subscriptions are validated against this declaration, so it is the authority on the filters, parameters and metrics an event type accepts.
/// </summary>
public record WebhookEventType
{
    /// <summary>
    /// Event type identifier. Send this as <c>event_type</c> when creating a subscription.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// Version of the delivered payload shape for this event type.
    /// </summary>
    [JsonPropertyName("schema_version")]
    public required int SchemaVersion { get; init; }

    /// <summary>
    /// True when the type accepts subscriptions. A type that is published but not yet live is refused at create time.
    /// </summary>
    [JsonPropertyName("live")]
    public required bool Live { get; init; }

    /// <summary>
    /// Who the event is about. <c>public</c> is market wide, <c>user</c> is your own account and platform activity, and <c>addresses</c> reports only on wallets on your watched list.
    /// </summary>
    [JsonPropertyName("scope")]
    public required Scope Scope { get; init; }

    /// <summary>
    /// Venues the type covers. Empty when the type is not venue scoped.
    /// </summary>
    [JsonPropertyName("venues")]
    public required IReadOnlyList<string> Venues { get; init; }

    /// <summary>
    /// Filter keys the subscription config accepts for this type. A key that is not listed here is refused rather than ignored.
    /// </summary>
    [JsonPropertyName("filters")]
    public required IReadOnlyList<string> Filters { get; init; }

    /// <summary>
    /// Tunable parameters, keyed by parameter name.
    /// </summary>
    [JsonPropertyName("params")]
    public required IReadOnlyDictionary<string, WebhookEventTypeParam> Params { get; init; }

    /// <summary>
    /// Metrics carried by the event, keyed by metric name. A condition may only reference a metric declared here.
    /// </summary>
    [JsonPropertyName("metrics")]
    public required IReadOnlyDictionary<string, WebhookEventTypeMetric> Metrics { get; init; }

    /// <summary>
    /// The smallest occurrence this type reports at all, below which nothing is detected. Null when the type has no floor.
    /// </summary>
    [JsonPropertyName("cost_floor")]
    public required CostFloor? CostFloor { get; init; }

    /// <summary>
    /// Rough delivery latency for the type, measured from the occurrence to the first delivery attempt.
    /// </summary>
    [JsonPropertyName("latency_class")]
    public required LatencyClass LatencyClass { get; init; }

    /// <summary>
    /// What the event reports and what one occurrence means.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>
    /// A worked example of a config for this type.
    /// </summary>
    [JsonPropertyName("filters_example")]
    public required object FiltersExample { get; init; }

    /// <summary>
    /// Operator vocabulary, grouped: <c>number</c> (metric types <c>number</c> and <c>integer</c>), <c>text</c> (<c>string</c> and <c>enum</c>), <c>boolean</c>, <c>timestamp</c>, and <c>any</c>, which applies to every metric. A condition on a metric may use the operators of its group or of <c>any</c>.
    /// </summary>
    [JsonPropertyName("operators")]
    public required IReadOnlyDictionary<string, object> Operators { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

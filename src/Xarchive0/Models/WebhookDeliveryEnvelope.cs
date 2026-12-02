using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Body of a webhook delivery to a <c>json</c> endpoint. The same <c>id</c> is sent on every retry and redelivery of the event; use it (or the <c>0xa-event-id</c> header) to deduplicate. Delivery is at least once.
/// </summary>
public record WebhookDeliveryEnvelope
{
    /// <summary>
    /// Event identifier, stable across retries and redeliveries. Equals the <c>0xa-event-id</c> header.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Event type from the catalog. Equals the <c>0xa-event-type</c> header.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// Version of the <c>data</c> shape for this event type.
    /// </summary>
    [JsonPropertyName("schema_version")]
    public required int SchemaVersion { get; init; }

    /// <summary>
    /// When the event was detected.
    /// </summary>
    [JsonPropertyName("observed_at")]
    public required DateTimeOffset ObservedAt { get; init; }

    /// <summary>
    /// How long after the underlying occurrence the event was detected, in milliseconds. Null when the occurrence carries no timestamp; absent on test, export and some operational events.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("late_ms")]
    public long? LateMs { get; init; }

    /// <summary>
    /// True when <c>late_ms</c> exceeds ten minutes. Absent where <c>late_ms</c> is absent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("late")]
    public bool? Late { get; init; }

    /// <summary>
    /// Event payload. Its fields are the metrics the catalog declares for the event type.
    /// </summary>
    [JsonPropertyName("data")]
    public required object Data { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

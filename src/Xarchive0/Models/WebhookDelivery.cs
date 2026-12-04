using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One delivery attempt record for one event to one endpoint. An event and an endpoint share a single row for their whole life, so a repeat delivery rewrites this record rather than adding another.
/// </summary>
public record WebhookDelivery
{
    /// <summary>
    /// Delivery identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Event identifier, stable across retries and repeat deliveries. Deduplicate on this in your receiver.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required Guid EventId { get; init; }

    /// <summary>
    /// Event type delivered.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>pending</c> is queued or waiting to retry, <c>delivered</c> landed, <c>failed</c> is the last attempt's result, and <c>exhausted</c> means the retry window closed without success.
    /// </summary>
    [JsonPropertyName("state")]
    public required State State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Attempts made so far.
    /// </summary>
    [JsonPropertyName("attempts")]
    public required int Attempts { get; init; }

    /// <summary>
    /// HTTP status your receiver returned on the last attempt.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_status_code")]
    public int? LastStatusCode { get; init; }

    /// <summary>
    /// Why the last attempt failed. Null when it succeeded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_error")]
    public string? LastError { get; init; }

    /// <summary>
    /// How long the last attempt took, in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("last_latency_ms")]
    public int? LastLatencyMs { get; init; }

    /// <summary>
    /// When the next attempt is due.
    /// </summary>
    [JsonPropertyName("next_attempt_at")]
    public required DateTimeOffset NextAttemptAt { get; init; }

    /// <summary>
    /// When the delivery landed. Null until it does.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("delivered_at")]
    public DateTimeOffset? DeliveredAt { get; init; }

    /// <summary>
    /// When the delivery was queued. A repeat delivery resets this to the moment it was requested.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>
    /// The event body as sent, including its <c>id</c>, <c>type</c>, <c>schema_version</c>, <c>observed_at</c> and <c>data</c>.
    /// </summary>
    [JsonPropertyName("payload")]
    public required IReadOnlyDictionary<string, JsonElement> Payload
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WebhookDelivery? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && EventId.ValueEquals(other.EventId)
            && EventType.ValueEquals(other.EventType)
            && State.ValueEquals(other.State)
            && Attempts.ValueEquals(other.Attempts)
            && LastStatusCode.ValueEquals(other.LastStatusCode)
            && LastError.ValueEquals(other.LastError)
            && LastLatencyMs.ValueEquals(other.LastLatencyMs)
            && NextAttemptAt.ValueEquals(other.NextAttemptAt)
            && DeliveredAt.ValueEquals(other.DeliveredAt)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Payload.ValueEquals(other.Payload)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(EventId);
        hash.AddValue(EventType);
        hash.AddValue(State);
        hash.AddValue(Attempts);
        hash.AddValue(LastStatusCode);
        hash.AddValue(LastError);
        hash.AddValue(LastLatencyMs);
        hash.AddValue(NextAttemptAt);
        hash.AddValue(DeliveredAt);
        hash.AddValue(CreatedAt);
        hash.AddValue(Payload);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

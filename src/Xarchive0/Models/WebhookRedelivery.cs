using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// A past delivery queued for another attempt. The identifiers are unchanged, because the delivery is re-queued in place.
/// </summary>
public record WebhookRedelivery
{
    /// <summary>
    /// Delivery identifier, the same one that was asked for.
    /// </summary>
    [JsonPropertyName("delivery_id")]
    public required Guid DeliveryId { get; init; }

    /// <summary>
    /// Event identifier, unchanged, so a receiver that already processed this event can deduplicate on it.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required Guid EventId { get; init; }

    /// <summary>
    /// Event type being delivered again.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Always <c>pending</c> immediately after a repeat delivery is queued.
    /// </summary>
    [JsonPropertyName("state")]
    public string State { get; } = "pending";

    /// <summary>
    /// Attempt counter, restarted from zero.
    /// </summary>
    [JsonPropertyName("attempts")]
    public required int Attempts { get; init; }

    /// <summary>
    /// When the attempt is due, which is immediately.
    /// </summary>
    [JsonPropertyName("next_attempt_at")]
    public required DateTimeOffset NextAttemptAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

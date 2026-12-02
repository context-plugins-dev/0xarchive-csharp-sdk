using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// A delivery that has just been queued.
/// </summary>
public record WebhookDeliveryQueued
{
    /// <summary>
    /// Delivery identifier. Read it back from the endpoint's delivery log.
    /// </summary>
    [JsonPropertyName("delivery_id")]
    public required Guid DeliveryId { get; init; }

    /// <summary>
    /// Event identifier carried in the delivered payload.
    /// </summary>
    [JsonPropertyName("event_id")]
    public required Guid EventId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation;
using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// A delivery destination. The signing secret is not part of this shape: it is returned once when the endpoint is created and again when it is rotated, and never on a list.
/// </summary>
public record WebhookEndpoint
{
    /// <summary>
    /// Endpoint identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// HTTPS destination that receives deliveries.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Your own label for the endpoint.
    /// </summary>
    [JsonPropertyName("description")]
    public required string Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// How deliveries are rendered. <c>json</c>: the signed JSON envelope (<c>WebhookDeliveryEnvelope</c>). <c>discord</c> and <c>slack</c>: a chat message in that service's webhook format, still signed. <c>telegram</c>: a message posted to a connected Telegram chat; Telegram endpoints are created by connecting a chat, not by URL, and their deliveries carry no signature.
    /// </summary>
    [JsonPropertyName("format")]
    public required Format0XArchiveWebhooksEndpointsApi Format
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>active</c> is serving. <c>auto_disabled</c> means a long run of failed deliveries switched it off; bring it back with the enable route, which also resets the failure count. <c>disabled</c> is reserved.
    /// </summary>
    [JsonPropertyName("status")]
    public required Status0XArchiveWebhooksEndpointsApi Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Failed attempts since the last success. Resets to zero on a delivery that lands.
    /// </summary>
    [JsonPropertyName("consecutive_failures")]
    public required int ConsecutiveFailures { get; init; }

    /// <summary>
    /// When the endpoint was created.
    /// </summary>
    [JsonPropertyName("created_at")]
    public required DateTimeOffset CreatedAt { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

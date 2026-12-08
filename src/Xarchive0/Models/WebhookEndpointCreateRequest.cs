using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation;
using Xarchive0.Core.Validation.Attributes;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// A new delivery destination.
/// </summary>
public record WebhookEndpointCreateRequest
{
    /// <summary>
    /// HTTPS destination that will receive deliveries. Destinations that resolve to a private or internal address are refused.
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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; } = "";

    /// <summary>
    /// Delivery format. Omit it to detect from the URL: a Discord webhook URL becomes <c>discord</c>, a Slack incoming-webhook URL becomes <c>slack</c>, anything else <c>json</c>. Case-insensitive. Telegram endpoints are created by connecting a chat, not here.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("format")]
    public Format0XarchiveWebhooksEndpointsApi? Format { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

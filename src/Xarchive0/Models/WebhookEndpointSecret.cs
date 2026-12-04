using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// A freshly rotated signing secret.
/// </summary>
public record WebhookEndpointSecret
{
    /// <summary>
    /// The new signing secret. The previous one keeps verifying for 24 hours so a receiver can roll over without dropping deliveries.
    /// </summary>
    [JsonPropertyName("secret")]
    public required string Secret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

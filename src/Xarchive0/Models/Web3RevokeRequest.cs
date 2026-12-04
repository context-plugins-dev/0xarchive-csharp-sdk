using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Web3RevokeRequest
{
    /// <summary>
    /// The SIWE message from the challenge endpoint
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hex-encoded signature from personal_sign (0x-prefixed)
    /// </summary>
    [JsonPropertyName("signature")]
    public required string Signature
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// UUID of the key to revoke
    /// </summary>
    [JsonPropertyName("key_id")]
    public required Guid KeyId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

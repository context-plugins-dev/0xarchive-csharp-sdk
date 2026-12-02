using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Web3KeysRequest
{
    /// <summary>
    /// The SIWE message from the challenge endpoint
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>
    /// Hex-encoded signature from personal_sign (0x-prefixed)
    /// </summary>
    [JsonPropertyName("signature")]
    public required string Signature { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

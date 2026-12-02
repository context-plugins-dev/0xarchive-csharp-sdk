using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Web3ChallengeRequest
{
    /// <summary>
    /// Ethereum wallet address
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record Web3UserInfo
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Account email associated with the wallet user.
    /// </summary>
    [JsonPropertyName("email")]
    public required string Email
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Current subscription tier.
    /// </summary>
    [JsonPropertyName("tier")]
    public required string Tier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Authenticated wallet address.
    /// </summary>
    [JsonPropertyName("wallet_address")]
    public required string WalletAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

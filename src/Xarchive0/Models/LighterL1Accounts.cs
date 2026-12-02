using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Lighter mainnet accounts owned by one L1 address.
/// </summary>
public record LighterL1Accounts
{
    /// <summary>
    /// L1 address, lowercase.
    /// </summary>
    [JsonPropertyName("l1_address")]
    public required string L1Address { get; init; }

    /// <summary>
    /// Number of accounts the address owns (across all pages).
    /// </summary>
    [JsonPropertyName("total_accounts")]
    public required long TotalAccounts { get; init; }

    [JsonPropertyName("accounts")]
    public required IReadOnlyList<LighterL1Account> Accounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

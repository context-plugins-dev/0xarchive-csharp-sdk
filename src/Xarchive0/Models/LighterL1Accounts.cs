using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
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
    public required string L1Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of accounts the address owns (across all pages).
    /// </summary>
    [JsonPropertyName("total_accounts")]
    public required long TotalAccounts { get; init; }

    [JsonPropertyName("accounts")]
    public required IReadOnlyList<LighterL1Account> Accounts
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LighterL1Accounts? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return L1Address.ValueEquals(other.L1Address)
            && TotalAccounts.ValueEquals(other.TotalAccounts)
            && Accounts.ValueEquals(other.Accounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(L1Address);
        hash.AddValue(TotalAccounts);
        hash.AddValue(Accounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

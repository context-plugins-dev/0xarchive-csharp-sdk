using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Positions of one wallet or account at one instant.
/// </summary>
public record WalletPositions
{
    [JsonPropertyName("positions")]
    public required IReadOnlyList<Position> Positions
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Account summary on the first page of a snapshot read. Hyperliquid core: the wallet's summary when the snapshot holds one. HIP-3: when the request is scoped to one dex. Lighter: position aggregates when no <c>symbol</c> filter is set. Null otherwise, on later pages, and on as-of reconstructions.
    /// </summary>
    [JsonPropertyName("account")]
    public required AccountSummary Account
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Present only when <c>positions</c> is empty: <c>flat</c> (activity is recorded but no position is open), <c>never_seen</c> (no recorded activity in the covered history, with <c>meta.notice</c> and <c>meta.coverage_from</c>), or <c>outside_coverage</c> (the requested instant is before coverage).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_seen")]
    public AccountSeen? AccountSeen { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WalletPositions? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Positions.ValueEquals(other.Positions)
            && Account.ValueEquals(other.Account)
            && AccountSeen.ValueEquals(other.AccountSeen)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Positions);
        hash.AddValue(Account);
        hash.AddValue(AccountSeen);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

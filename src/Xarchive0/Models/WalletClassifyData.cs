using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Extensions;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Bulk wallet classification response body.
/// </summary>
public record WalletClassifyData
{
    [JsonPropertyName("wallets")]
    public required IReadOnlyList<ClassifiedWallet> Wallets
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total wallets matching the filters.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// Daily snapshot date.
    /// </summary>
    [JsonPropertyName("date")]
    public required string Date
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(WalletClassifyData? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Wallets.ValueEquals(other.Wallets)
            && Total.ValueEquals(other.Total)
            && Date.ValueEquals(other.Date)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Wallets);
        hash.AddValue(Total);
        hash.AddValue(Date);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}

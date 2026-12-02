using System.Collections.Generic;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Bulk wallet classification response body.
/// </summary>
public record WalletClassifyData
{
    [JsonPropertyName("wallets")]
    public required IReadOnlyList<ClassifiedWallet> Wallets { get; init; }

    /// <summary>
    /// Total wallets matching the filters.
    /// </summary>
    [JsonPropertyName("total")]
    public required long Total { get; init; }

    /// <summary>
    /// Daily snapshot date.
    /// </summary>
    [JsonPropertyName("date")]
    public required string Date { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

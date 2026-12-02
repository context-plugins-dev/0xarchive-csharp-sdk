using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Wallet plus its precomputed behavior metrics.
/// </summary>
public record ClassifiedWallet
{
    /// <summary>
    /// Wallet address.
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>
    /// Precomputed wallet behavior metrics.
    /// </summary>
    [JsonPropertyName("metrics")]
    public required WalletClassifyMetrics Metrics { get; init; }

    /// <summary>
    /// Metric lookback period.
    /// </summary>
    [JsonPropertyName("period")]
    public required string Period { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

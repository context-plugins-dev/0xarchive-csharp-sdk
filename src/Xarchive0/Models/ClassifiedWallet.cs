using System;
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
    public required string Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Precomputed wallet behavior metrics.
    /// </summary>
    [JsonPropertyName("metrics")]
    public required WalletClassifyMetrics Metrics
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Metric lookback period.
    /// </summary>
    [JsonPropertyName("period")]
    public required string Period
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

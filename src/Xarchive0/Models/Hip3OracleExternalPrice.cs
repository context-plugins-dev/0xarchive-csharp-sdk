using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Latest deployer-pushed external and mark price for a HIP-3 market.
/// </summary>
public record Hip3OracleExternalPrice
{
    /// <summary>
    /// HIP-3 symbol.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Externally derived reference price when available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("external_price")]
    public double? ExternalPrice { get; init; }

    /// <summary>
    /// On-chain mark input.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mark_price")]
    public double? MarkPrice { get; init; }

    /// <summary>
    /// Source block number.
    /// </summary>
    [JsonPropertyName("block_number")]
    public required long BlockNumber { get; init; }

    /// <summary>
    /// Source timestamp in Unix milliseconds.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required long Timestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

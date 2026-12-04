using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Instantaneous HIP-3 discovery bounds derived from the current reference price and max leverage.
/// </summary>
public record Hip3OracleDiscoveryBounds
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
    /// External price when available, otherwise mark price.
    /// </summary>
    [JsonPropertyName("reference_price")]
    public required double ReferencePrice { get; init; }

    /// <summary>
    /// Price source used for the bounds.
    /// </summary>
    [JsonPropertyName("reference_source")]
    public required ReferenceSource ReferenceSource
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Market max leverage used for the bound fraction.
    /// </summary>
    [JsonPropertyName("max_leverage")]
    public required int MaxLeverage { get; init; }

    /// <summary>
    /// Fraction applied on each side of reference_price.
    /// </summary>
    [JsonPropertyName("bound_fraction")]
    public required double BoundFraction { get; init; }

    /// <summary>
    /// Instantaneous lower discovery bound.
    /// </summary>
    [JsonPropertyName("lower_bound")]
    public required double LowerBound { get; init; }

    /// <summary>
    /// Instantaneous upper discovery bound.
    /// </summary>
    [JsonPropertyName("upper_bound")]
    public required double UpperBound { get; init; }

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

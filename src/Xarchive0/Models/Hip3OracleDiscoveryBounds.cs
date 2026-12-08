using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.AnyOf;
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
    /// Source time of the reading. By default an integer, Unix milliseconds. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and the integer moves to <c>timestamp_ms</c>.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required Timestamp Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// With <c>0xArchive-Version: 2026-10-01</c> only: <c>timestamp</c> as Unix milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp_ms")]
    public long? TimestampMs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

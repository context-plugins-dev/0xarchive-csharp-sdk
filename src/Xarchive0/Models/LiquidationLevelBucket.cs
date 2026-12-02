using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// One price bucket of projected forced-liquidation exposure.
/// </summary>
public record LiquidationLevelBucket
{
    /// <summary>
    /// Bucket center price.
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// USD notional of long positions projected to liquidate in this bucket.
    /// </summary>
    [JsonPropertyName("long_notional")]
    public required double LongNotional { get; init; }

    /// <summary>
    /// USD notional of short positions projected to liquidate in this bucket.
    /// </summary>
    [JsonPropertyName("short_notional")]
    public required double ShortNotional { get; init; }

    /// <summary>
    /// Number of long positions in this bucket.
    /// </summary>
    [JsonPropertyName("long_count")]
    public required int LongCount { get; init; }

    /// <summary>
    /// Number of short positions in this bucket.
    /// </summary>
    [JsonPropertyName("short_count")]
    public required int ShortCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

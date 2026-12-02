using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Models;

/// <summary>
/// Auditable counts behind an aggregate Hyperliquid core perpetual or HIP-3 breadth snapshot.
/// </summary>
public record BreadthCounts0XArchiveHyperliquidBreadthApi
{
    /// <summary>
    /// Cumulative candidate instruments considered at this calculation cutoff. This is not a fixed inventory, and candidate counts are not guaranteed to be monotonic across historical snapshots.
    /// </summary>
    [JsonPropertyName("candidates")]
    [Minimum(0)]
    public required int Candidates { get; init; }

    /// <summary>
    /// Eligible instruments included in the headline percentage.
    /// </summary>
    [JsonPropertyName("eligible")]
    [Minimum(0)]
    public required int Eligible { get; init; }

    /// <summary>
    /// Eligible instruments trading above their current UTC-session VWAP.
    /// </summary>
    [JsonPropertyName("above")]
    [Minimum(0)]
    public required int Above { get; init; }

    /// <summary>
    /// Eligible instruments at their current UTC-session VWAP.
    /// </summary>
    [JsonPropertyName("at")]
    [Minimum(0)]
    public required int At { get; init; }

    /// <summary>
    /// Eligible instruments trading below their current UTC-session VWAP.
    /// </summary>
    [JsonPropertyName("below")]
    [Minimum(0)]
    public required int Below { get; init; }

    /// <summary>
    /// Candidates excluded because the current UTC session has no qualifying volume.
    /// </summary>
    [JsonPropertyName("excluded_no_session_volume")]
    [Minimum(0)]
    public required int ExcludedNoSessionVolume { get; init; }

    /// <summary>
    /// Candidates with session volume excluded because their most recent completed 1-minute candle close was older than the 5-minute freshness threshold at the calculation cutoff. Candidates without session volume are counted only in excluded_no_session_volume.
    /// </summary>
    [JsonPropertyName("excluded_stale_price")]
    [Minimum(0)]
    public required int ExcludedStalePrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

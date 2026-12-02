using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Core.Validation.Attributes;

namespace Xarchive0.Models;

/// <summary>
/// Auditable counts behind an aggregate HIP-3 breadth snapshot.
/// </summary>
public record BreadthCounts
{
    /// <summary>
    /// Candidate instruments considered for the snapshot.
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
    /// Candidates excluded because their price was stale.
    /// </summary>
    [JsonPropertyName("excluded_stale_price")]
    [Minimum(0)]
    public required int ExcludedStalePrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

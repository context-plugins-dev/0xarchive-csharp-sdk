using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Cumulative funding in USD (decimal strings). Null when not reported, including every Lighter row and as-of reconstructions.
/// </summary>
public record PositionCumulativeFunding
{
    /// <summary>
    /// Funding paid or received over the account lifetime for this coin.
    /// </summary>
    [JsonPropertyName("all_time")]
    public required string? AllTime { get; init; }

    /// <summary>
    /// Funding since the current position opened.
    /// </summary>
    [JsonPropertyName("since_open")]
    public required string? SinceOpen { get; init; }

    /// <summary>
    /// Funding since the last change in position size.
    /// </summary>
    [JsonPropertyName("since_change")]
    public required string? SinceChange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

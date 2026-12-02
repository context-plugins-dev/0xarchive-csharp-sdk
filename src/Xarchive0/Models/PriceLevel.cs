using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Single price level in the order book
/// </summary>
public record PriceLevel
{
    /// <summary>
    /// Price
    /// </summary>
    [JsonPropertyName("px")]
    public required string Px { get; init; }

    /// <summary>
    /// Total size at this price level
    /// </summary>
    [JsonPropertyName("sz")]
    public required string Sz { get; init; }

    /// <summary>
    /// Number of orders at this level
    /// </summary>
    [JsonPropertyName("n")]
    public required int N { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

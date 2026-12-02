using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record ApiResponseL4OrderBook
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// Current or reconstructed Hyperliquid-family L4 orderbook snapshot.
    /// </summary>
    [JsonPropertyName("data")]
    public required L4OrderBookSnapshot Data { get; init; }

    /// <summary>
    /// Response metadata
    /// </summary>
    [JsonPropertyName("meta")]
    public required ApiMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

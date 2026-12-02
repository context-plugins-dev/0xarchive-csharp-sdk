using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

public record ApiResponseL3OrderBook
{
    [JsonPropertyName("success")]
    public required bool Success { get; init; }

    /// <summary>
    /// Current or historical Lighter L3 orderbook snapshot.
    /// </summary>
    [JsonPropertyName("data")]
    public required L3OrderBookSnapshot Data { get; init; }

    /// <summary>
    /// Response metadata
    /// </summary>
    [JsonPropertyName("meta")]
    public required ApiMeta Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

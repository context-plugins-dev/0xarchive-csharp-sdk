using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// API response wrapping a single HIP-4 per-side open-interest record
/// </summary>
public record ApiResponseHip4OpenInterest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("success")]
    public bool? Success { get; init; }

    /// <summary>
    /// HIP-4 per-side open-interest record. Mirrors the HIP-3 OI shape and adds <c>outcome_id</c> and <c>side</c>. <c>oracle_price</c> is omitted for HIP-4 (outcomes have no oracle feed). Note: <c>mark_price</c> is an implied probability in [0,1], not a USD price; same field name as perps because Hyperliquid upstream uses <c>markPx</c> for both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public Hip4OpenInterestRecord? Data { get; init; }

    /// <summary>
    /// Response metadata
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("meta")]
    public ApiMeta? Meta { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

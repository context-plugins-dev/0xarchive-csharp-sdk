using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// The counts a moving-average breadth reading is made from. <c>above + at + below = eligible</c>; <c>eligible + excluded_stale_price + excluded_short_history = candidates</c>.
/// </summary>
public record MaBreadthCounts
{
    /// <summary>
    /// Every perp the venue has listed, from its first one-minute candle on, delisted perps included.
    /// </summary>
    [JsonPropertyName("candidates")]
    public required int Candidates { get; init; }

    /// <summary>
    /// Candidates with a recent price and n days of history: the denominator of <c>value_pct</c>.
    /// </summary>
    [JsonPropertyName("eligible")]
    public required int Eligible { get; init; }

    /// <summary>
    /// Eligible perps whose price is above their n-day moving average.
    /// </summary>
    [JsonPropertyName("above")]
    public required int Above { get; init; }

    /// <summary>
    /// Eligible perps whose price equals their n-day moving average.
    /// </summary>
    [JsonPropertyName("at")]
    public required int At { get; init; }

    /// <summary>
    /// Eligible perps whose price is below their n-day moving average.
    /// </summary>
    [JsonPropertyName("below")]
    public required int Below { get; init; }

    /// <summary>
    /// Candidates with no one-minute close in the 24 hours before the reading. A delisted perp is counted here from 24 hours after its last trade.
    /// </summary>
    [JsonPropertyName("excluded_stale_price")]
    public required int ExcludedStalePrice { get; init; }

    /// <summary>
    /// Candidates younger than n UTC days before the reading's day.
    /// </summary>
    [JsonPropertyName("excluded_short_history")]
    public required int ExcludedShortHistory { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// HIP-4 per-side open-interest record. Mirrors the HIP-3 OI shape and adds <c>outcome_id</c> and <c>side</c>. <c>oracle_price</c> is omitted for HIP-4 (outcomes have no oracle feed). Note: <c>mark_price</c> is an implied probability in [0,1], not a USD price; same field name as perps because Hyperliquid upstream uses <c>markPx</c> for both.
/// </summary>
public record Hip4OpenInterestRecord
{
    /// <summary>
    /// <c>#</c>-prefixed per-side coin identifier
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Same value as <c>coin</c>. Provided for consistency with other venues.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Numeric outcome identifier
    /// </summary>
    [JsonPropertyName("outcome_id")]
    public required long OutcomeId { get; init; }

    /// <summary>
    /// Side index: 0 = Yes, 1 = No
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XArchiveHip4OutcomesInstrumentsApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Snapshot timestamp (UTC)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Open interest in contracts (notional currency: USDH)
    /// </summary>
    [JsonPropertyName("open_interest")]
    public required string OpenInterest
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Implied probability in [0,1], NOT a USD price. Same field name as perps because Hyperliquid upstream uses <c>markPx</c> for both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mark_price")]
    public string? MarkPrice { get; init; }

    /// <summary>
    /// Mid price (probability in [0,1])
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mid_price")]
    public string? MidPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

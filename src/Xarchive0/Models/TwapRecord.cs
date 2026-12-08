using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One TWAP order status event.
/// </summary>
public record TwapRecord
{
    /// <summary>
    /// When the status event happened (RFC 3339, UTC).
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Time of the block that carried the event (RFC 3339, UTC).
    /// </summary>
    [JsonPropertyName("block_time")]
    public required DateTimeOffset BlockTime { get; init; }

    /// <summary>
    /// Hyperliquid block number.
    /// </summary>
    [JsonPropertyName("block_number")]
    public required long BlockNumber { get; init; }

    /// <summary>
    /// TWAP order ID. Every event of one TWAP carries the same ID.
    /// </summary>
    [JsonPropertyName("twap_id")]
    public required long TwapId { get; init; }

    /// <summary>
    /// <c>activated</c>, <c>waitingForTrigger</c>, <c>finished</c>, <c>terminated</c>, <c>stopped</c>, or <c>error</c>.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Market symbol.
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Wallet that placed the TWAP, lowercase.
    /// </summary>
    [JsonPropertyName("user_address")]
    public required string UserAddress
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// <c>B</c> (buy) or <c>A</c> (sell).
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XarchiveHip3BuilderPerpsOrdersApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Total TWAP size, in base units.
    /// </summary>
    [JsonPropertyName("size")]
    public required double Size { get; init; }

    /// <summary>
    /// Size filled so far, in base units.
    /// </summary>
    [JsonPropertyName("executed_size")]
    public required double ExecutedSize { get; init; }

    /// <summary>
    /// Notional filled so far, in quote units.
    /// </summary>
    [JsonPropertyName("executed_notional")]
    public required double ExecutedNotional { get; init; }

    /// <summary>
    /// TWAP duration in minutes.
    /// </summary>
    [JsonPropertyName("minutes")]
    public required int Minutes { get; init; }

    /// <summary>
    /// True for a reduce-only TWAP.
    /// </summary>
    [JsonPropertyName("reduce_only")]
    public required bool ReduceOnly { get; init; }

    /// <summary>
    /// True when slice timing is randomized.
    /// </summary>
    [JsonPropertyName("randomize")]
    public required bool Randomize { get; init; }

    /// <summary>
    /// When the TWAP started (RFC 3339, UTC).
    /// </summary>
    [JsonPropertyName("started_at")]
    public required DateTimeOffset StartedAt { get; init; }

    /// <summary>
    /// Activation trigger price. Omitted for a TWAP without a trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger_px")]
    public double? TriggerPx { get; init; }

    /// <summary>
    /// True when the TWAP activates at or above <c>trigger_px</c>. Omitted for a TWAP without a trigger.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger_above")]
    public bool? TriggerAbove { get; init; }

    /// <summary>
    /// Price bound that ends the TWAP: the highest price for a buy, the lowest for a sell. Omitted when not set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stop_px")]
    public double? StopPx { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

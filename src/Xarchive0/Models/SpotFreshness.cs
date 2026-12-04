using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Freshness state for a Hyperliquid Spot pair.
/// </summary>
public record SpotFreshness
{
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("exchange")]
    public required string Exchange
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("measured_at")]
    public required DateTimeOffset MeasuredAt { get; init; }

    /// <summary>
    /// Freshness state for one Hyperliquid Spot data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orderbook")]
    public SpotFreshnessBucket? Orderbook { get; init; }

    /// <summary>
    /// Freshness state for one Hyperliquid Spot data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trades")]
    public SpotFreshnessBucket? Trades { get; init; }

    /// <summary>
    /// Freshness state for one Hyperliquid Spot data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("l4_checkpoints")]
    public SpotFreshnessBucket? L4Checkpoints { get; init; }

    /// <summary>
    /// Freshness state for one Hyperliquid Spot data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("l4_diffs")]
    public SpotFreshnessBucket? L4Diffs { get; init; }

    /// <summary>
    /// Freshness state for one Hyperliquid Spot data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("orders")]
    public SpotFreshnessBucket? Orders { get; init; }

    /// <summary>
    /// Freshness state for one Hyperliquid Spot data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twap")]
    public SpotFreshnessBucket? Twap { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

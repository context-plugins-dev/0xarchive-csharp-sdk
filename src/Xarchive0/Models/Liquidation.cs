using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Liquidation event
/// </summary>
public record Liquidation
{
    /// <summary>
    /// Trading pair symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trading pair symbol (deprecated, use symbol instead)
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Liquidation timestamp (UTC)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Address of the user who was liquidated
    /// </summary>
    [JsonPropertyName("liquidated_user")]
    public required string LiquidatedUser
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Address of the liquidator (counterparty)
    /// </summary>
    [JsonPropertyName("liquidator_user")]
    public required string LiquidatorUser
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Price at which the liquidation was executed
    /// </summary>
    [JsonPropertyName("price")]
    public required string Price
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Size of the liquidated position
    /// </summary>
    [JsonPropertyName("size")]
    public required string Size
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Exchange side code for the liquidation-related fill (<c>A</c>/<c>B</c>). Use <c>direction</c> for close/open interpretation, especially on HIP-3.
    /// </summary>
    [JsonPropertyName("side")]
    public required string Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Mark price at time of liquidation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mark_price")]
    public string? MarkPrice { get; init; }

    /// <summary>
    /// Realized PnL from the liquidation (usually negative)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("closed_pnl")]
    public string? ClosedPnl { get; init; }

    /// <summary>
    /// Upstream direction label (for example <c>Close Long</c>, <c>Close Short</c>; HIP-3 can also emit <c>Open Long</c>, <c>Open Short</c>, or rare unclassified values such as <c>Long &gt; Short</c>)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("direction")]
    public string? Direction { get; init; }

    /// <summary>
    /// Trade ID for this liquidation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trade_id")]
    public long? TradeId { get; init; }

    /// <summary>
    /// Blockchain transaction hash
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tx_hash")]
    public string? TxHash { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

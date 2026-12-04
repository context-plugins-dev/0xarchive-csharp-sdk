using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Trade/fill record with full execution details
/// </summary>
public record Trade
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
    /// Trade side: 'B' (buy) or 'A' (sell/ask)
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XArchiveHip3BuilderPerpsTradesApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Execution price
    /// </summary>
    [JsonPropertyName("price")]
    public required string Price
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trade size
    /// </summary>
    [JsonPropertyName("size")]
    public required string Size
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Execution timestamp (UTC)
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Blockchain transaction hash
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tx_hash")]
    public string? TxHash { get; init; }

    /// <summary>
    /// Unique trade ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trade_id")]
    public long? TradeId { get; init; }

    /// <summary>
    /// Associated order ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order_id")]
    public long? OrderId { get; init; }

    /// <summary>
    /// True if taker (crossed the spread), false if maker
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crossed")]
    public bool? Crossed { get; init; }

    /// <summary>
    /// Trading fee amount
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fee")]
    public string? Fee { get; init; }

    /// <summary>
    /// Fee denomination (e.g., USDC)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fee_token")]
    public string? FeeToken { get; init; }

    /// <summary>
    /// Realized PnL if closing a position
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("closed_pnl")]
    public string? ClosedPnl { get; init; }

    /// <summary>
    /// Position direction (e.g., 'Open Long', 'Close Short', 'Long &gt; Short')
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("direction")]
    public string? Direction { get; init; }

    /// <summary>
    /// Position size before this trade
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start_position")]
    public string? StartPosition { get; init; }

    /// <summary>
    /// User's wallet address
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user_address")]
    public string? UserAddress { get; init; }

    /// <summary>
    /// Maker's wallet address (the resting order)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maker_address")]
    public string? MakerAddress { get; init; }

    /// <summary>
    /// Taker's wallet address (crossed the spread)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taker_address")]
    public string? TakerAddress { get; init; }

    /// <summary>
    /// Builder address that routed this order. Present only when the order was placed through a builder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("builder_address")]
    public string? BuilderAddress { get; init; }

    /// <summary>
    /// Builder fee charged on this fill, paid to the builder (in quote currency, typically USDC). Present only when builder_address is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("builder_fee")]
    public string? BuilderFee { get; init; }

    /// <summary>
    /// HIP-3 deployer fee share on this fill (in quote currency). Negative for the maker side (rebate), positive for the taker side. Present only on HIP-3 fills.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deployer_fee")]
    public string? DeployerFee { get; init; }

    /// <summary>
    /// Priority fee burned in HYPE (not USDC) for write priority on the Hyperliquid validator queue. Independent of builder_fee and deployer_fee — paid to the network, not to a builder or deployer. Present only when the order paid for priority.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority_gas")]
    public double? PriorityGas { get; init; }

    /// <summary>
    /// Client order ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloid")]
    public string? Cloid { get; init; }

    /// <summary>
    /// TWAP execution ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twap_id")]
    public int? TwapId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

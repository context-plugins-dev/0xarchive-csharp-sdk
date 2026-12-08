using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// Lighter trade (fill) record. Canonical rows (<c>source: "bucket"</c>) come from the daily reconcile of the deployment's published trade history (the Lighter Foundation export for Lighter mainnet, the venue trade export for Lighter on Robinhood Chain) and carry full enrichment. The <c>/recent</c> endpoint serves preliminary real-time rows (<c>source: "ws"</c>) without fee/tx_hash/order_id/realized_pnl and the other bucket-only enrichment fields until the daily reconcile finalizes them.
/// </summary>
public record LighterTrade
{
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
    /// Trading pair symbol
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Trade side of the account this row belongs to: 'B' (buy) or 'A' (sell/ask)
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XarchiveLighterOnRobinhoodChainTradesApi Side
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
    /// Trade size in base units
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
    /// Lighter settlement transaction hash (fixed-width hex). Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tx_hash")]
    public string? TxHash { get; init; }

    /// <summary>
    /// Unique Lighter trade ID. Each trade produces two rows (one per counterparty) sharing this ID.
    /// </summary>
    [JsonPropertyName("trade_id")]
    public required long TradeId { get; init; }

    /// <summary>
    /// Order ID of this account's order. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order_id")]
    public long? OrderId { get; init; }

    /// <summary>
    /// True if this account was the taker (crossed the spread), false if maker
    /// </summary>
    [JsonPropertyName("crossed")]
    public required bool Crossed { get; init; }

    /// <summary>
    /// This account's fee for the fill. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fee")]
    public string? Fee { get; init; }

    /// <summary>
    /// Lighter numeric account index this row belongs to (serialized as a string)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_index")]
    public string? AccountIndex { get; init; }

    /// <summary>
    /// Row provenance: 'bucket' = canonical (finalized by the daily reconcile of the deployment's published trade history), 'ws' = preliminary real-time capture
    /// </summary>
    [JsonPropertyName("source")]
    public required Source0XarchiveLighterOnRobinhoodChainTradesApi Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This account's signed position size before the fill (long positive, short negative)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position_size_before")]
    public double? PositionSizeBefore { get; init; }

    /// <summary>
    /// Signed position size after the fill (derived: position_size_before plus/minus size by side)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position_size_after")]
    public double? PositionSizeAfter { get; init; }

    /// <summary>
    /// This account's position entry quote value before the fill
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("entry_quote_before")]
    public double? EntryQuoteBefore { get; init; }

    /// <summary>
    /// This account's initial margin fraction before the fill
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initial_margin_fraction_before")]
    public double? InitialMarginFractionBefore { get; init; }

    /// <summary>
    /// Isolated-margin allocation before the fill (0 for cross)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocated_margin_before")]
    public double? AllocatedMarginBefore { get; init; }

    /// <summary>
    /// Isolated-margin allocation after the fill (0 for cross)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocated_margin_after")]
    public double? AllocatedMarginAfter { get; init; }

    /// <summary>
    /// True if the fill flipped this account's position between long and short
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position_sign_changed")]
    public bool? PositionSignChanged { get; init; }

    /// <summary>
    /// Upstream trade type. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trade_type")]
    public string? TradeType { get; init; }

    /// <summary>
    /// True if this account was the maker. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_maker")]
    public bool? IsMaker { get; init; }

    /// <summary>
    /// Counterparty's Lighter account index (serialized as a string). Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("counterparty_address")]
    public string? CounterpartyAddress { get; init; }

    /// <summary>
    /// Client-assigned order ID. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("client_id")]
    public long? ClientId { get; init; }

    /// <summary>
    /// Matching-engine realized PnL for this fill. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realized_pnl")]
    public double? RealizedPnl { get; init; }

    /// <summary>
    /// Integrator fee charged on the fill. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("integrator_fee")]
    public double? IntegratorFee { get; init; }

    /// <summary>
    /// Account credited with the fee. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fee_account_id")]
    public long? FeeAccountId { get; init; }

    /// <summary>
    /// Lighter L2 block height containing the trade. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("l2_block_height")]
    public long? L2BlockHeight { get; init; }

    /// <summary>
    /// Intra-block transaction time in microseconds. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("transaction_time_us")]
    public long? TransactionTimeUs { get; init; }

    /// <summary>
    /// Notional value of the fill in USDC. Canonical rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usdc_amount")]
    public double? UsdcAmount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

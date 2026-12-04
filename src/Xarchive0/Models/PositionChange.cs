using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One leg of the position change log: a trade, liquidation, auto-deleverage, or settlement that changed (or touched) a position, with the position before and after. Hyperliquid legs carry <c>direction</c>, <c>closed_pnl</c>, <c>crossed</c>, and <c>seq</c>; Lighter legs carry <c>realized_pnl</c>, <c>is_maker</c>, and the Lighter fields at the end.
/// </summary>
public record PositionChange
{
    /// <summary>
    /// Execution time (UTC).
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTimeOffset Timestamp { get; init; }

    /// <summary>
    /// Lighter only: account index as a string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_index")]
    public string? AccountIndex { get; init; }

    /// <summary>
    /// Lighter only: <c>user</c>, <c>insurance</c>, <c>settlement</c>, or <c>system</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_kind")]
    public string? AccountKind { get; init; }

    /// <summary>
    /// Market symbol (HIP-3: <c>dex:COIN</c>).
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Alias of <c>symbol</c>.
    /// </summary>
    [JsonPropertyName("coin")]
    public required string Coin
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// HIP-3 only: dex of the market.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dex")]
    public string? Dex { get; init; }

    /// <summary>
    /// Side of this account in the trade, exactly as on the trades routes: <c>B</c> (buy) or <c>A</c> (sell).
    /// </summary>
    [JsonPropertyName("side")]
    public required Side0XArchiveHip3BuilderPerpsPositionsApi Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Execution price.
    /// </summary>
    [JsonPropertyName("price")]
    public required string? Price { get; init; }

    /// <summary>
    /// Traded size in base units.
    /// </summary>
    [JsonPropertyName("size")]
    public required string? Size { get; init; }

    /// <summary>
    /// Signed position size before the leg.
    /// </summary>
    [JsonPropertyName("start_position")]
    public required string? StartPosition { get; init; }

    /// <summary>
    /// Signed position size after the leg.
    /// </summary>
    [JsonPropertyName("end_position")]
    public required string? EndPosition { get; init; }

    /// <summary>
    /// Average entry price after the leg. Null when the position is flat after it.
    /// </summary>
    [JsonPropertyName("entry_price_after")]
    public required string? EntryPriceAfter { get; init; }

    /// <summary>
    /// Effect on the position: <c>open</c>, <c>increase</c>, <c>reduce</c>, <c>close</c>, or <c>flip</c>. Lighter also reports <c>settlement</c> (the settlement counterparty side of a market settlement) and <c>unchanged</c>.
    /// </summary>
    [JsonPropertyName("event_type")]
    public required string EventType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Why the leg happened: <c>trade</c>, <c>liquidation</c>, <c>liquidation_counterparty</c>, <c>adl</c>, <c>settlement</c>, or <c>unknown</c>.
    /// </summary>
    [JsonPropertyName("cause")]
    public required string Cause
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hyperliquid and HIP-3 only: direction label as reported by Hyperliquid (for example <c>Close Short</c>).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("direction")]
    public string? Direction { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: realized PnL of the leg in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("closed_pnl")]
    public string? ClosedPnl { get; init; }

    /// <summary>
    /// Lighter only: realized PnL of the leg in the quote asset (0 on open and increase).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realized_pnl")]
    public string? RealizedPnl { get; init; }

    /// <summary>
    /// Fee paid for the leg (negative is a rebate).
    /// </summary>
    [JsonPropertyName("fee")]
    public required string? Fee { get; init; }

    /// <summary>
    /// Asset the fee is paid in: USDC on Hyperliquid and Lighter mainnet, USDG on Lighter on Robinhood Chain.
    /// </summary>
    [JsonPropertyName("fee_token")]
    public required string FeeToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Hyperliquid and HIP-3 only: true when this account was the taker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("crossed")]
    public bool? Crossed { get; init; }

    /// <summary>
    /// Lighter only: true when this account was the maker.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_maker")]
    public bool? IsMaker { get; init; }

    /// <summary>
    /// Trade ID, shared by both legs of a trade.
    /// </summary>
    [JsonPropertyName("trade_id")]
    public required long TradeId { get; init; }

    /// <summary>
    /// Order ID of this account.
    /// </summary>
    [JsonPropertyName("order_id")]
    public required long? OrderId { get; init; }

    /// <summary>
    /// Start of the position lifecycle this leg belongs to. Null when it opened before coverage.
    /// </summary>
    [JsonPropertyName("opened_at")]
    public required DateTimeOffset? OpenedAt { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: order of legs that share a timestamp.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("seq")]
    public int? Seq { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only, present when known (from September 17, 2026): block that executed the leg.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("block_number")]
    public long? BlockNumber { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only, present with <c>block_number</c>: execution order within the block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("event_index")]
    public int? EventIndex { get; init; }

    /// <summary>
    /// <c>ok</c> when <c>start_position</c> continues the previous leg exactly, <c>inferred</c> when it was bridged, <c>first_seen</c> for the first leg recorded for the account and market, <c>quarantined</c> when the chain is broken and the leg is held out of position state.
    /// </summary>
    [JsonPropertyName("continuity")]
    public required Continuity Continuity
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lighter only: alias of <c>start_position</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position_size_before")]
    public string? PositionSizeBefore { get; init; }

    /// <summary>
    /// Lighter only: alias of <c>end_position</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("position_size_after")]
    public string? PositionSizeAfter { get; init; }

    /// <summary>
    /// Lighter only: fee rate as a decimal ratio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fee_rate")]
    public string? FeeRate { get; init; }

    /// <summary>
    /// Lighter only: fee in the quote asset, computed from the notional and the fee rate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fee_usdc")]
    public string? FeeUsdc { get; init; }

    /// <summary>
    /// Lighter only: notional of the leg in the quote asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usdc_amount")]
    public string? UsdcAmount { get; init; }

    /// <summary>
    /// True when the leg is final and will not be re-derived.
    /// </summary>
    [JsonPropertyName("finalized")]
    public required bool Finalized { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

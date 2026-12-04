using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.AnyOf;

namespace Xarchive0.Models;

/// <summary>
/// Native Lighter liquidation event. Raw ask/bid account fields are preserved instead of a derived <c>liquidated_user</c>: the upstream payload does not reliably flag which side was liquidated, so the liquidated side is derived at read time from position signs. Margin and fee integer fields are raw upstream units.
/// </summary>
public record LighterLiquidation0XArchiveLighterOnRobinhoodChainLiquidationsApi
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
    /// Liquidation time. By default an integer, Unix milliseconds. With <c>0xArchive-Version: 2026-10-01</c> an RFC 3339 UTC string with millisecond precision, and the integer moves to <c>timestamp_ms</c>.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required TimestampLighterLiquidation Timestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// With <c>0xArchive-Version: 2026-10-01</c> only: <c>timestamp</c> as Unix milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp_ms")]
    public long? TimestampMs { get; init; }

    /// <summary>
    /// Intra-block transaction time in microseconds
    /// </summary>
    [JsonPropertyName("transaction_time_us")]
    public required long TransactionTimeUs { get; init; }

    /// <summary>
    /// Unique Lighter trade ID of the liquidation fill
    /// </summary>
    [JsonPropertyName("trade_id")]
    public required long TradeId { get; init; }

    /// <summary>
    /// Upstream liquidation type
    /// </summary>
    [JsonPropertyName("liquidation_type")]
    public required string LiquidationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Execution price
    /// </summary>
    [JsonPropertyName("price")]
    public required double Price { get; init; }

    /// <summary>
    /// Liquidated size in base units
    /// </summary>
    [JsonPropertyName("size")]
    public required double Size { get; init; }

    /// <summary>
    /// Notional value of the liquidation in USD
    /// </summary>
    [JsonPropertyName("usd_amount")]
    public required double UsdAmount { get; init; }

    /// <summary>
    /// Lighter account index on the ask side (serialized as a string)
    /// </summary>
    [JsonPropertyName("ask_account")]
    public required string AskAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lighter account index on the bid side (serialized as a string)
    /// </summary>
    [JsonPropertyName("bid_account")]
    public required string BidAccount
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Order ID on the ask side
    /// </summary>
    [JsonPropertyName("ask_order_id")]
    public required long AskOrderId { get; init; }

    /// <summary>
    /// Order ID on the bid side
    /// </summary>
    [JsonPropertyName("bid_order_id")]
    public required long BidOrderId { get; init; }

    /// <summary>
    /// True if the maker was on the ask side
    /// </summary>
    [JsonPropertyName("is_maker_ask")]
    public required bool IsMakerAsk { get; init; }

    /// <summary>
    /// Taker's signed position size before the fill (long positive, short negative)
    /// </summary>
    [JsonPropertyName("taker_position_size_before")]
    public required double TakerPositionSizeBefore { get; init; }

    /// <summary>
    /// Maker's signed position size before the fill
    /// </summary>
    [JsonPropertyName("maker_position_size_before")]
    public required double MakerPositionSizeBefore { get; init; }

    /// <summary>
    /// Taker's position entry quote value before the fill
    /// </summary>
    [JsonPropertyName("taker_entry_quote_before")]
    public required double TakerEntryQuoteBefore { get; init; }

    /// <summary>
    /// Maker's position entry quote value before the fill
    /// </summary>
    [JsonPropertyName("maker_entry_quote_before")]
    public required double MakerEntryQuoteBefore { get; init; }

    /// <summary>
    /// Taker's initial margin fraction before the fill (raw upstream units)
    /// </summary>
    [JsonPropertyName("taker_initial_margin_fraction_before")]
    public required int TakerInitialMarginFractionBefore { get; init; }

    /// <summary>
    /// Maker's initial margin fraction before the fill (raw upstream units)
    /// </summary>
    [JsonPropertyName("maker_initial_margin_fraction_before")]
    public required int MakerInitialMarginFractionBefore { get; init; }

    /// <summary>
    /// Taker's isolated-margin USDC allocation before the fill (raw upstream units)
    /// </summary>
    [JsonPropertyName("taker_allocated_margin_usdc_before")]
    public required long TakerAllocatedMarginUsdcBefore { get; init; }

    /// <summary>
    /// Taker's isolated-margin USDC allocation after the fill (raw upstream units)
    /// </summary>
    [JsonPropertyName("taker_allocated_margin_usdc_after")]
    public required long TakerAllocatedMarginUsdcAfter { get; init; }

    /// <summary>
    /// Maker's isolated-margin USDC allocation before the fill (raw upstream units)
    /// </summary>
    [JsonPropertyName("maker_allocated_margin_usdc_before")]
    public required long MakerAllocatedMarginUsdcBefore { get; init; }

    /// <summary>
    /// Maker's isolated-margin USDC allocation after the fill (raw upstream units)
    /// </summary>
    [JsonPropertyName("maker_allocated_margin_usdc_after")]
    public required long MakerAllocatedMarginUsdcAfter { get; init; }

    /// <summary>
    /// Taker fee (raw upstream units)
    /// </summary>
    [JsonPropertyName("taker_fee")]
    public required int TakerFee { get; init; }

    /// <summary>
    /// Maker fee (raw upstream units)
    /// </summary>
    [JsonPropertyName("maker_fee")]
    public required int MakerFee { get; init; }

    /// <summary>
    /// True if the fill flipped the taker's position between long and short
    /// </summary>
    [JsonPropertyName("taker_position_sign_changed")]
    public required bool TakerPositionSignChanged { get; init; }

    /// <summary>
    /// True if the fill flipped the maker's position between long and short
    /// </summary>
    [JsonPropertyName("maker_position_sign_changed")]
    public required bool MakerPositionSignChanged { get; init; }

    /// <summary>
    /// Lighter L2 block height containing the liquidation
    /// </summary>
    [JsonPropertyName("block_height")]
    public required long BlockHeight { get; init; }

    /// <summary>
    /// Lighter settlement transaction hash (fixed-width hex)
    /// </summary>
    [JsonPropertyName("tx_hash")]
    public required string TxHash
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Raw upstream payload as received from Lighter. Empty for rows backfilled from the venue's finalized export (<c>source: "bucket"</c>, Lighter on Robinhood Chain).
    /// </summary>
    [JsonPropertyName("raw_json")]
    public required string RawJson
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Row provenance: <c>ws</c> for live capture; <c>bucket</c> for rows backfilled from the venue's finalized export (Lighter on Robinhood Chain), which carry an empty <c>raw_json</c>.
    /// </summary>
    [JsonPropertyName("source")]
    public required string Source
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

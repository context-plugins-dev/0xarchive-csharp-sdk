using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One open position. Numbers are decimal strings (sizes to the market size precision, prices to the market price precision, USD values to 6 decimals); a flat position serializes as <c>"0"</c>. Hyperliquid rows carry <c>dex</c> on HIP-3; Lighter rows carry <c>account_index</c>, <c>account_kind</c>, and the Lighter fields at the end. Fields a source does not report are null, never estimated.
/// </summary>
public record Position
{
    /// <summary>
    /// Hour the row describes. Present on hourly history rows only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_ts")]
    public DateTimeOffset? SnapshotTs { get; init; }

    /// <summary>
    /// Lighter only: account index, serialized as a string because it can exceed JavaScript integers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("account_index")]
    public string? AccountIndex { get; init; }

    /// <summary>
    /// Lighter only: <c>user</c>, <c>insurance</c>, <c>settlement</c>, or <c>system</c>. Non-user accounts appear in market routes only with <c>include_system=true</c>.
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
    /// HIP-3 only: the dex the position belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dex")]
    public string? Dex { get; init; }

    /// <summary>
    /// Signed position size in base units (negative is short).
    /// </summary>
    [JsonPropertyName("size")]
    public required string Size
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Position side.
    /// </summary>
    [JsonPropertyName("side")]
    public required SidePosition Side
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Average entry price.
    /// </summary>
    [JsonPropertyName("entry_price")]
    public required string? EntryPrice { get; init; }

    /// <summary>
    /// Mark price used for value and PnL. Null when no mark is available.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public required string? MarkPrice { get; init; }

    /// <summary>
    /// Time of the mark price.
    /// </summary>
    [JsonPropertyName("mark_time")]
    public required DateTimeOffset? MarkTime { get; init; }

    /// <summary>
    /// Absolute position value in USD at the mark price.
    /// </summary>
    [JsonPropertyName("position_value")]
    public required string? PositionValue { get; init; }

    /// <summary>
    /// Unrealized PnL in USD at the mark price.
    /// </summary>
    [JsonPropertyName("unrealized_pnl")]
    public required string? UnrealizedPnl { get; init; }

    /// <summary>
    /// Return on equity as a decimal ratio. Hyperliquid snapshot rows only.
    /// </summary>
    [JsonPropertyName("return_on_equity")]
    public required string? ReturnOnEquity { get; init; }

    /// <summary>
    /// Leverage of a position.
    /// </summary>
    [JsonPropertyName("leverage")]
    public required PositionLeverage Leverage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Maximum leverage allowed for the market. Hyperliquid snapshot rows only.
    /// </summary>
    [JsonPropertyName("max_leverage")]
    public required int? MaxLeverage { get; init; }

    /// <summary>
    /// Margin allocated to the position in USD. Hyperliquid snapshot rows only.
    /// </summary>
    [JsonPropertyName("margin_used")]
    public required string? MarginUsed { get; init; }

    /// <summary>
    /// Liquidation price as reported for the position. Hyperliquid snapshot rows only.
    /// </summary>
    [JsonPropertyName("liquidation_price")]
    public required string? LiquidationPrice { get; init; }

    /// <summary>
    /// How <c>liquidation_price</c> should be read: <c>exact</c>, <c>not_published_cross</c>, <c>changed_since_snapshot</c>, or <c>unavailable</c> (always <c>unavailable</c> on Lighter and on as-of reconstructions).
    /// </summary>
    [JsonPropertyName("liquidation_price_status")]
    public required string LiquidationPriceStatus
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Cumulative funding in USD (decimal strings). Null when not reported, including every Lighter row and as-of reconstructions.
    /// </summary>
    [JsonPropertyName("cum_funding")]
    public required PositionCumulativeFunding CumFunding
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Start of the current position lifecycle. Null when it opened before coverage.
    /// </summary>
    [JsonPropertyName("opened_at")]
    public required DateTimeOffset? OpenedAt { get; init; }

    /// <summary>
    /// Time the leverage, margin, and funding fields describe, which can differ from the hour. Hyperliquid snapshot rows only.
    /// </summary>
    [JsonPropertyName("snapshot_as_of")]
    public required DateTimeOffset? SnapshotAsOf { get; init; }

    /// <summary>
    /// Quality of this row. <c>complete</c>, <c>partial</c> (a mark or entry is missing, so value and PnL fields are null; or, on a Hyperliquid or HIP-3 snapshot, the position opened after <c>snapshot_as_of</c>, so <c>leverage.type</c> is <c>unknown</c> and the leverage value, <c>margin_used</c>, <c>return_on_equity</c>, and liquidation price are null), or <c>degraded</c>. Hyperliquid and HIP-3 reconstructions never carry leverage, so it does not affect their quality. Lighter rows can also read <c>preliminary</c> (built from real-time trades not yet reconciled), <c>unreconciled</c> (a market with no reconciled trades), or <c>incomplete</c>. No row reads <c>complete</c> when its own data is not complete, or when its snapshot has a problem that could not be pinned to specific rows. A small number of Hyperliquid positions around three short windows in June and July 2025, where Hyperliquid's published fill data has gaps, read <c>partial</c>.
    /// </summary>
    [JsonPropertyName("quality")]
    public required string Quality
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Lighter only: initial margin fraction at the last trade, as a decimal ratio.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initial_margin_fraction")]
    public string? InitialMarginFraction { get; init; }

    /// <summary>
    /// Lighter only: isolated margin allocated to the position.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocated_margin")]
    public string? AllocatedMargin { get; init; }

    /// <summary>
    /// Lighter only: <c>cross</c>, <c>isolated</c>, or <c>unknown</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("margin_mode")]
    public string? MarginMode { get; init; }

    /// <summary>
    /// Lighter only: where the mark came from: <c>mark</c>, <c>last_trade</c>, <c>stale_mark</c>, or <c>none</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mark_source")]
    public string? MarkSource { get; init; }

    /// <summary>
    /// Lighter only: true when every trade behind the row is final (reconciled).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finalized")]
    public bool? Finalized { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

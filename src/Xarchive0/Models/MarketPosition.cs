using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Models;
using Xarchive0.Models.Enums;

namespace Xarchive0.Models;

/// <summary>
/// One open position in a market-wide listing (<c>/positions/{symbol}</c> and bulk <c>/positions</c>). A lean record: use the wallet or account routes for the full <c>Position</c>.
/// </summary>
public record MarketPosition
{
    /// <summary>
    /// Hour the row describes. Present on bulk <c>/positions</c> rows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("snapshot_ts")]
    public DateTimeOffset? SnapshotTs { get; init; }

    /// <summary>
    /// Hyperliquid and HIP-3 only: wallet address holding the position (lowercase).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user_address")]
    public string? UserAddress { get; init; }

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
    /// Signed position size in base units.
    /// </summary>
    [JsonPropertyName("size")]
    public required string Size
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("side")]
    public required Side0XarchiveHip3BuilderPerpsPositionsApi Side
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
    /// Mark price.
    /// </summary>
    [JsonPropertyName("mark_price")]
    public required string? MarkPrice { get; init; }

    /// <summary>
    /// Absolute position value in USD. Listings sort by this value, largest first.
    /// </summary>
    [JsonPropertyName("position_value")]
    public required string? PositionValue { get; init; }

    /// <summary>
    /// Unrealized PnL in USD.
    /// </summary>
    [JsonPropertyName("unrealized_pnl")]
    public required string? UnrealizedPnl { get; init; }

    /// <summary>
    /// <c>cross</c>, <c>isolated</c>, or <c>unknown</c> (Lighter: the margin mode).
    /// </summary>
    [JsonPropertyName("leverage_type")]
    public required string LeverageType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Reported liquidation price. Hyperliquid only; null on Lighter.
    /// </summary>
    [JsonPropertyName("liquidation_price")]
    public required string? LiquidationPrice { get; init; }

    /// <summary>
    /// Quality of this row. <c>complete</c>, <c>partial</c> (a mark or entry is missing, so value and PnL fields are null; or, on Hyperliquid and HIP-3, the position opened after the clearinghouse snapshot the row was built from, so <c>leverage_type</c> is <c>unknown</c> and <c>liquidation_price</c> is null), or <c>degraded</c>. Lighter rows can also read <c>preliminary</c> (built from real-time trades not yet reconciled), <c>unreconciled</c> (a market with no reconciled trades), or <c>incomplete</c>. No row reads <c>complete</c> when its own data is not complete, or when its snapshot has a problem that could not be pinned to specific rows. A small number of Hyperliquid positions around three short windows in June and July 2025, where Hyperliquid's published fill data has gaps, read <c>partial</c>.
    /// </summary>
    [JsonPropertyName("quality")]
    public required string Quality
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

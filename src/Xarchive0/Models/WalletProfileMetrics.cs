using System.Text.Json.Serialization;
using Xarchive0.Core.Models;

namespace Xarchive0.Models;

/// <summary>
/// Behavioral metrics for one wallet. Ratios run from 0 to 1 unless noted; USD values use fill or order price times size.
/// </summary>
public record WalletProfileMetrics
{
    /// <summary>
    /// Orders placed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_orders")]
    public int? TotalOrders { get; init; }

    /// <summary>
    /// Share of orders canceled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cancel_rate")]
    public double? CancelRate { get; init; }

    /// <summary>
    /// Share of orders filled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fill_rate")]
    public double? FillRate { get; init; }

    /// <summary>
    /// Orders placed per fill (0 when there are no fills).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("order_to_trade_ratio")]
    public double? OrderToTradeRatio { get; init; }

    /// <summary>
    /// Share of orders that are immediate-or-cancel.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ioc_ratio")]
    public double? IocRatio { get; init; }

    /// <summary>
    /// Share of orders that are post-only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("post_only_ratio")]
    public double? PostOnlyRatio { get; init; }

    /// <summary>
    /// Share of orders that are position TP/SL orders.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tpsl_ratio")]
    public double? TpslRatio { get; init; }

    /// <summary>
    /// Share of orders that are trigger orders.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("trigger_order_ratio")]
    public double? TriggerOrderRatio { get; init; }

    /// <summary>
    /// Markets with orders.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_coins_traded")]
    public int? UniqueCoinsTraded { get; init; }

    /// <summary>
    /// True when the wallet placed any position TP/SL order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uses_tpsl")]
    public bool? UsesTpsl { get; init; }

    /// <summary>
    /// True when any order went through a builder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uses_builder")]
    public bool? UsesBuilder { get; init; }

    /// <summary>
    /// Builder address with the most orders. Omitted when no order used a builder.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("top_builder")]
    public string? TopBuilder { get; init; }

    /// <summary>
    /// Average order notional in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("avg_order_size_usd")]
    public double? AvgOrderSizeUsd { get; init; }

    /// <summary>
    /// Largest order notional in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_order_size_usd")]
    public double? MaxOrderSizeUsd { get; init; }

    /// <summary>
    /// Median time from placement to cancel, in milliseconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("median_cancel_speed_ms")]
    public double? MedianCancelSpeedMs { get; init; }

    /// <summary>
    /// Hours with at least one order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("active_hours")]
    public int? ActiveHours { get; init; }

    /// <summary>
    /// Fills.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_fills")]
    public int? TotalFills { get; init; }

    /// <summary>
    /// Fill volume in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_volume_usd")]
    public double? TotalVolumeUsd { get; init; }

    /// <summary>
    /// Share of fill volume that was maker volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maker_ratio")]
    public double? MakerRatio { get; init; }

    /// <summary>
    /// Buy volume divided by sell volume (0 when there is no sell volume). Not bounded by 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("long_short_ratio")]
    public double? LongShortRatio { get; init; }

    /// <summary>
    /// Buy fill volume in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("buy_volume_usd")]
    public double? BuyVolumeUsd { get; init; }

    /// <summary>
    /// Sell fill volume in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sell_volume_usd")]
    public double? SellVolumeUsd { get; init; }

    /// <summary>
    /// Fees paid, net of rebates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_fees_usd")]
    public double? TotalFeesUsd { get; init; }

    /// <summary>
    /// Realized PnL from closing fills.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("realized_pnl_usd")]
    public double? RealizedPnlUsd { get; init; }

    /// <summary>
    /// Fills that were liquidations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("liquidation_count")]
    public int? LiquidationCount { get; init; }

    /// <summary>
    /// Largest single fill in USD.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max_single_fill_usd")]
    public double? MaxSingleFillUsd { get; init; }

    /// <summary>
    /// Markets with fills.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unique_fill_coins")]
    public int? UniqueFillCoins { get; init; }

    /// <summary>
    /// True when any fill came from a TWAP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uses_twap")]
    public bool? UsesTwap { get; init; }

    /// <summary>
    /// Share of fills that came from a TWAP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twap_fill_ratio")]
    public double? TwapFillRatio { get; init; }

    /// <summary>
    /// True when any fill carried a client order ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uses_cloid")]
    public bool? UsesCloid { get; init; }

    /// <summary>
    /// Share of fills that carried a client order ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cloid_ratio")]
    public double? CloidRatio { get; init; }

    /// <summary>
    /// True when any fill paid priority gas.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("uses_priority_gas")]
    public bool? UsesPriorityGas { get; init; }

    /// <summary>
    /// Priority gas paid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_priority_gas_paid")]
    public double? TotalPriorityGasPaid { get; init; }

    /// <summary>
    /// Builder and deployer fees paid.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("total_builder_fees_paid")]
    public double? TotalBuilderFeesPaid { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}

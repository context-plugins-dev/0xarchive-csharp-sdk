using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Sort>))]
public sealed record Sort : OpenStringEnum<Sort>
{
    private Sort(string value) : base(value)
    {
    }

    public static readonly Sort TotalOrders = new("total_orders");

    public static readonly Sort TotalFills = new("total_fills");

    public static readonly Sort TotalVolume = new("total_volume");

    public static readonly Sort TotalVolumeUsd = new("total_volume_usd");

    public static readonly Sort CancelRate = new("cancel_rate");

    public static readonly Sort FillRate = new("fill_rate");

    public static readonly Sort MakerRatio = new("maker_ratio");

    public static readonly Sort AvgOrderSizeUsd = new("avg_order_size_usd");

    public static readonly Sort AvgOrderNotional = new("avg_order_notional");

    public static readonly Sort MaxOrderSizeUsd = new("max_order_size_usd");

    public static readonly Sort MaxOrderNotional = new("max_order_notional");

    public static readonly Sort ActiveHours = new("active_hours");

    public static readonly Sort UniqueCoins = new("unique_coins");

    public static readonly Sort TotalFees = new("total_fees");

    public static readonly Sort TotalFeesUsd = new("total_fees_usd");

    public static readonly Sort RealizedPnl = new("realized_pnl");

    public static readonly Sort RealizedPnlUsd = new("realized_pnl_usd");

    public static readonly Sort MedianCancelSpeedMs = new("median_cancel_speed_ms");

    public static readonly Sort TwapFills = new("twap_fills");

    public static readonly Sort TotalPriorityGas = new("total_priority_gas");

    public static readonly Sort TotalPriorityGasPaid = new("total_priority_gas_paid");

    public static readonly Sort TotalBuilderFees = new("total_builder_fees");

    public static readonly Sort TotalBuilderFeesPaid = new("total_builder_fees_paid");

    public TResult Match<TResult>(Func<TResult> onTotalOrders,
        Func<TResult> onTotalFills,
        Func<TResult> onTotalVolume,
        Func<TResult> onTotalVolumeUsd,
        Func<TResult> onCancelRate,
        Func<TResult> onFillRate,
        Func<TResult> onMakerRatio,
        Func<TResult> onAvgOrderSizeUsd,
        Func<TResult> onAvgOrderNotional,
        Func<TResult> onMaxOrderSizeUsd,
        Func<TResult> onMaxOrderNotional,
        Func<TResult> onActiveHours,
        Func<TResult> onUniqueCoins,
        Func<TResult> onTotalFees,
        Func<TResult> onTotalFeesUsd,
        Func<TResult> onRealizedPnl,
        Func<TResult> onRealizedPnlUsd,
        Func<TResult> onMedianCancelSpeedMs,
        Func<TResult> onTwapFills,
        Func<TResult> onTotalPriorityGas,
        Func<TResult> onTotalPriorityGasPaid,
        Func<TResult> onTotalBuilderFees,
        Func<TResult> onTotalBuilderFeesPaid,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TotalOrders => onTotalOrders(),
            _ when this == TotalFills => onTotalFills(),
            _ when this == TotalVolume => onTotalVolume(),
            _ when this == TotalVolumeUsd => onTotalVolumeUsd(),
            _ when this == CancelRate => onCancelRate(),
            _ when this == FillRate => onFillRate(),
            _ when this == MakerRatio => onMakerRatio(),
            _ when this == AvgOrderSizeUsd => onAvgOrderSizeUsd(),
            _ when this == AvgOrderNotional => onAvgOrderNotional(),
            _ when this == MaxOrderSizeUsd => onMaxOrderSizeUsd(),
            _ when this == MaxOrderNotional => onMaxOrderNotional(),
            _ when this == ActiveHours => onActiveHours(),
            _ when this == UniqueCoins => onUniqueCoins(),
            _ when this == TotalFees => onTotalFees(),
            _ when this == TotalFeesUsd => onTotalFeesUsd(),
            _ when this == RealizedPnl => onRealizedPnl(),
            _ when this == RealizedPnlUsd => onRealizedPnlUsd(),
            _ when this == MedianCancelSpeedMs => onMedianCancelSpeedMs(),
            _ when this == TwapFills => onTwapFills(),
            _ when this == TotalPriorityGas => onTotalPriorityGas(),
            _ when this == TotalPriorityGasPaid => onTotalPriorityGasPaid(),
            _ when this == TotalBuilderFees => onTotalBuilderFees(),
            _ when this == TotalBuilderFeesPaid => onTotalBuilderFeesPaid(),
            _ => otherwise(Value)
        };

    public void Match(Action onTotalOrders,
        Action onTotalFills,
        Action onTotalVolume,
        Action onTotalVolumeUsd,
        Action onCancelRate,
        Action onFillRate,
        Action onMakerRatio,
        Action onAvgOrderSizeUsd,
        Action onAvgOrderNotional,
        Action onMaxOrderSizeUsd,
        Action onMaxOrderNotional,
        Action onActiveHours,
        Action onUniqueCoins,
        Action onTotalFees,
        Action onTotalFeesUsd,
        Action onRealizedPnl,
        Action onRealizedPnlUsd,
        Action onMedianCancelSpeedMs,
        Action onTwapFills,
        Action onTotalPriorityGas,
        Action onTotalPriorityGasPaid,
        Action onTotalBuilderFees,
        Action onTotalBuilderFeesPaid,
        Action<string> otherwise)
    {
        if (this == TotalOrders) onTotalOrders();
        else if (this == TotalFills) onTotalFills();
        else if (this == TotalVolume) onTotalVolume();
        else if (this == TotalVolumeUsd) onTotalVolumeUsd();
        else if (this == CancelRate) onCancelRate();
        else if (this == FillRate) onFillRate();
        else if (this == MakerRatio) onMakerRatio();
        else if (this == AvgOrderSizeUsd) onAvgOrderSizeUsd();
        else if (this == AvgOrderNotional) onAvgOrderNotional();
        else if (this == MaxOrderSizeUsd) onMaxOrderSizeUsd();
        else if (this == MaxOrderNotional) onMaxOrderNotional();
        else if (this == ActiveHours) onActiveHours();
        else if (this == UniqueCoins) onUniqueCoins();
        else if (this == TotalFees) onTotalFees();
        else if (this == TotalFeesUsd) onTotalFeesUsd();
        else if (this == RealizedPnl) onRealizedPnl();
        else if (this == RealizedPnlUsd) onRealizedPnlUsd();
        else if (this == MedianCancelSpeedMs) onMedianCancelSpeedMs();
        else if (this == TwapFills) onTwapFills();
        else if (this == TotalPriorityGas) onTotalPriorityGas();
        else if (this == TotalPriorityGasPaid) onTotalPriorityGasPaid();
        else if (this == TotalBuilderFees) onTotalBuilderFees();
        else if (this == TotalBuilderFeesPaid) onTotalBuilderFeesPaid();
        else otherwise(Value);
    }
}

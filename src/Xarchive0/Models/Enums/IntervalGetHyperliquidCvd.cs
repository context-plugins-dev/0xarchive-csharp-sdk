using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IntervalGetHyperliquidCvd>))]
public sealed class IntervalGetHyperliquidCvd : OpenStringEnum<IntervalGetHyperliquidCvd>
{
    private IntervalGetHyperliquidCvd(string value) : base(value)
    {
    }

    public static readonly IntervalGetHyperliquidCvd _1M = new("1m");

    public static readonly IntervalGetHyperliquidCvd _5M = new("5m");

    public static readonly IntervalGetHyperliquidCvd _15M = new("15m");

    public static readonly IntervalGetHyperliquidCvd _30M = new("30m");

    public static readonly IntervalGetHyperliquidCvd _1H = new("1h");

    public static readonly IntervalGetHyperliquidCvd _4H = new("4h");

    public static readonly IntervalGetHyperliquidCvd _1D = new("1d");

    public static readonly IntervalGetHyperliquidCvd _1W = new("1w");

    public TResult Match<TResult>(Func<TResult> on_1M,
        Func<TResult> on_5M,
        Func<TResult> on_15M,
        Func<TResult> on_30M,
        Func<TResult> on_1H,
        Func<TResult> on_4H,
        Func<TResult> on_1D,
        Func<TResult> on_1W,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _1M => on_1M(),
            _ when this == _5M => on_5M(),
            _ when this == _15M => on_15M(),
            _ when this == _30M => on_30M(),
            _ when this == _1H => on_1H(),
            _ when this == _4H => on_4H(),
            _ when this == _1D => on_1D(),
            _ when this == _1W => on_1W(),
            _ => otherwise(Value)
        };

    public void Match(Action on_1M,
        Action on_5M,
        Action on_15M,
        Action on_30M,
        Action on_1H,
        Action on_4H,
        Action on_1D,
        Action on_1W,
        Action<string> otherwise)
    {
        if (this == _1M) on_1M();
        else if (this == _5M) on_5M();
        else if (this == _15M) on_15M();
        else if (this == _30M) on_30M();
        else if (this == _1H) on_1H();
        else if (this == _4H) on_4H();
        else if (this == _1D) on_1D();
        else if (this == _1W) on_1W();
        else otherwise(Value);
    }
}

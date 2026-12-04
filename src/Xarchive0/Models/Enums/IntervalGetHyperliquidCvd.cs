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

    public static readonly IntervalGetHyperliquidCvd _1H = new("1h");

    public static readonly IntervalGetHyperliquidCvd _4H = new("4h");

    public static readonly IntervalGetHyperliquidCvd _1D = new("1d");

    public static readonly IntervalGetHyperliquidCvd _1W = new("1w");

    public TResult Match<TResult>(Func<TResult> on_1H,
        Func<TResult> on_4H,
        Func<TResult> on_1D,
        Func<TResult> on_1W,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _1H => on_1H(),
            _ when this == _4H => on_4H(),
            _ when this == _1D => on_1D(),
            _ when this == _1W => on_1W(),
            _ => otherwise(Value)
        };

    public void Match(Action on_1H, Action on_4H, Action on_1D, Action on_1W, Action<string> otherwise)
    {
        if (this == _1H) on_1H();
        else if (this == _4H) on_4H();
        else if (this == _1D) on_1D();
        else if (this == _1W) on_1W();
        else otherwise(Value);
    }
}

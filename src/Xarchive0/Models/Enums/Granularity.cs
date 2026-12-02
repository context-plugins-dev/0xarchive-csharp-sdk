using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Granularity>))]
public sealed record Granularity : OpenStringEnum<Granularity>
{
    private Granularity(string value) : base(value)
    {
    }

    public static readonly Granularity _1M = new("1m");

    public static readonly Granularity _5M = new("5m");

    public static readonly Granularity _15M = new("15m");

    public static readonly Granularity _1H = new("1h");

    public TResult Match<TResult>(Func<TResult> on_1M,
        Func<TResult> on_5M,
        Func<TResult> on_15M,
        Func<TResult> on_1H,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == _1M => on_1M(),
            _ when this == _5M => on_5M(),
            _ when this == _15M => on_15M(),
            _ when this == _1H => on_1H(),
            _ => otherwise(Value)
        };

    public void Match(Action on_1M, Action on_5M, Action on_15M, Action on_1H, Action<string> otherwise)
    {
        if (this == _1M) on_1M();
        else if (this == _5M) on_5M();
        else if (this == _15M) on_15M();
        else if (this == _1H) on_1H();
        else otherwise(Value);
    }
}

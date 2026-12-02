using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OrderType>))]
public sealed record OrderType : OpenStringEnum<OrderType>
{
    private OrderType(string value) : base(value)
    {
    }

    public static readonly OrderType Limit = new("limit");

    public static readonly OrderType Trigger = new("trigger");

    public static readonly OrderType Tpsl = new("tpsl");

    public TResult Match<TResult>(Func<TResult> onLimit,
        Func<TResult> onTrigger,
        Func<TResult> onTpsl,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Limit => onLimit(),
            _ when this == Trigger => onTrigger(),
            _ when this == Tpsl => onTpsl(),
            _ => otherwise(Value)
        };

    public void Match(Action onLimit, Action onTrigger, Action onTpsl, Action<string> otherwise)
    {
        if (this == Limit) onLimit();
        else if (this == Trigger) onTrigger();
        else if (this == Tpsl) onTpsl();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Trade side: 'B' (buy) or 'A' (sell/ask)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SideTrade>))]
public sealed class SideTrade : OpenStringEnum<SideTrade>
{
    private SideTrade(string value) : base(value)
    {
    }

    public static readonly SideTrade A = new("A");

    public static readonly SideTrade B = new("B");

    public TResult Match<TResult>(Func<TResult> onA, Func<TResult> onB, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A => onA(),
            _ when this == B => onB(),
            _ => otherwise(Value)
        };

    public void Match(Action onA, Action onB, Action<string> otherwise)
    {
        if (this == A) onA();
        else if (this == B) onB();
        else otherwise(Value);
    }
}

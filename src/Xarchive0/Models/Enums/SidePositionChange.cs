using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Side of this account in the trade, exactly as on the trades routes: <c>B</c> (buy) or <c>A</c> (sell).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SidePositionChange>))]
public sealed class SidePositionChange : OpenStringEnum<SidePositionChange>
{
    private SidePositionChange(string value) : base(value)
    {
    }

    public static readonly SidePositionChange B = new("B");

    public static readonly SidePositionChange A = new("A");

    public TResult Match<TResult>(Func<TResult> onB, Func<TResult> onA, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == B => onB(),
            _ when this == A => onA(),
            _ => otherwise(Value)
        };

    public void Match(Action onB, Action onA, Action<string> otherwise)
    {
        if (this == B) onB();
        else if (this == A) onA();
        else otherwise(Value);
    }
}

using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// <c>B</c> (buy) or <c>A</c> (sell).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side0XarchiveHip3BuilderPerpsOrdersApi>))]
public sealed class Side0XarchiveHip3BuilderPerpsOrdersApi : OpenStringEnum<Side0XarchiveHip3BuilderPerpsOrdersApi>
{
    private Side0XarchiveHip3BuilderPerpsOrdersApi(string value) : base(value)
    {
    }

    public static readonly Side0XarchiveHip3BuilderPerpsOrdersApi B = new("B");

    public static readonly Side0XarchiveHip3BuilderPerpsOrdersApi A = new("A");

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

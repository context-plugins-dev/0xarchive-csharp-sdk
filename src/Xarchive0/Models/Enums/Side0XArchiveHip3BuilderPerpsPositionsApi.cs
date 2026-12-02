using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Side of this account in the trade, exactly as on the trades routes: <c>B</c> (buy) or <c>A</c> (sell).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side0XArchiveHip3BuilderPerpsPositionsApi>))]
public sealed record Side0XArchiveHip3BuilderPerpsPositionsApi : OpenStringEnum<Side0XArchiveHip3BuilderPerpsPositionsApi>
{
    private Side0XArchiveHip3BuilderPerpsPositionsApi(string value) : base(value)
    {
    }

    public static readonly Side0XArchiveHip3BuilderPerpsPositionsApi B = new("B");

    public static readonly Side0XArchiveHip3BuilderPerpsPositionsApi A = new("A");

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

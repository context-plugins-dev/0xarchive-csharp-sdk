using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Book side: B for bid or A for ask.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side0XArchiveHip3BuilderPerpsL4OrderBookApi>))]
public sealed record Side0XArchiveHip3BuilderPerpsL4OrderBookApi : OpenStringEnum<Side0XArchiveHip3BuilderPerpsL4OrderBookApi>
{
    private Side0XArchiveHip3BuilderPerpsL4OrderBookApi(string value) : base(value)
    {
    }

    public static readonly Side0XArchiveHip3BuilderPerpsL4OrderBookApi B = new("B");

    public static readonly Side0XArchiveHip3BuilderPerpsL4OrderBookApi A = new("A");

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

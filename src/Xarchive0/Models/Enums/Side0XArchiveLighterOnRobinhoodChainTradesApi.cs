using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// Trade side of the account this row belongs to: 'B' (buy) or 'A' (sell/ask)
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side0XArchiveLighterOnRobinhoodChainTradesApi>))]
public sealed record Side0XArchiveLighterOnRobinhoodChainTradesApi : OpenStringEnum<Side0XArchiveLighterOnRobinhoodChainTradesApi>
{
    private Side0XArchiveLighterOnRobinhoodChainTradesApi(string value) : base(value)
    {
    }

    public static readonly Side0XArchiveLighterOnRobinhoodChainTradesApi A = new("A");

    public static readonly Side0XArchiveLighterOnRobinhoodChainTradesApi B = new("B");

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

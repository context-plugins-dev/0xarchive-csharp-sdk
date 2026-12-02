using System;
using System.Text.Json.Serialization;
using Xarchive0.Core.Enum;

namespace Xarchive0.Models.Enums;

/// <summary>
/// B = bid, A = ask.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Side20XArchiveHyperliquidSpotApi>))]
public sealed record Side20XArchiveHyperliquidSpotApi : OpenStringEnum<Side20XArchiveHyperliquidSpotApi>
{
    private Side20XArchiveHyperliquidSpotApi(string value) : base(value)
    {
    }

    public static readonly Side20XArchiveHyperliquidSpotApi B = new("B");

    public static readonly Side20XArchiveHyperliquidSpotApi A = new("A");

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
